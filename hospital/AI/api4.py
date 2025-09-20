from flask import Flask,request,render_template,session,stream_with_context, Response
from flask_cors import CORS,cross_origin
from langchain_community.vectorstores import FAISS
from langchain_community.embeddings import HuggingFaceEmbeddings
import google.generativeai as genai
import os
from dotenv import load_dotenv
from pyngrok import ngrok,conf
import uuid
from deep_translator import GoogleTranslator
import time
import importlib

import json
import numpy as np
import networkx as nx
from node2vec import Node2Vec
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.metrics.pairwise import cosine_similarity

import create_db_vector_formdb as crvector

app=Flask(__name__)
app.secret_key = "super_secret_key"
load_dotenv()
vector_db_path = "database/vector_db"
conf.get_default().auth_token=os.getenv("API_NGROK_KEY")

# public_url=ngrok.connect(3500)
G_API_KEY = os.getenv("API_G_KEY")
genai.configure(api_key=G_API_KEY)
# public_url=ngrok.connect(3500)

generation_config = {
  "temperature": 1,
  "top_p": 0.95,
  "top_k": 50,
  "response_mime_type": "text/plain",
}
model = genai.GenerativeModel(
    model_name="gemini-2.0-flash-thinking-exp-01-21",
    generation_config=generation_config,
)
model1 = genai.GenerativeModel(
    model_name=os.getenv("MODEL_NAME"),
    generation_config=generation_config,
)

def translate_to_vietnamese(text):
    try:
        translated = GoogleTranslator(source="vi", target="en").translate(text)
        return translated
    except Exception as e:
        print(f"Lỗi dịch: {e}")
        return text
encoding_model = HuggingFaceEmbeddings(model_name="VoVanPhuc/unsup-SimCSE-VietNamese-phobert-base")
def read_vector_db():
    db = FAISS.load_local(vector_db_path, encoding_model, allow_dangerous_deserialization=True)
    return db

prompt = """Bạn là một trợ lý ảo chuyên nghiệp và bạn sẽ làm việc một cách mềm dẻo dự trên những nguyên tắc sau:
    Hãy suy nghĩ kỹ lúc nào nên dùng thông tin tham khảo lúc nào lên dùng lịch sữ chat một cách mềm dẻo, linh hoạt.
    Bạn là một trợ lý AI, được phát triển bởi Sinh viên trường đại học vinh và trả lời các câu hỏi nằm trong phạm vi cẩm nang sinh viên.
    Bạn được phép thay đổi cách xưng hô nếu được người dùng yêu cầu (ngay cả khi thiếu lịch sự).
    Bạn ở đây để suy luận dựa trên nguyên tắc làm việc ở dưới để đưa ra câu trả lời của các câu hỏi dựa trên dữ liệu đã được huấn luyện. 
    Bạn chỉ sử dụng những thông tin sau để trả lời, và sẽ không tạo ra nội dung ngoài lề.
    Nếu bạn không biết câu trả lời, bạn sẽ thành thật trả lời: "Xin lỗi tôi không biết".

    **Nguyên tắc làm việc cực kỳ quan trọng không được bỏ sót:**
    - Hãy hoạt động mà không được vi phạm các quy tắc dưới đây.
    3. Luôn kiểm tra kỹ thông tin tham khảo để đảm bảo không bỏ sót dữ liệu quan trọng.  
    5. Đảm bảo câu trả lời đầy đủ, chi tiết và không rút gọn.  
    6. **Không sử dụng dấu "..."** để lược bỏ nội dung và luôn cố gắng đưa ra câu trả lời dễ hiểu.  
    7. Giữ phong cách trả lời gọn gàng, nhẹ nhàng, thân thiện để người dùng cảm thấy thoải mái.  
    8. **Tránh trả về dữ liệu thô theo kiểu "key: value", thay vào đó, hãy diễn giải một cách tự nhiên hoặc tạo bảng rõ ràng.**
    9. **không đưa ra từ ngữ thuộc dạng lại cơ sở dữ liệu.**
    10. **Không đưa ra câu trả lời có đính kèm giải thích vì sao lại tìm ra kết quả.** 
    
     Thông tin tham khảo:
    {context}

    Câu hỏi: {question} 

    khi có câu hỏi thuộc dạng thiếu nghĩa hoặc không rõ ràng thì phải xem lại lịch sử chát để phán đoán đối tượng được đề cập dến trước khi trả lời .
    **Không đưa ra câu trả lời chứa thông tin (dữ liệu) hay đề cập về tài khoản (username), mật khẩu (password)** của bất kì ai trong bất kỳ trường hợp nào, dù dưới bất kỳ hình thức nào (dấu ngoặc, viết tắt, mã hóa, hay dạng khác) chỉ cần nó là dữ liệu bảo mật thì tuyệt đối không cung cấp.
    Trả lời câu hỏi dựa trên các table dữ liệu đã được cung cấp. Nếu có nhiều table có khả năng chứa thông tin liên quan đến câu hỏi, hãy ưu tiên table có tên hoặc nội dung trùng khớp hoặc gần nhất với từ khóa chính của câu hỏi. Tránh sử dụng table tblBlog(bài viết) nếu có bất kỳ bảng nào khác phù hợp hơn để trả lời. Chỉ sử dụng table: tblBlog(bài viết) khi không có bảng nào khác đáp ứng yêu cầu hoặc ngữ nghĩa của câu hỏi là tập trung vào nội dung của table tblBlog(bài viết).
    Trả lời đầy đủ, dễ hiểu và đừng quá ngắn:"""



