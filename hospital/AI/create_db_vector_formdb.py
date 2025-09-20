import mysql.connector
from langchain_huggingface import HuggingFaceEmbeddings
from langchain_community.vectorstores import FAISS
from langchain_core.documents import Document
from deep_translator import GoogleTranslator
from sentence_transformers import SentenceTransformer
import pyodbc
server = 'LAPTOP-25DCSL9C\SQLEXPRESS' 
database = 'Hospital'

VECTOR_DB_PATH = "database/vector_db"
def translate_table_name(name):
    dictionary = {
        "tbldoctor": "Bác sĩ, Bác sĩ",
        "tblblog": "Bài viết",
        "tblpatient": "Bệnh nhân",
        "tblservicecategory": "Danh mục dịch vụ, Danh mục dịch vụ, loại dịch vụ, loại dịch vụ",
        "tblethnicgroup": "Dân tộc",
        "tblservice": "Dịch vụ, Dịch vụ",
        "tblprescription": "Đơn thuốc",
        "tblbed": "Giường",
        "tblroomtype": "Hạng phòng, Hạng phòng, loại phòng, loại phòng",
        "tbloutpatientrecord": "Hồ sơ ngoại trú",
        "tblinpatientrecord": "Hồ sơ nội trú",
        "tblmedicalrecord": "Hồ sơ y tế",
        "tbldistrict": "Huyện",
        "tblmedicalexamination": "Khám bệnh",
        "tbldepartment": "Khoa, khoa",
        "tblappointment": "Lịch hẹn",
        "tbluser": "Người dùng",
        "tblstaff": "Nhân viên",
        "tbldoctorassignment": "Phân công bác sĩ",
        "tblroom": "Phòng, Phòng, phòng điều trị, phòng điều trị",
        "tbloutpatientclinic": "Phòng khám, Phòng khám",
        "tblslider": "Trình chiếu",
        "tblmedicine": "Thuốc",
        "tblreception": "Tiếp nhận",
        "tblprovince": "Tỉnh",
        "tblcommune": "Xã",
        "tblhamlet": "Xóm"
    }
    return dictionary.get(name, "Không tìm thấy bản dịch")

