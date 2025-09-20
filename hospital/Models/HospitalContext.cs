using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace hospital.Models;

public partial class HospitalContext : DbContext
{
    public HospitalContext()
    {
    }

    public HospitalContext(DbContextOptions<HospitalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblContact> TblContacts { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

    public virtual DbSet<Tblbed> Tblbeds { get; set; }

    public virtual DbSet<Tblblog> Tblblogs { get; set; }

    public virtual DbSet<Tblcommune> Tblcommunes { get; set; }

    public virtual DbSet<Tbldepartment> Tbldepartments { get; set; }

    public virtual DbSet<Tbldisease> Tbldiseases { get; set; }

    public virtual DbSet<Tbldiseasegroup> Tbldiseasegroups { get; set; }

    public virtual DbSet<Tbldistrict> Tbldistricts { get; set; }

    public virtual DbSet<Tbldoctor> Tbldoctors { get; set; }

    public virtual DbSet<Tbldosageform> Tbldosageforms { get; set; }

    public virtual DbSet<Tblethnicgroup> Tblethnicgroups { get; set; }

    public virtual DbSet<Tblexaminationstatus> Tblexaminationstatuses { get; set; }

    public virtual DbSet<Tblhamlet> Tblhamlets { get; set; }

    public virtual DbSet<Tblmedicalexamination> Tblmedicalexaminations { get; set; }

    public virtual DbSet<Tblmedicine> Tblmedicines { get; set; }

    public virtual DbSet<Tblmenu> Tblmenus { get; set; }

    public virtual DbSet<Tbloutpatientclinic> Tbloutpatientclinics { get; set; }

    public virtual DbSet<Tbloutpatientregistration> Tbloutpatientregistrations { get; set; }

    public virtual DbSet<Tblpatient> Tblpatients { get; set; }

    public virtual DbSet<Tblpatienttreatmenttype> Tblpatienttreatmenttypes { get; set; }

    public virtual DbSet<Tblprescription> Tblprescriptions { get; set; }

    public virtual DbSet<Tblprescriptiondetail> Tblprescriptiondetails { get; set; }

    public virtual DbSet<Tblprovince> Tblprovinces { get; set; }

    public virtual DbSet<Tblroom> Tblrooms { get; set; }

    public virtual DbSet<Tblroomtype> Tblroomtypes { get; set; }

    public virtual DbSet<Tblservice> Tblservices { get; set; }

    public virtual DbSet<Tblservicecategory> Tblservicecategories { get; set; }

    public virtual DbSet<Tblservicelocation> Tblservicelocations { get; set; }

    public virtual DbSet<Tblservicerequest> Tblservicerequests { get; set; }

    public virtual DbSet<Tblservicerequestdetail> Tblservicerequestdetails { get; set; }

    public virtual DbSet<Tblslider> Tblsliders { get; set; }

    public virtual DbSet<Tbluser> Tblusers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-25DCSL9C\\SQLEXPRESS;Database=Hospital;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblContact>(entity =>
        {
            entity.HasKey(e => e.ContactId).HasName("PK__tblConta__5C66259B71FD9C9A");

            entity.ToTable("tblContact");

            entity.Property(e => e.CreatedBy).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.ModifiedBy).HasMaxLength(150);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.HasKey(e => e.Roleid).HasName("PK__tblRole__CD994BF26976BBF5");

            entity.ToTable("tblRole");

            entity.Property(e => e.Roleid).HasColumnName("roleid");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasDefaultValueSql("(NULL)");
        });

        modelBuilder.Entity<Tblbed>(entity =>
        {
            entity.HasKey(e => e.Bedid).HasName("PK__tblbed__370FD80738116579");

            entity.ToTable("tblbed");

            entity.Property(e => e.Bedid).HasColumnName("bedid");
            entity.Property(e => e.Isoccupied)
                .HasDefaultValue(false)
                .HasColumnName("isoccupied");
            entity.Property(e => e.Roomid).HasColumnName("roomid");

            entity.HasOne(d => d.Room).WithMany(p => p.Tblbeds)
                .HasForeignKey(d => d.Roomid)
                .HasConstraintName("FK__tblbed__roomid__7A672E12");
        });

        modelBuilder.Entity<Tblblog>(entity =>
        {
            entity.HasKey(e => e.Blogid).HasName("PK__tblblog__FA0BA30520CB42EF");

            entity.ToTable("tblblog");

            entity.Property(e => e.Blogid).HasColumnName("blogid");
            entity.Property(e => e.Alias)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("alias");
            entity.Property(e => e.Createdby)
                .HasMaxLength(250)
                .HasColumnName("createdby");
            entity.Property(e => e.Createddate)
                .HasColumnType("datetime")
                .HasColumnName("createddate");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Detail).HasColumnName("detail");
            entity.Property(e => e.Image)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("image");
            entity.Property(e => e.Isactive).HasColumnName("isactive");
            entity.Property(e => e.Keywords).HasColumnName("keywords");
            entity.Property(e => e.Modifiedby)
                .HasMaxLength(500)
                .HasColumnName("modifiedby");
            entity.Property(e => e.Modifieddate)
                .HasColumnType("datetime")
                .HasColumnName("modifieddate");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasColumnName("title");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.Tblblogs)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("FK__tblblog__keyword__2FCF1A8A");
        });

        modelBuilder.Entity<Tblcommune>(entity =>
        {
            entity.HasKey(e => e.Communeid).HasName("PK__tblcommu__6143D6ACFD7272AB");

            entity.ToTable("tblcommune");

            entity.Property(e => e.Communeid).HasColumnName("communeid");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.District).WithMany(p => p.Tblcommunes)
                .HasForeignKey(d => d.Districtid)
                .HasConstraintName("FK__tblcommun__distr__4222D4EF");
        });

        modelBuilder.Entity<Tbldepartment>(entity =>
        {
            entity.HasKey(e => e.Departmentid).HasName("PK__tbldepar__F9B93045FF3F93A1");

            entity.ToTable("tbldepartment");

            entity.Property(e => e.Departmentid).HasColumnName("departmentid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tbldisease>(entity =>
        {
            entity.HasKey(e => e.Diseaseid).HasName("PK__tbldisea__49A2914FCDA07A10");

            entity.ToTable("tbldisease");

            entity.Property(e => e.Diseaseid).HasColumnName("diseaseid");
            entity.Property(e => e.Diseasegroupid).HasColumnName("diseasegroupid");
            entity.Property(e => e.Diseasename)
                .HasMaxLength(255)
                .HasColumnName("diseasename");

            entity.HasOne(d => d.Diseasegroup).WithMany(p => p.Tbldiseases)
                .HasForeignKey(d => d.Diseasegroupid)
                .HasConstraintName("FK__tbldiseas__disea__4CA06362");
        });

        modelBuilder.Entity<Tbldiseasegroup>(entity =>
        {
            entity.HasKey(e => e.Diseasegroupid).HasName("PK__tbldisea__3363F3321029DBAA");

            entity.ToTable("tbldiseasegroup");

            entity.Property(e => e.Diseasegroupid).HasColumnName("diseasegroupid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tbldistrict>(entity =>
        {
            entity.HasKey(e => e.Districtid).HasName("PK__tbldistr__2BD06FC8FFE56D41");

            entity.ToTable("tbldistrict");

            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Provinceid).HasColumnName("provinceid");

            entity.HasOne(d => d.Province).WithMany(p => p.Tbldistricts)
                .HasForeignKey(d => d.Provinceid)
                .HasConstraintName("FK__tbldistri__provi__3F466844");
        });

        modelBuilder.Entity<Tbldoctor>(entity =>
        {
            entity.HasKey(e => e.Doctorid).HasName("PK__tbldocto__722B89AEADE69E8C");

            entity.ToTable("tbldoctor");

            entity.HasIndex(e => e.Email, "UQ__tbldocto__AB6E6164018F48B3").IsUnique();

            entity.HasIndex(e => e.Phone, "UQ__tbldocto__B43B145FC4A5926C").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__tbldocto__F3DBC572C888542B").IsUnique();

            entity.Property(e => e.Doctorid).HasColumnName("doctorid");
            entity.Property(e => e.Avartar).HasColumnName("avartar");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdat");
            entity.Property(e => e.Departmentid).HasColumnName("departmentid");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(100)
                .HasColumnName("fullname");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.Specialization)
                .HasMaxLength(100)
                .HasColumnName("specialization");
            entity.Property(e => e.Strengthexperience).HasColumnName("strengthexperience");
            entity.Property(e => e.Trainingexperience).HasColumnName("trainingexperience");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("username");

            entity.HasOne(d => d.Department).WithMany(p => p.Tbldoctors)
                .HasForeignKey(d => d.Departmentid)
                .HasConstraintName("FK__tbldoctor__depar__5FB337D6");
        });

        modelBuilder.Entity<Tbldosageform>(entity =>
        {
            entity.HasKey(e => e.Dosageformid).HasName("PK__tbldosag__87ED65C148FB17B1");

            entity.ToTable("tbldosageform");

            entity.HasIndex(e => e.Dosageformname, "UQ__tbldosag__8283DD63DA0BB21C").IsUnique();

            entity.Property(e => e.Dosageformid).HasColumnName("dosageformid");
            entity.Property(e => e.Dosageformname)
                .HasMaxLength(100)
                .HasColumnName("dosageformname");
        });

        modelBuilder.Entity<Tblethnicgroup>(entity =>
        {
            entity.HasKey(e => e.Ethnicid).HasName("PK__tblethni__D08BBC1519CF9329");

            entity.ToTable("tblethnicgroup");

            entity.HasIndex(e => e.Name, "UQ__tblethni__72E12F1B85790AB3").IsUnique();

            entity.Property(e => e.Ethnicid).HasColumnName("ethnicid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tblexaminationstatus>(entity =>
        {
            entity.HasKey(e => e.Examinationstatusid).HasName("PK__tblexami__D143A9A254421ECC");

            entity.ToTable("tblexaminationstatus");

            entity.Property(e => e.Examinationstatusid).HasColumnName("examinationstatusid");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tblhamlet>(entity =>
        {
            entity.HasKey(e => e.Hamletid).HasName("PK__tblhamle__4CDACA452F7040A2");

            entity.ToTable("tblhamlet");

            entity.Property(e => e.Hamletid).HasColumnName("hamletid");
            entity.Property(e => e.Communeid).HasColumnName("communeid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.Commune).WithMany(p => p.Tblhamlets)
                .HasForeignKey(d => d.Communeid)
                .HasConstraintName("FK__tblhamlet__commu__44FF419A");
        });

        modelBuilder.Entity<Tblmedicalexamination>(entity =>
        {
            entity.HasKey(e => e.Medicalexaminationid).HasName("PK__tblmedic__590E99BB6A19AEC2");

            entity.ToTable("tblmedicalexamination");

            entity.Property(e => e.Medicalexaminationid).HasColumnName("medicalexaminationid");
            entity.Property(e => e.Bloodpressure)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("bloodpressure");
            entity.Property(e => e.Bmi).HasColumnName("bmi");
            entity.Property(e => e.Bodypartexam).HasColumnName("bodypartexam");
            entity.Property(e => e.Diagnosis).HasColumnName("diagnosis");
            entity.Property(e => e.Diseaseid).HasColumnName("diseaseid");
            entity.Property(e => e.Diseasename).HasColumnName("diseasename");
            entity.Property(e => e.Doctorid).HasColumnName("doctorid");
            entity.Property(e => e.Generalexam).HasColumnName("generalexam");
            entity.Property(e => e.Heartrate).HasColumnName("heartrate");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.Labresults).HasColumnName("labresults");
            entity.Property(e => e.Outpatientregistrationid).HasColumnName("outpatientregistrationid");
            entity.Property(e => e.Temperature).HasColumnName("temperature");
            entity.Property(e => e.Treatmenttypeid).HasColumnName("treatmenttypeid");
            entity.Property(e => e.Weight).HasColumnName("weight");

            entity.HasOne(d => d.Disease).WithMany(p => p.Tblmedicalexaminations)
                .HasForeignKey(d => d.Diseaseid)
                .HasConstraintName("FK__tblmedica__disea__0B91BA14");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Tblmedicalexaminations)
                .HasForeignKey(d => d.Doctorid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblmedica__docto__0C85DE4D");

            entity.HasOne(d => d.Outpatientregistration).WithMany(p => p.Tblmedicalexaminations)
                .HasForeignKey(d => d.Outpatientregistrationid)
                .HasConstraintName("FK__tblmedica__outpa__0A9D95DB");

            entity.HasOne(d => d.Treatmenttype).WithMany(p => p.Tblmedicalexaminations)
                .HasForeignKey(d => d.Treatmenttypeid)
                .HasConstraintName("FK__tblmedica__treat__09A971A2");
        });

        modelBuilder.Entity<Tblmedicine>(entity =>
        {
            entity.HasKey(e => e.Medicineid).HasName("PK__tblmedic__B96137A65E3305EA");

            entity.ToTable("tblmedicine");

            entity.HasIndex(e => e.Name, "UQ__tblmedic__72E12F1B44F3CCBE").IsUnique();

            entity.Property(e => e.Medicineid).HasColumnName("medicineid");
            entity.Property(e => e.Activeingredients).HasColumnName("activeingredients");
            entity.Property(e => e.Contraindications).HasColumnName("contraindications");
            entity.Property(e => e.Dosage).HasColumnName("dosage");
            entity.Property(e => e.Dosageformid).HasColumnName("dosageformid");
            entity.Property(e => e.Drivingmachineuse).HasColumnName("drivingmachineuse");
            entity.Property(e => e.Expirationdate).HasColumnName("expirationdate");
            entity.Property(e => e.Indications).HasColumnName("indications");
            entity.Property(e => e.Interactions).HasColumnName("interactions");
            entity.Property(e => e.Manufactureraddress).HasColumnName("manufactureraddress");
            entity.Property(e => e.Manufacturername)
                .HasMaxLength(255)
                .HasColumnName("manufacturername");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Overdosetreatment).HasColumnName("overdosetreatment");
            entity.Property(e => e.Packaging)
                .HasMaxLength(255)
                .HasColumnName("packaging");
            entity.Property(e => e.Precautions).HasColumnName("precautions");
            entity.Property(e => e.Pregnancybreastfeeding).HasColumnName("pregnancybreastfeeding");
            entity.Property(e => e.Qualitystandards).HasColumnName("qualitystandards");
            entity.Property(e => e.Sideeffects).HasColumnName("sideeffects");
            entity.Property(e => e.Storageconditions).HasColumnName("storageconditions");

            entity.HasOne(d => d.Dosageform).WithMany(p => p.Tblmedicines)
                .HasForeignKey(d => d.Dosageformid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblmedici__dosag__1332DBDC");
        });

        modelBuilder.Entity<Tblmenu>(entity =>
        {
            entity.HasKey(e => e.Menuid).HasName("PK__tblmenu__3B5F7D5C062156CB");

            entity.ToTable("tblmenu");

            entity.Property(e => e.Menuid).HasColumnName("menuid");
            entity.Property(e => e.Createddate)
                .HasColumnType("datetime")
                .HasColumnName("createddate");
            entity.Property(e => e.Isactive).HasColumnName("isactive");
            entity.Property(e => e.Levels).HasColumnName("levels");
            entity.Property(e => e.Link)
                .HasMaxLength(250)
                .HasColumnName("link");
            entity.Property(e => e.Modifieddate)
                .HasColumnType("datetime")
                .HasColumnName("modifieddate");
            entity.Property(e => e.Parentid).HasColumnName("parentid");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Tbloutpatientclinic>(entity =>
        {
            entity.HasKey(e => e.Outpatientclinicid).HasName("PK__tbloutpa__B6935E2EE7EBF468");

            entity.ToTable("tbloutpatientclinic");

            entity.HasIndex(e => e.Name, "UQ__tbloutpa__72E12F1BE7BDC7B2").IsUnique();

            entity.Property(e => e.Outpatientclinicid).HasColumnName("outpatientclinicid");
            entity.Property(e => e.Departmentid).HasColumnName("departmentid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.Department).WithMany(p => p.Tbloutpatientclinics)
                .HasForeignKey(d => d.Departmentid)
                .HasConstraintName("FK__tbloutpat__depar__6477ECF3");
        });

        modelBuilder.Entity<Tbloutpatientregistration>(entity =>
        {
            entity.HasKey(e => e.Outpatientregistrationid).HasName("PK__tbloutpa__1ACB3B1900374E84");

            entity.ToTable("tbloutpatientregistration");

            entity.Property(e => e.Outpatientregistrationid).HasColumnName("outpatientregistrationid");
            entity.Property(e => e.Departmentid).HasColumnName("departmentid");
            entity.Property(e => e.Examinationendtime)
                .HasColumnType("datetime")
                .HasColumnName("examinationendtime");
            entity.Property(e => e.Examinationstarttime)
                .HasColumnType("datetime")
                .HasColumnName("examinationstarttime");
            entity.Property(e => e.Examinationstatusid).HasColumnName("examinationstatusid");
            entity.Property(e => e.Outpatientclinicid).HasColumnName("outpatientclinicid");
            entity.Property(e => e.Patientid).HasColumnName("patientid");
            entity.Property(e => e.Queueorder).HasColumnName("queueorder");
            entity.Property(e => e.Registrationtime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("registrationtime");

            entity.HasOne(d => d.Department).WithMany(p => p.Tbloutpatientregistrations)
                .HasForeignKey(d => d.Departmentid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tbloutpat__depar__02FC7413");

            entity.HasOne(d => d.Examinationstatus).WithMany(p => p.Tbloutpatientregistrations)
                .HasForeignKey(d => d.Examinationstatusid)
                .HasConstraintName("FK__tbloutpat__exami__04E4BC85");

            entity.HasOne(d => d.Outpatientclinic).WithMany(p => p.Tbloutpatientregistrations)
                .HasForeignKey(d => d.Outpatientclinicid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tbloutpat__outpa__03F0984C");

            entity.HasOne(d => d.Patient).WithMany(p => p.Tbloutpatientregistrations)
                .HasForeignKey(d => d.Patientid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tbloutpat__patie__02084FDA");
        });

        modelBuilder.Entity<Tblpatient>(entity =>
        {
            entity.HasKey(e => e.Patientid).HasName("PK__tblpatie__A17101B4297F994F");

            entity.ToTable("tblpatient");

            entity.HasIndex(e => e.Personalid, "UQ__tblpatie__1BEB573001DCAF1F").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__tblpatie__AB6E616465187E68").IsUnique();

            entity.HasIndex(e => e.Phone, "UQ__tblpatie__B43B145FB184788D").IsUnique();

            entity.Property(e => e.Patientid).HasColumnName("patientid");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.Communeid).HasColumnName("communeid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createdat");
            entity.Property(e => e.Dateofbirth).HasColumnName("dateofbirth");
            entity.Property(e => e.Districtid).HasColumnName("districtid");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Ethnicid).HasColumnName("ethnicid");
            entity.Property(e => e.Fullname)
                .HasMaxLength(100)
                .HasColumnName("fullname");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Hamletid).HasColumnName("hamletid");
            entity.Property(e => e.Personalid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("personalid");
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.Provinceid).HasColumnName("provinceid");

            entity.HasOne(d => d.Commune).WithMany(p => p.Tblpatients)
                .HasForeignKey(d => d.Communeid)
                .HasConstraintName("FK__tblpatien__commu__5535A963");

            entity.HasOne(d => d.District).WithMany(p => p.Tblpatients)
                .HasForeignKey(d => d.Districtid)
                .HasConstraintName("FK__tblpatien__distr__5441852A");

            entity.HasOne(d => d.Ethnic).WithMany(p => p.Tblpatients)
                .HasForeignKey(d => d.Ethnicid)
                .HasConstraintName("FK__tblpatien__ethni__571DF1D5");

            entity.HasOne(d => d.Hamlet).WithMany(p => p.Tblpatients)
                .HasForeignKey(d => d.Hamletid)
                .HasConstraintName("FK__tblpatien__hamle__5629CD9C");

            entity.HasOne(d => d.Province).WithMany(p => p.Tblpatients)
                .HasForeignKey(d => d.Provinceid)
                .HasConstraintName("FK__tblpatien__provi__534D60F1");
        });

        modelBuilder.Entity<Tblpatienttreatmenttype>(entity =>
        {
            entity.HasKey(e => e.Treatmenttypeid).HasName("PK__tblpatie__2A29B1B942D61ACC");

            entity.ToTable("tblpatienttreatmenttype");

            entity.Property(e => e.Treatmenttypeid).HasColumnName("treatmenttypeid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tblprescription>(entity =>
        {
            entity.HasKey(e => e.Prescriptionid).HasName("PK__tblpresc__7927E00CB535945E");

            entity.ToTable("tblprescription");

            entity.Property(e => e.Prescriptionid).HasColumnName("prescriptionid");
            entity.Property(e => e.Doctoradvice).HasColumnName("doctoradvice");
            entity.Property(e => e.Doctorid).HasColumnName("doctorid");
            entity.Property(e => e.Medicalexaminationid).HasColumnName("medicalexaminationid");
            entity.Property(e => e.Prescriptiondate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("prescriptiondate");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Tblprescriptions)
                .HasForeignKey(d => d.Doctorid)
                .HasConstraintName("FK__tblprescr__docto__17F790F9");

            entity.HasOne(d => d.Medicalexamination).WithMany(p => p.Tblprescriptions)
                .HasForeignKey(d => d.Medicalexaminationid)
                .HasConstraintName("FK__tblprescr__medic__17036CC0");
        });

        modelBuilder.Entity<Tblprescriptiondetail>(entity =>
        {
            entity.HasKey(e => e.Prescriptiondetailid).HasName("PK__tblpresc__E8505529F391E38C");

            entity.ToTable("tblprescriptiondetail");

            entity.Property(e => e.Prescriptiondetailid).HasColumnName("prescriptiondetailid");
            entity.Property(e => e.Afternoondose)
                .HasDefaultValue(0)
                .HasColumnName("afternoondose");
            entity.Property(e => e.Eveningdose)
                .HasDefaultValue(0)
                .HasColumnName("eveningdose");
            entity.Property(e => e.Medicineid).HasColumnName("medicineid");
            entity.Property(e => e.Morningdose)
                .HasDefaultValue(0)
                .HasColumnName("morningdose");
            entity.Property(e => e.Noondose)
                .HasDefaultValue(0)
                .HasColumnName("noondose");
            entity.Property(e => e.Prescriptionid).HasColumnName("prescriptionid");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Usageinstructions).HasColumnName("usageinstructions");

            entity.HasOne(d => d.Medicine).WithMany(p => p.Tblprescriptiondetails)
                .HasForeignKey(d => d.Medicineid)
                .HasConstraintName("FK__tblprescr__medic__1F98B2C1");

            entity.HasOne(d => d.Prescription).WithMany(p => p.Tblprescriptiondetails)
                .HasForeignKey(d => d.Prescriptionid)
                .HasConstraintName("FK__tblprescr__presc__1EA48E88");
        });

        modelBuilder.Entity<Tblprovince>(entity =>
        {
            entity.HasKey(e => e.Provinceid).HasName("PK__tblprovi__20BE03176A851F90");

            entity.ToTable("tblprovince");

            entity.Property(e => e.Provinceid).HasColumnName("provinceid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tblroom>(entity =>
        {
            entity.HasKey(e => e.Roomid).HasName("PK__tblroom__6CC40996254D9BA1");

            entity.ToTable("tblroom");

            entity.Property(e => e.Roomid).HasColumnName("roomid");
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.Departmentid).HasColumnName("departmentid");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Roomnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("roomnumber");
            entity.Property(e => e.Roomtypeid).HasColumnName("roomtypeid");

            entity.HasOne(d => d.Department).WithMany(p => p.Tblrooms)
                .HasForeignKey(d => d.Departmentid)
                .HasConstraintName("FK__tblroom__departm__75A278F5");

            entity.HasOne(d => d.Roomtype).WithMany(p => p.Tblrooms)
                .HasForeignKey(d => d.Roomtypeid)
                .HasConstraintName("FK__tblroom__roomtyp__76969D2E");
        });

        modelBuilder.Entity<Tblroomtype>(entity =>
        {
            entity.HasKey(e => e.Roomtypeid).HasName("PK__tblroomt__671CD9AA5C29E278");

            entity.ToTable("tblroomtype");

            entity.HasIndex(e => e.Name, "UQ__tblroomt__72E12F1B17B7D94F").IsUnique();

            entity.Property(e => e.Roomtypeid).HasColumnName("roomtypeid");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");
        });

        modelBuilder.Entity<Tblservice>(entity =>
        {
            entity.HasKey(e => e.Serviceid).HasName("PK__tblservi__45516CA7CA257649");

            entity.ToTable("tblservice");

            entity.Property(e => e.Serviceid).HasColumnName("serviceid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");
            entity.Property(e => e.Servicecategoryid).HasColumnName("servicecategoryid");

            entity.HasOne(d => d.Servicecategory).WithMany(p => p.Tblservices)
                .HasForeignKey(d => d.Servicecategoryid)
                .HasConstraintName("FK__tblservic__servi__6B24EA82");
        });

        modelBuilder.Entity<Tblservicecategory>(entity =>
        {
            entity.HasKey(e => e.Servicecategoryid).HasName("PK__tblservi__77EF4F7E38D4457D");

            entity.ToTable("tblservicecategory");

            entity.Property(e => e.Servicecategoryid).HasColumnName("servicecategoryid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tblservicelocation>(entity =>
        {
            entity.HasKey(e => e.Servicelocationid).HasName("PK__tblservi__6DE6F2809EA27416");

            entity.ToTable("tblservicelocation");

            entity.Property(e => e.Servicelocationid).HasColumnName("servicelocationid");
            entity.Property(e => e.Outpatientclinicid).HasColumnName("outpatientclinicid");
            entity.Property(e => e.Serviceid).HasColumnName("serviceid");

            entity.HasOne(d => d.Outpatientclinic).WithMany(p => p.Tblservicelocations)
                .HasForeignKey(d => d.Outpatientclinicid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblservic__outpa__6EF57B66");

            entity.HasOne(d => d.Service).WithMany(p => p.Tblservicelocations)
                .HasForeignKey(d => d.Serviceid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblservic__servi__6E01572D");
        });

        modelBuilder.Entity<Tblservicerequest>(entity =>
        {
            entity.HasKey(e => e.Servicerequestid).HasName("PK__tblservi__BD047C5CA5D81B02");

            entity.ToTable("tblservicerequest");

            entity.Property(e => e.Servicerequestid).HasColumnName("servicerequestid");
            entity.Property(e => e.Doctorid).HasColumnName("doctorid");
            entity.Property(e => e.Medicalexaminationid).HasColumnName("medicalexaminationid");
            entity.Property(e => e.Patientid).HasColumnName("patientid");
            entity.Property(e => e.Requesttime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("requesttime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Tblservicerequests)
                .HasForeignKey(d => d.Doctorid)
                .HasConstraintName("FK__tblservic__docto__245D67DE");

            entity.HasOne(d => d.Medicalexamination).WithMany(p => p.Tblservicerequests)
                .HasForeignKey(d => d.Medicalexaminationid)
                .HasConstraintName("FK__tblservic__medic__25518C17");

            entity.HasOne(d => d.Patient).WithMany(p => p.Tblservicerequests)
                .HasForeignKey(d => d.Patientid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblservic__patie__236943A5");
        });

        modelBuilder.Entity<Tblservicerequestdetail>(entity =>
        {
            entity.HasKey(e => e.Servicerequestdetailid).HasName("PK__tblservi__F25F53C87BA4A12A");

            entity.ToTable("tblservicerequestdetail");

            entity.Property(e => e.Servicerequestdetailid).HasColumnName("servicerequestdetailid");
            entity.Property(e => e.Endtime)
                .HasColumnType("datetime")
                .HasColumnName("endtime");
            entity.Property(e => e.Outpatientclinicid).HasColumnName("outpatientclinicid");
            entity.Property(e => e.Queueorder).HasColumnName("queueorder");
            entity.Property(e => e.Result).HasColumnName("result");
            entity.Property(e => e.Resultimage)
                .HasMaxLength(500)
                .HasColumnName("resultimage");
            entity.Property(e => e.Serviceid).HasColumnName("serviceid");
            entity.Property(e => e.Servicerequestid).HasColumnName("servicerequestid");
            entity.Property(e => e.Starttime)
                .HasColumnType("datetime")
                .HasColumnName("starttime");
            entity.Property(e => e.Status)
                .HasDefaultValue(1)
                .HasColumnName("status");

            entity.HasOne(d => d.Outpatientclinic).WithMany(p => p.Tblservicerequestdetails)
                .HasForeignKey(d => d.Outpatientclinicid)
                .HasConstraintName("FK__tblservic__outpa__2B0A656D");

            entity.HasOne(d => d.Service).WithMany(p => p.Tblservicerequestdetails)
                .HasForeignKey(d => d.Serviceid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblservic__servi__2A164134");

            entity.HasOne(d => d.Servicerequest).WithMany(p => p.Tblservicerequestdetails)
                .HasForeignKey(d => d.Servicerequestid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tblservic__servi__29221CFB");
        });

        modelBuilder.Entity<Tblslider>(entity =>
        {
            entity.HasKey(e => e.Sliderid).HasName("PK__tblslide__14574856036BF494");

            entity.ToTable("tblslider");

            entity.Property(e => e.Sliderid).HasColumnName("sliderid");
            entity.Property(e => e.Createddate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createddate");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Displayorder)
                .HasDefaultValue(0)
                .HasColumnName("displayorder");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("imagepath");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Tbluser>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("PK__tbluser__CBA1B25760231BB3");

            entity.ToTable("tbluser");

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Avatar).HasColumnName("avatar");
            entity.Property(e => e.Createddate)
                .HasColumnType("datetime")
                .HasColumnName("createddate");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("phonenumber");
            entity.Property(e => e.Roleid).HasColumnName("roleid");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("username");

            entity.HasOne(d => d.Role).WithMany(p => p.Tblusers)
                .HasForeignKey(d => d.Roleid)
                .HasConstraintName("FK__tbluser__IsActiv__3A81B327");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
