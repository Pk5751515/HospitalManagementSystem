namespace HospitalManagementSystem.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Appointments",
                c => new
                {
                    AppointmentId = c.Int(nullable: false, identity: true),
                    PatientId = c.Int(nullable: false),
                    DoctorId = c.Int(nullable: false),
                    SlotDateTime = c.DateTime(nullable: false),
                    Status = c.String(),
                    CreatedAt = c.DateTime(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                    Doctor_UserId = c.String(maxLength: 128),
                    Patient_UserId = c.String(maxLength: 128),
                })
                .PrimaryKey(t => t.AppointmentId)
                .ForeignKey("dbo.Doctors", t => t.Doctor_UserId)
                .ForeignKey("dbo.Patients", t => t.Patient_UserId)
                .Index(t => t.Doctor_UserId)
                .Index(t => t.Patient_UserId);

            CreateTable(
                "dbo.Doctors",
                c => new
                {
                    UserId = c.String(nullable: false, maxLength: 128),
                    SpecialtyId = c.Int(nullable: false),
                    Qualifications = c.String(),
                    ConsultationFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                })
                .PrimaryKey(t => t.UserId)
                .ForeignKey("dbo.Specialties", t => t.SpecialtyId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.SpecialtyId);

            CreateTable(
                "dbo.Schedules",
                c => new
                {
                    ScheduleId = c.Int(nullable: false, identity: true),
                    DoctorId = c.Int(nullable: false),
                    Weekday = c.Int(nullable: false),
                    StartTime = c.Time(nullable: false, precision: 7),
                    EndTime = c.Time(nullable: false, precision: 7),
                    SlotDuration = c.Int(nullable: false),
                    Doctor_UserId = c.String(maxLength: 128),
                })
                .PrimaryKey(t => t.ScheduleId)
                .ForeignKey("dbo.Doctors", t => t.Doctor_UserId)
                .Index(t => t.Doctor_UserId);

            CreateTable(
                "dbo.Specialties",
                c => new
                {
                    SpecialtyId = c.Int(nullable: false, identity: true),
                    Name = c.String(),
                    Description = c.String(),
                })
                .PrimaryKey(t => t.SpecialtyId);

            CreateTable(
                "dbo.AspNetUsers",
                c => new
                {
                    Id = c.String(nullable: false, maxLength: 128),
                    Email = c.String(maxLength: 256),
                    EmailConfirmed = c.Boolean(nullable: false),
                    PasswordHash = c.String(),
                    SecurityStamp = c.String(),
                    PhoneNumber = c.String(),
                    PhoneNumberConfirmed = c.Boolean(nullable: false),
                    TwoFactorEnabled = c.Boolean(nullable: false),
                    LockoutEndDateUtc = c.DateTime(),
                    LockoutEnabled = c.Boolean(nullable: false),
                    AccessFailedCount = c.Int(nullable: false),
                    UserName = c.String(nullable: false, maxLength: 256),
                })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");

            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    UserId = c.String(nullable: false, maxLength: 128),
                    ClaimType = c.String(),
                    ClaimValue = c.String(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);

            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                {
                    LoginProvider = c.String(nullable: false, maxLength: 128),
                    ProviderKey = c.String(nullable: false, maxLength: 128),
                    UserId = c.String(nullable: false, maxLength: 128),
                })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);

            CreateTable(
                "dbo.Patients",
                c => new
                {
                    UserId = c.String(nullable: false, maxLength: 128),
                    PatientId = c.Int(nullable: false),
                    NationalId = c.String(),
                    DOB = c.DateTime(nullable: false),
                    Gender = c.String(),
                    Address = c.String(),
                    EmergencyContact = c.String(),
                })
                .PrimaryKey(t => t.UserId)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);

            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                {
                    UserId = c.String(nullable: false, maxLength: 128),
                    RoleId = c.String(nullable: false, maxLength: 128),
                })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);

            CreateTable(
                "dbo.Visits",
                c => new
                {
                    VisitId = c.Int(nullable: false, identity: true),
                    AppointmentId = c.Int(nullable: false),
                    DoctorId = c.Int(nullable: false),
                    PatientId = c.Int(nullable: false),
                    Notes = c.String(),
                    Diagnosis = c.String(),
                    CreatedAt = c.DateTime(nullable: false),
                    Doctor_UserId = c.String(maxLength: 128),
                    Patient_UserId = c.String(maxLength: 128),
                })
                .PrimaryKey(t => t.VisitId)
                .ForeignKey("dbo.Appointments", t => t.AppointmentId, cascadeDelete: true)
                .ForeignKey("dbo.Doctors", t => t.Doctor_UserId)
                .ForeignKey("dbo.Patients", t => t.Patient_UserId)
                .Index(t => t.AppointmentId)
                .Index(t => t.Doctor_UserId)
                .Index(t => t.Patient_UserId);

            CreateTable(
                "dbo.Invoices",
                c => new
                {
                    InvoiceId = c.Int(nullable: false, identity: true),
                    VisitId = c.Int(nullable: false),
                    PatientId = c.Int(nullable: false),
                    Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    Status = c.String(),
                    IssuedAt = c.DateTime(nullable: false),
                    Patient_UserId = c.String(maxLength: 128),
                })
                .PrimaryKey(t => t.InvoiceId)
                .ForeignKey("dbo.Patients", t => t.Patient_UserId)
                .ForeignKey("dbo.Visits", t => t.VisitId, cascadeDelete: true)
                .Index(t => t.VisitId)
                .Index(t => t.Patient_UserId);

            CreateTable(
                "dbo.Payments",
                c => new
                {
                    PaymentId = c.Int(nullable: false, identity: true),
                    InvoiceId = c.Int(nullable: false),
                    Method = c.String(),
                    Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    TransactionRef = c.String(),
                    PaidAt = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.PaymentId)
                .ForeignKey("dbo.Invoices", t => t.InvoiceId, cascadeDelete: true)
                .Index(t => t.InvoiceId);

            CreateTable(
                "dbo.Prescriptions",
                c => new
                {
                    PrescriptionId = c.Int(nullable: false, identity: true),
                    VisitId = c.Int(nullable: false),
                    MedicationList = c.String(),
                    Instructions = c.String(),
                    CreatedAt = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.PrescriptionId)
                .ForeignKey("dbo.Visits", t => t.VisitId, cascadeDelete: true)
                .Index(t => t.VisitId);

            CreateTable(
                "dbo.AuditLogs",
                c => new
                {
                    LogId = c.Int(nullable: false, identity: true),
                    UserId = c.String(),
                    Action = c.String(),
                    Entity = c.String(),
                    EntityId = c.Int(),
                    Timestamp = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.LogId);

            CreateTable(
                "dbo.AspNetRoles",
                c => new
                {
                    Id = c.String(nullable: false, maxLength: 128),
                    Name = c.String(nullable: false, maxLength: 256),
                })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");

        }

        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.Appointments", "Patient_UserId", "dbo.Patients");
            DropForeignKey("dbo.Prescriptions", "VisitId", "dbo.Visits");
            DropForeignKey("dbo.Visits", "Patient_UserId", "dbo.Patients");
            DropForeignKey("dbo.Invoices", "VisitId", "dbo.Visits");
            DropForeignKey("dbo.Payments", "InvoiceId", "dbo.Invoices");
            DropForeignKey("dbo.Invoices", "Patient_UserId", "dbo.Patients");
            DropForeignKey("dbo.Visits", "Doctor_UserId", "dbo.Doctors");
            DropForeignKey("dbo.Visits", "AppointmentId", "dbo.Appointments");
            DropForeignKey("dbo.Doctors", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Patients", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Doctors", "SpecialtyId", "dbo.Specialties");
            DropForeignKey("dbo.Schedules", "Doctor_UserId", "dbo.Doctors");
            DropForeignKey("dbo.Appointments", "Doctor_UserId", "dbo.Doctors");
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Prescriptions", new[] { "VisitId" });
            DropIndex("dbo.Payments", new[] { "InvoiceId" });
            DropIndex("dbo.Invoices", new[] { "Patient_UserId" });
            DropIndex("dbo.Invoices", new[] { "VisitId" });
            DropIndex("dbo.Visits", new[] { "Patient_UserId" });
            DropIndex("dbo.Visits", new[] { "Doctor_UserId" });
            DropIndex("dbo.Visits", new[] { "AppointmentId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.Patients", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.Schedules", new[] { "Doctor_UserId" });
            DropIndex("dbo.Doctors", new[] { "SpecialtyId" });
            DropIndex("dbo.Doctors", new[] { "UserId" });
            DropIndex("dbo.Appointments", new[] { "Patient_UserId" });
            DropIndex("dbo.Appointments", new[] { "Doctor_UserId" });
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.AuditLogs");
            DropTable("dbo.Prescriptions");
            DropTable("dbo.Payments");
            DropTable("dbo.Invoices");
            DropTable("dbo.Visits");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.Patients");
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.Specialties");
            DropTable("dbo.Schedules");
            DropTable("dbo.Doctors");
            DropTable("dbo.Appointments");
        }
    }
}