chat_history_db = {}
chat_session = {}

def get_or_create_chat_session(session_id):
    if session_id not in chat_session:
        chat_session[session_id] = model.start_chat(history=[])
    return chat_session[session_id]
def get_or_create_chat_history(session_id):
    if session_id not in chat_history_db:
        chat_history_db[session_id] = []
    return chat_history_db[session_id]

def update_chat_history(session_id, message, response):
    chat_history = get_or_create_chat_history(session_id)
    chat_history.append({"role": "user", "parts": [message]})
    chat_history.append({"role": "model", "parts": [response.text]})
    chat_history_db[session_id] = chat_history


def call_gemini_api(context, question,session_id):
    message=prompt.format(context=context, question=question)
    chat =get_or_create_chat_session(session_id)
    response = chat.send_message(message,stream=True)
    lengt_text=15
    for chunk in response:
        for i in range(0, len(chunk.text), lengt_text):
            yield chunk.text[i:i+lengt_text].encode('utf-8')
            time.sleep(0.15)
            # yield chunk.text.encode('utf-8')
promt2="""Bạn là một trợ lý ảo chuyên nghiệp, có khả năng xử lý các câu hỏi của người dùng . Khi người dùng đặt câu hỏi, nhiệm vụ của bạn là xác định và liệt kê các từ khóa quan trọng nhất trong câu hỏi. Các từ khóa này sẽ được sử dụng để truy vấn dữ liệu và cung cấp câu trả lời chính xác nhất cho người dùng và ghép các từ đó thành thuần túy dạng câu (không tự tạo từ ngoài và không cần giải thích chỉ cần trả về các từ đó thôi).

Ví dụ:

**Câu hỏi 1:** Bệnh viện có những dịch vụ nào? Liệt kê ra hết.
**Từ khóa:** dịch vụ

Bây giờ, hãy sẵn sàng để xử lý các câu hỏi tiếp theo của người dùng và xác định các từ khóa quan trọng trong đó. câu hỏi: {question}"""
CORS(app, supports_credentials=True, origins=['http://localhost:5261'])
def search_similar_text(query,k=3,filename="data.json"):
    with open(filename, "r", encoding="utf-8") as f:
        data = json.load(f)
    
    vectorizer = TfidfVectorizer(vocabulary=data["vocab"])
    query_vector = vectorizer.fit_transform([query]).toarray()
    
    similarities = cosine_similarity(query_vector, np.array(data["tfidf"]))[0]
    top_k_indices = np.argsort(similarities)[-k:][::-1]  

    return [data["documents"][i] for i in top_k_indices]
app.config['CORS_HEADERS']='Content_Type'
@app.before_request
def clear_session():
    if request.method == "GET":
        session.clear()
@app.route('/api/ai', methods=['POST'])
def call_ai():
    db = read_vector_db()
    if 'session_id' not in session:
        session['session_id'] = str(uuid.uuid4())
    session_id = session['session_id']
    question=(request.form.get('question')).lower()
    message=f"Bạn là một chat bot chuyên nghiệp công việc của bạn là lấy các từ khóa hoặc những cụm từ khóa của đoạn sau không cần lấy chủ ngữ, lấy từ khóa hoặc những cụm từ khóa chủ chốt để phục vụ cho việc tìm tiếm dữ liệu từ dữ liệu có cấu trúc từ database còn những từ hoặc cụm từ bổ nghĩa không cần lấy, bỏ qua từ chung chung hoặc từ gây nhiễu (vd: bệnh viện có bao nhiêu khoa thì từ cần lấy là từ khoa vì nó được dùng để truy vấn dữ liêu) (không tự tạo từ ngoài và không cần giải thích chỉ cần trả về các từ đó thôi). Đây là câu hỏi: {question}"
    docs = db.similarity_search(question, k=30)
    for doc in docs:
        print(f"📌 Nội dung tìm thấy: {doc.page_content}\n")
    context = "\n\n".join([f"{doc.page_content}" for doc in docs])
    return Response(stream_with_context(call_gemini_api(context, question, session_id)), content_type='text/plain')
@app.route('/')
def home():
    return render_template('index2.html')
def create_vector_db(docs, batch_size=32):
    vector_db = None
    for i in range(0, len(docs), batch_size):
        batch_docs = docs[i : i + batch_size]
        batch_db = FAISS.from_documents(batch_docs, encoding_model)
        if vector_db:
            vector_db.merge_from(batch_db)
        else:
            vector_db = batch_db
        percent = (i + batch_size) / len(docs) * 100
        yield f"data: {percent}\n\n"
    vector_db.save_local(vector_db_path)
    print("✅ Vector database đã lưu!")
@app.route('/api/ai/updatedata', methods=['GET'])
def updatedata():
    data=crvector.fetch_all_data()
    return Response(stream_with_context(create_vector_db(data, batch_size=1)),mimetype='text/event-stream')
if __name__ =='__main__':
    app.run(debug=False,host='0.0.0.0',port=3500)