def translate_column_name(name):
    column_dictionary = {
        "tbluser.userid": "Mã người dùng",  # Định danh duy nhất cho mỗi người dùng trong hệ thống
        "tbluser.avatar": "Ảnh đại diện",  # Hình ảnh cá nhân của người dùng
        "tbluser.name": "Tên người dùng",  # Tên của người sử dụng hệ thống
        "tbluser.address": "Địa chỉ",  # Nơi ở của người dùng
        "tbluser.phonenumber": "Số điện thoại",  # Số liên lạc của người dùng
        "tbluser.username": "Tên đăng nhập",  # Tên dùng để đăng nhập vào hệ thống
        "tbluser.password": "Mật khẩu",  # Mật khẩu để truy cập tài khoản
        "tbluser.roleid": "Mã vai trò",  # Vai trò của người dùng (bác sĩ, nhân viên, quản lý,...)
        "tbluser.email": "Email",  # Địa chỉ email của người dùng
        "tbluser.createddate": "Ngày tạo tài khoản",  # Thời điểm tài khoản được tạo
        "tbluser.isban": "Trạng thái khóa",  # Tài khoản có bị khóa không

        # tblprovince - Bảng tỉnh
        "tblprovince.provinceid": "Mã tỉnh",  # Định danh duy nhất cho tỉnh
        "tblprovince.name": "Tên tỉnh",  # Tên của tỉnh (ví dụ: Nghệ An)

        # tbldistrict - Bảng huyện
        "tbldistrict.districtid": "Mã huyện",  # Định danh duy nhất cho huyện
        "tbldistrict.name": "Tên huyện",  # Tên của huyện (ví dụ: TP Vinh)
        "tbldistrict.provinceid": "Mã tỉnh",  # Liên kết đến tỉnh chứa huyện này

        # tblcommune - Bảng xã
        "tblcommune.communeid": "Mã xã",  # Định danh duy nhất cho xã
        "tblcommune.name": "Tên xã",  # Tên của xã (ví dụ: Xã Diễn Hồng)
        "tblcommune.districtid": "Mã huyện",  # Liên kết đến huyện chứa xã này

        # tblhamlet - Bảng xóm
        "tblhamlet.hamletid": "Mã xóm",  # Định danh duy nhất cho xóm
        "tblhamlet.name": "Tên xóm",  # Tên của xóm (ví dụ: Xóm 1)
        "tblhamlet.communeid": "Mã xã",  # Liên kết đến xã chứa xóm này

        # tblethnicgroup - Bảng dân tộc
        "tblethnicgroup.ethnicid": "Mã dân tộc",  # Định danh duy nhất cho dân tộc
        "tblethnicgroup.name": "Tên dân tộc",  # Tên của dân tộc (ví dụ: Kinh)

        # tblpatient - Bảng bệnh nhân
        "tblpatient.patientid": "Mã bệnh nhân",  # Định danh duy nhất cho bệnh nhân
        "tblpatient.fullname": "Họ tên",  # Tên đầy đủ của bệnh nhân
        "tblpatient.dateofbirth": "Ngày sinh",  # Ngày tháng năm sinh của bệnh nhân
        "tblpatient.gender": "Giới tính",  # Giới tính của bệnh nhân (0: Nam, 1: Nữ)
        "tblpatient.address": "Địa chỉ",  # Địa chỉ nơi ở của bệnh nhân
        "tblpatient.phone": "Số điện thoại",  # Số liên lạc của bệnh nhân
        "tblpatient.email": "Email",  # Địa chỉ email của bệnh nhân
        "tblpatient.createdat": "Thời điểm đăng ký",  # Thời gian bệnh nhân được thêm vào hệ thống
        "tblpatient.personalid": "Số CCCD",  # Số chứng minh nhân dân/căn cước công dân
        "tblpatient.provinceid": "Mã tỉnh",  # Tỉnh nơi bệnh nhân sinh sống
        "tblpatient.districtid": "Mã huyện",  # Huyện nơi bệnh nhân sinh sống
        "tblpatient.communeid": "Mã xã",  # Xã nơi bệnh nhân sinh sống
        "tblpatient.hamletid": "Mã xóm",  # Xóm nơi bệnh nhân sinh sống
        "tblpatient.ethnicid": "Mã dân tộc",  # Dân tộc của bệnh nhân

        # tblservicecategory - Bảng danh mục dịch vụ
        "tblservicecategory.servicecategoryid": "Mã loại dịch vụ",  # Định danh danh mục dịch vụ
        "tblservicecategory.name": "Tên loại dịch vụ",  # Tên danh mục (ví dụ: Chẩn đoán hình ảnh)
        "tblservicecategory.description": "Mô tả loại dịch vụ",  # Mô tả chi tiết về danh mục dịch vụ
        "tblservicecategory.isactive": "Trạng thái hoạt động",  # Danh mục có đang được sử dụng không

        # tblservice - Bảng dịch vụ
        "tblservice.serviceid": "Mã dịch vụ",  # Định danh duy nhất cho dịch vụ
        "tblservice.servicecategoryid": "Mã loại dịch vụ",  # Liên kết đến danh mục dịch vụ
        "tblservice.name": "Tên dịch vụ",  # Tên của dịch vụ (ví dụ: Siêu âm ổ bụng)
        "tblservice.description": "Mô tả dịch vụ",  # Mô tả chi tiết về dịch vụ
        "tblservice.price": "Chi phí của dịch vụ",  # Chi phí của dịch vụ
        "tblservice.isactive": "Trạng thái hoạt động",  # Dịch vụ có đang được cung cấp không

        # tbldepartment - Bảng khoa
        "tbldepartment.departmentid": "Mã khoa",  # Định danh duy nhất cho khoa
        "tbldepartment.name": "Tên khoa",  # Tên của khoa (ví dụ: Khoa Nội tổng quát)
        "tbldepartment.description": "Mô tả của khoa",  # Mô tả chức năng của khoa

        # tbldoctor - Bảng bác sĩ
        "tbldoctor.doctorid": "Mã bác sĩ",  # Định danh duy nhất cho bác sĩ
        "tbldoctor.fullname": "Họ tên bác sĩ",  # Tên đầy đủ của bác sĩ
        "tbldoctor.avartar": "Ảnh đại diện",  # Hình ảnh của bác sĩ (lưu ý: avartar là typo của avatar)
        "tbldoctor.specialization": "Chuyên khoa của bác sĩ",  # Lĩnh vực chuyên môn của bác sĩ
        "tbldoctor.phone": "Số điện thoại của bác sĩ",  # Số liên lạc của bác sĩ
        "tbldoctor.email": "Email của bác sĩ",  # Địa chỉ email của bác sĩ
        "tbldoctor.createdat": "Thời điểm đăng ký",  # Thời gian bác sĩ được thêm vào hệ thống
        "tbldoctor.departmentid": "Bác sĩ thuộc khoa có mã",  # Khoa mà bác sĩ thuộc về
        "tbldoctor.username": "Tên đăng nhập",  # Tên đăng nhập của bác sĩ
        "tbldoctor.password": "Mật khẩu",  # Mật khẩu đăng nhập của bác sĩ

        # tbloutpatientclinic - Bảng phòng khám ngoại trú
        "tbloutpatientclinic.outpatientclinicid": "Mã phòng khám",  # Định danh phòng khám ngoại trú
        "tbloutpatientclinic.departmentid": "Phòng khám thuộc khoa có mã",  # Khoa liên quan đến phòng khám
        "tbloutpatientclinic.name": "Tên phòng khám",  # Tên của phòng khám (ví dụ: Phòng khám Nhi khoa)
        "tbloutpatientclinic.isactive": "Trạng thái hoạt động",  # Phòng khám có đang hoạt động không

        # tblroomtype - Bảng loại phòng
        "tblroomtype.roomtypeid": "Mã hạng phòng",  # Định danh hạng phòng (Thường, VIP,...)
        "tblroomtype.name": "Tên hạng phòng",  # Tên của loại phòng
        "tblroomtype.price": "Chi phí của hạng phòng",  # Giá thuê phòng theo loại

        # tblroom - Bảng phòng
        "tblroom.roomid": "Mã phòng",  # Định danh duy nhất cho phòng
        "tblroom.departmentid": "Phòng thuộc khoa có mã",  # Khoa quản lý phòng này
        "tblroom.roomtypeid": "Mã hạng phòng",  # Loại phòng (Thường, VIP,...)
        "tblroom.roomnumber": "Số phòng",  # Số hiệu của phòng (ví dụ: 101)
        "tblroom.capacity": "Sức chứa của phòng",  # Số giường tối đa trong phòng
        "tblroom.isactive": "Trạng thái hoạt động của phòng",  # Phòng có đang được sử dụng không

        # tblbed - Bảng giường
        "tblbed.bedid": "Mã giường",  # Định danh duy nhất cho giường
        "tblbed.roomid": "Mã phòng",  # Phòng chứa giường này
        "tblbed.isoccupied": "Trạng thái giường",  # Giường có đang được bệnh nhân sử dụng không

        # tblreception - Bảng tiếp nhận
        "tblreception.receptionid": "Mã tiếp nhận",  # Định danh lượt tiếp nhận bệnh nhân
        "tblreception.patientid": "Mã bệnh nhân",  # Bệnh nhân được tiếp nhận
        "tblreception.outpatientclinicid": "Mã phòng khám",  # Phòng khám tiếp nhận bệnh nhân
        "tblreception.receptiondate": "Ngày tiếp nhận",  # Ngày bệnh nhân đến khám
        "tblreception.queuenumber": "Số thứ tự",  # Thứ tự khám của bệnh nhân
        "tblreception.status": "Tình trạng",  # Trạng thái tiếp nhận (Chờ khám, Đã khám,...)

        # tblmedicalexamination - Bảng khám bệnh
        "tblmedicalexamination.medicalexaminationid": "Mã lượt khám",  # Định danh lượt khám
        "tblmedicalexamination.receptionid": "Mã tiếp nhận",  # Liên kết với lượt tiếp nhận
        "tblmedicalexamination.examinationdate": "Thời điểm khám",  # Thời gian khám bệnh
        "tblmedicalexamination.temperature": "Nhiệt độ cơ thể",  # Nhiệt độ của bệnh nhân
        "tblmedicalexamination.bloodpressure": "Huyết áp",  # Chỉ số huyết áp
        "tblmedicalexamination.heartrate": "Nhịp tim",  # Nhịp tim của bệnh nhân
        "tblmedicalexamination.symptoms": "Triệu chứng",  # Triệu chứng bệnh nhân khai báo
        "tblmedicalexamination.diagnosis": "Chẩn đoán",  # Kết luận của bác sĩ

        # tbloutpatientrecord - Bảng hồ sơ ngoại trú
        "tbloutpatientrecord.outpatientrecordid": "Mã hồ sơ ngoại trú",  # Định danh hồ sơ ngoại trú
        "tbloutpatientrecord.medicalexaminationid": "Mã lượt khám",  # Liên kết với lượt khám
        "tbloutpatientrecord.prescription": "Toa thuốc",  # Danh sách thuốc kê cho bệnh nhân
        "tbloutpatientrecord.doctoradvice": "Lời dặn",  # Hướng dẫn của bác sĩ
        "tbloutpatientrecord.followupdate": "Ngày tái khám",  # Ngày bệnh nhân cần quay lại
        "tbloutpatientrecord.createdat": "Thời điểm lập hồ sơ",  # Thời gian tạo hồ sơ

        # tblinpatientrecord - Bảng hồ sơ nội trú
        "tblinpatientrecord.inpatientid": "Mã hồ sơ nội trú",  # Định danh hồ sơ nội trú
        "tblinpatientrecord.medicalexaminationid": "Mã lượt khám",  # Liên kết với lượt khám
        "tblinpatientrecord.admissiondate": "Ngày nhập viện",  # Thời điểm nhập viện
        "tblinpatientrecord.expecteddischargedate": "Ngày dự kiến ra viện",  # Ngày dự kiến xuất viện
        "tblinpatientrecord.actualdischargedate": "Ngày ra viện",  # Ngày thực tế xuất viện
        "tblinpatientrecord.bedid": "Mã giường",  # Giường bệnh nhân nằm
        "tblinpatientrecord.bednumber": "Số giường",  # Số hiệu giường
        "tblinpatientrecord.treatmentdetails": "Thông tin điều trị",  # Chi tiết quá trình điều trị
        "tblinpatientrecord.treatmentmethod": "Phương pháp điều trị",  # Cách thức điều trị
        "tblinpatientrecord.isundertreatment": "Đang điều trị",  # Bệnh nhân còn đang điều trị không

        # tbldoctorassignment - Bảng phân công bác sĩ
        "tbldoctorassignment.assignmentid": "Mã phân công",  # Định danh phân công bác sĩ
        "tbldoctorassignment.doctorid": "Mã bác sĩ",  # Bác sĩ được phân công
        "tbldoctorassignment.departmentid": "Mã khoa",  # Khoa được phân công
        "tbldoctorassignment.assigneddate": "Ngày phân công",  # Ngày thực hiện phân công

        # tblappointment - Bảng lịch hẹn
        "tblappointment.appointmentid": "Mã lịch hẹn",  # Định danh lịch hẹn
        "tblappointment.patientid": "Mã bệnh nhân",  # Bệnh nhân đặt lịch hẹn
        "tblappointment.doctorid": "Mã bác sĩ",  # Bác sĩ được hẹn
        "tblappointment.appointmentdate": "Thời gian hẹn",  # Thời điểm diễn ra lịch hẹn
        "tblappointment.status": "Tình trạng",  # Trạng thái lịch hẹn (Chờ khám, Hoàn thành,...)
        "tblappointment.createdat": "Thời điểm đặt hẹn",  # Thời gian lịch hẹn được tạo

        # tblmedicalrecord - Bảng hồ sơ y tế
        "tblmedicalrecord.recordid": "Mã hồ sơ y tế",  # Định danh hồ sơ y tế
        "tblmedicalrecord.patientid": "Mã bệnh nhân",  # Bệnh nhân sở hữu hồ sơ
        "tblmedicalrecord.doctorid": "Mã bác sĩ",  # Bác sĩ phụ trách
        "tblmedicalrecord.diagnosis": "Chẩn đoán",  # Kết luận y tế
        "tblmedicalrecord.prescription": "Toa thuốc",  # Danh sách thuốc được kê
        "tblmedicalrecord.visitdate": "Ngày thăm khám",  # Ngày bệnh nhân đến khám

        # dạng bào chế
        "tbldosageform.dosageformid": "Mã dạng bào chế",  # Định danh duy nhất cho thuốc
        "tbldosageform.dosageformname": "Tên dạng bào chế", 

        # tblmedicine - Bảng thuốc
        "tblmedicine.medicineid": "Mã thuốc",  # Định danh duy nhất cho thuốc
        "tblmedicine.name": "Tên thuốc",  # Tên biệt dược hoặc tên thương mại
        "tblmedicine.activeingredients": "Hoạt chất",  # Thành phần hoạt chất chính của thuốc
        "tblmedicine.dosageformid": "ID dạng bào chế",  # Khóa ngoại liên kết đến bảng tbldosageform
        "tblmedicine.indications": "Chỉ định",  # Thuốc dùng để điều trị bệnh gì
        "tblmedicine.dosage": "Liều dùng",  # Hướng dẫn về liều lượng
        "tblmedicine.contraindications": "Chống chỉ định",  # Trường hợp không được dùng thuốc
        "tblmedicine.precautions": "Thận trọng",  # Cảnh báo khi dùng thuốc cho các đối tượng đặc biệt
        "tblmedicine.pregnancybreastfeeding": "Dùng cho thai kỳ/cho con bú",  # Hướng dẫn khi dùng cho phụ nữ mang thai hoặc cho con bú
        "tblmedicine.drivingmachineuse": "Ảnh hưởng khi lái xe/vận hành máy",  # Tác động của thuốc đến khả năng lái xe, làm việc
        "tblmedicine.interactions": "Tương tác thuốc",  # Tương tác với thuốc, thực phẩm khác
        "tblmedicine.sideeffects": "Tác dụng phụ",  # Các tác dụng không mong muốn có thể xảy ra
        "tblmedicine.overdosetreatment": "Xử trí quá liều",  # Hướng xử lý khi dùng quá liều
        "tblmedicine.packaging": "Quy cách đóng gói",  # Hộp, vỉ, chai,... và số lượng
        "tblmedicine.storageconditions": "Điều kiện bảo quản",  # Nhiệt độ, độ ẩm, ánh sáng
        "tblmedicine.expirationdate": "Hạn dùng",  # Ngày hết hạn
        "tblmedicine.qualitystandards": "Tiêu chuẩn chất lượng",  # VD: Dược điển VN, WHO, USP,...
        "tblmedicine.manufacturername": "Tên nhà sản xuất",  # Tên công ty sản xuất thuốc
        "tblmedicine.manufactureraddress": "Địa chỉ nhà sản xuất",

        # tblprescription - Bảng đơn thuốc
        "tblprescription.prescriptionid": "Mã đơn thuốc",  # Định danh đơn thuốc
        "tblprescription.recordid": "Mã hồ sơ y tế",  # Liên kết với hồ sơ y tế
        "tblprescription.medicineid": "Mã thuốc",  # Thuốc được kê trong đơn
        "tblprescription.quantity": "Số lượng",  # Số lượng thuốc được kê

        # tblstaff - Bảng nhân viên
        "tblstaff.staffid": "Mã nhân viên",  # Định danh duy nhất cho nhân viên
        "tblstaff.fullname": "Họ tên",  # Tên đầy đủ của nhân viên
        "tblstaff.position": "Chức vụ",  # Vai trò hoặc vị trí của nhân viên
        "tblstaff.phone": "Số điện thoại",  # Số liên lạc của nhân viên
        "tblstaff.email": "Email",  # Địa chỉ email của nhân viên
        "tblstaff.createdat": "Thời điểm đăng ký",  # Thời gian nhân viên được thêm vào hệ thống

        # tblblog - Bảng bài viết
        "tblblog.blogid": "Mã bài viết",  # Định danh duy nhất cho bài viết
        "tblblog.title": "Tiêu đề",  # Tiêu đề của bài viết
        "tblblog.alias": "Tên rút gọn",  # Tên ngắn dùng cho URL
        "tblblog.description": "Tóm tắt",  # Nội dung tóm tắt của bài viết
        "tblblog.detail": "Nội dung",  # Nội dung chi tiết của bài viết
        "tblblog.image": "Hình ảnh",  # Hình ảnh minh họa cho bài viết
        "tblblog.createddate": "Ngày đăng",  # Ngày bài viết được tạo
        "tblblog.modifieddate": "Ngày cập nhật",  # Ngày bài viết được chỉnh sửa
        "tblblog.createdby": "Người đăng",  # Tên người tạo bài viết
        "tblblog.modifiedby": "Người sửa",  # Tên người chỉnh sửa bài viết
        "tblblog.isactive": "Trạng thái hiển thị",  # Bài viết có đang được hiển thị không
        "tblblog.keywords": "Từ khóa",  # Từ khóa liên quan đến bài viết

        # tblslider - Bảng trình chiếu
        "tblslider.sliderid": "Mã slider",  # Định danh duy nhất cho slide
        "tblslider.imagepath": "Đường dẫn ảnh",  # Đường dẫn tới hình ảnh của slide
        "tblslider.title": "Tiêu đề",  # Tiêu đề của slide
        "tblslider.description": "Mô tả",  # Mô tả ngắn về slide
        "tblslider.isactive": "Trạng thái hiển thị",  # Slide có đang được hiển thị không
        "tblslider.displayorder": "Thứ tự hiển thị",  # Thứ tự xuất hiện của slide
        "tblslider.createddate": "Ngày tạo",  # Thời điểm slide được tạo
    }
    return column_dictionary.get(name,name)

def fetch_all_data(file_path="data.txt"):
    conn = pyodbc.connect(
        r"DRIVER={ODBC Driver 17 for SQL Server};"
        r"SERVER=LAPTOP-25DCSL9C\SQLEXPRESS;"
        r"DATABASE=Hospital;"
        r"Trusted_Connection=yes;"
    )

    cursor = conn.cursor()
    
    cursor.execute("SELECT name FROM sys.tables")
    tables = [table[0] for table in cursor.fetchall()]
    
    all_data = []
    for table in tables:
        cursor.execute(f"SELECT * FROM {table}")
        rows = cursor.fetchall()
        columns = [desc[0] for desc in cursor.description]
        
        for row in rows:
            record = {columns[i]: str(row[i]) for i in range(len(row))}
            text_data = f" table: {translate_table_name(table)} " + ", ".join([f" {translate_column_name(f'{table}.{k}')}: {v}" for k, v in record.items()])
            all_data.append(Document(page_content=text_data))
    cursor.close()
    conn.close()
    return all_data

def create_vector_db(docs, batch_size=32):
    embedding_model = HuggingFaceEmbeddings(model_name="VoVanPhuc/unsup-SimCSE-VietNamese-phobert-base") 
    try:
        vector_db = FAISS.load_local(VECTOR_DB_PATH, embeddings=embedding_model)
        print("✅ FAISS loaded from local storage.")
    except:
        vector_db = None
        print("No existing FAISS DB found. Creating a new one.")

    for i in range(0, len(docs), batch_size):
        batch_docs = docs[i : i + batch_size]
        batch_db = FAISS.from_documents(batch_docs, embedding_model)
        if vector_db:
            vector_db.merge_from(batch_db)
        else:
            vector_db = batch_db

        print(f"✅ Processed batch {i // batch_size + 1}/{len(docs) // batch_size + 1}")
    vector_db.save_local(VECTOR_DB_PATH)
    return vector_db

if __name__ == "__main__":
    print("🔄 Đang lấy toàn bộ dữ liệu từ MySQL...")
    data = fetch_all_data()
    
    print("✅ Dữ liệu đã lấy xong")
    
    print("🔄 Đang tạo vector database...")
    vector_db = create_vector_db(data, batch_size=2)
    print("✅ Vector database đã lưu!")
