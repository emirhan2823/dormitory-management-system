using DormitoryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.DataAccess.Context
{
    public class DormitoryDbContext : DbContext
    {
        public DormitoryDbContext(DbContextOptions<DormitoryDbContext> options) : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<HousingRecord> HousingRecords { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Penalty> Penalties { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Role =====
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleId);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
            });

            // ===== User =====
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired();

                entity.HasOne(e => e.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                // One User can be linked to at most one Student (1:1 optional).
                entity.HasOne(e => e.Student)
                      .WithOne(s => s.User)
                      .HasForeignKey<User>(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Student =====
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.Property(e => e.StudentNumber).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.StudentNumber).IsUnique();
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Program).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Active");
            });

            // ===== Building =====
            modelBuilder.Entity<Building>(entity =>
            {
                entity.HasKey(e => e.BuildingId);
                entity.Property(e => e.BuildingName).IsRequired().HasMaxLength(100);
            });

            // ===== Room =====
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.RoomId);
                entity.Property(e => e.RoomNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("Available");
                entity.Property(e => e.RoomType).HasMaxLength(30);

                entity.HasOne(e => e.Building)
                      .WithMany(b => b.Rooms)
                      .HasForeignKey(e => e.BuildingId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== HousingRecord =====
            modelBuilder.Entity<HousingRecord>(entity =>
            {
                entity.HasKey(e => e.HousingId);
                entity.Property(e => e.HousingStatus).HasMaxLength(20).HasDefaultValue("Active");

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.HousingRecords)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Room)
                      .WithMany(r => r.HousingRecords)
                      .HasForeignKey(e => e.RoomId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Payment =====
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Pending");
                entity.Property(e => e.Semester).HasMaxLength(50);

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Payments)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Penalty =====
            modelBuilder.Entity<Penalty>(entity =>
            {
                entity.HasKey(e => e.PenaltyId);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Reason).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Pending");

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Penalties)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== MaintenanceRequest =====
            modelBuilder.Entity<MaintenanceRequest>(entity =>
            {
                entity.HasKey(e => e.RequestId);
                entity.Property(e => e.IssueTitle).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Priority).HasMaxLength(20).HasDefaultValue("Medium");
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Open");

                entity.HasOne(e => e.Room)
                      .WithMany(r => r.MaintenanceRequests)
                      .HasForeignKey(e => e.RoomId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ReportedByStudent)
                      .WithMany(s => s.MaintenanceRequests)
                      .HasForeignKey(e => e.ReportedByStudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Document =====
            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasKey(e => e.DocumentId);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(200);

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Documents)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Notification =====
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.NotificationId);
                entity.Property(e => e.Message).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Type).HasMaxLength(20).HasDefaultValue("Info");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== AuditLog =====
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.LogId);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ModuleName).IsRequired().HasMaxLength(100);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.AuditLogs)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            SeedData(modelBuilder);
        }

        /// <summary>
        /// Demo seed data. Note: DateTime.Now cannot be used (migrations must be deterministic)
        /// so fixed dates are used.
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            // ===== Roles =====
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "SystemAdmin", Description = "System Administrator" },
                new Role { RoleId = 2, RoleName = "DormitoryManager", Description = "Dormitory Manager" },
                new Role { RoleId = 3, RoleName = "FinanceOfficer", Description = "Finance Officer" },
                new Role { RoleId = 4, RoleName = "DormitoryStaff", Description = "Dormitory Staff" },
                new Role { RoleId = 5, RoleName = "Student", Description = "Student User" }
            );

            // ===== Default Users =====
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "System Administrator",
                    Username = "admin",
                    // Password: Admin123! (SHA256 hash)
                    PasswordHash = "PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=",
                    RoleId = 1,
                    IsActive = true
                },
                new User
                {
                    UserId = 2,
                    FullName = "Ayse Yilmaz",
                    Username = "student",
                    // Password: Student123! (SHA256 hash)
                    PasswordHash = "yyQzBz7bJcp38ERdzb1+fFaBlu7xzVTacijd0ickDi4=",
                    RoleId = 5,
                    IsActive = true,
                    // Linked to Student #1 (Ayse Yilmaz) — allows the student
                    // login to see their own room and maintenance records.
                    StudentId = 1
                }
            );

            // ===== Buildings =====
            modelBuilder.Entity<Building>().HasData(
                new Building { BuildingId = 1, BuildingName = "Block A", Address = "OSTIM Campus, Block A" },
                new Building { BuildingId = 2, BuildingName = "Block B", Address = "OSTIM Campus, Block B" },
                new Building { BuildingId = 3, BuildingName = "Block C", Address = "OSTIM Campus, Block C" },
                new Building { BuildingId = 4, BuildingName = "Block D", Address = "OSTIM Campus, Block D" }
            );

            // ===== Rooms (8 rooms across 4 buildings) =====
            modelBuilder.Entity<Room>().HasData(
                new Room { RoomId = 1, RoomNumber = "A-203", BuildingId = 1, FloorNo = 2, Capacity = 2, OccupiedBeds = 2, Status = "Full", RoomType = "Double" },
                new Room { RoomId = 2, RoomNumber = "A-204", BuildingId = 1, FloorNo = 2, Capacity = 2, OccupiedBeds = 2, Status = "Full", RoomType = "Double" },
                new Room { RoomId = 3, RoomNumber = "B-113", BuildingId = 2, FloorNo = 1, Capacity = 3, OccupiedBeds = 2, Status = "Available", RoomType = "Triple" },
                new Room { RoomId = 4, RoomNumber = "B-115", BuildingId = 2, FloorNo = 1, Capacity = 2, OccupiedBeds = 0, Status = "Available", RoomType = "Double" },
                new Room { RoomId = 5, RoomNumber = "C-307", BuildingId = 3, FloorNo = 3, Capacity = 4, OccupiedBeds = 0, Status = "Available", RoomType = "Quad" },
                new Room { RoomId = 6, RoomNumber = "C-310", BuildingId = 3, FloorNo = 3, Capacity = 2, OccupiedBeds = 0, Status = "Available", RoomType = "Double" },
                new Room { RoomId = 7, RoomNumber = "D-104", BuildingId = 4, FloorNo = 1, Capacity = 3, OccupiedBeds = 0, Status = "Available", RoomType = "Triple" },
                new Room { RoomId = 8, RoomNumber = "D-109", BuildingId = 4, FloorNo = 1, Capacity = 2, OccupiedBeds = 0, Status = "Available", RoomType = "Double" }
            );

            // ===== Students (8 students) =====
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, StudentNumber = "2026001", FullName = "Ayse Yilmaz", Email = "ayse.yilmaz@student.ostimteknik.edu.tr", Phone = "05551234567", Program = "Computer Engineering", Year = 2, Status = "Active" },
                new Student { StudentId = 2, StudentNumber = "2026012", FullName = "Mehmet Kaya", Email = "mehmet.kaya@student.ostimteknik.edu.tr", Phone = "05552345678", Program = "Software Engineering", Year = 1, Status = "Active" },
                new Student { StudentId = 3, StudentNumber = "2026033", FullName = "Elif Demir", Email = "elif.demir@student.ostimteknik.edu.tr", Phone = "05553456789", Program = "Industrial Engineering", Year = 3, Status = "Active" },
                new Student { StudentId = 4, StudentNumber = "2026060", FullName = "Burak Sahin", Email = "burak.sahin@student.ostimteknik.edu.tr", Phone = "05554567890", Program = "Mechanical Engineering", Year = 4, Status = "Active" },
                new Student { StudentId = 5, StudentNumber = "2026088", FullName = "Zeynep Arslan", Email = "zeynep.arslan@student.ostimteknik.edu.tr", Phone = "05555678901", Program = "Civil Engineering", Year = 2, Status = "Left" },
                new Student { StudentId = 6, StudentNumber = "2026105", FullName = "Deniz Ozturk", Email = "deniz.ozturk@student.ostimteknik.edu.tr", Phone = "05556789012", Program = "Electrical Engineering", Year = 1, Status = "Active" },
                new Student { StudentId = 7, StudentNumber = "2026122", FullName = "Canan Aydin", Email = "canan.aydin@student.ostimteknik.edu.tr", Phone = "05557890123", Program = "Software Engineering", Year = 3, Status = "Active" },
                new Student { StudentId = 8, StudentNumber = "2026140", FullName = "Emre Celik", Email = "emre.celik@student.ostimteknik.edu.tr", Phone = "05558901234", Program = "Computer Engineering", Year = 2, Status = "Active" }
            );

            // ===== Housing Records (6 active, 1 checked-out) =====
            modelBuilder.Entity<HousingRecord>().HasData(
                new HousingRecord { HousingId = 1, StudentId = 1, RoomId = 1, CheckInDate = new DateTime(2025, 10, 2), CheckOutDate = null, HousingStatus = "Active" },
                new HousingRecord { HousingId = 2, StudentId = 2, RoomId = 1, CheckInDate = new DateTime(2025, 10, 5), CheckOutDate = null, HousingStatus = "Active" },
                new HousingRecord { HousingId = 3, StudentId = 3, RoomId = 2, CheckInDate = new DateTime(2025, 10, 10), CheckOutDate = null, HousingStatus = "Active" },
                new HousingRecord { HousingId = 4, StudentId = 4, RoomId = 2, CheckInDate = new DateTime(2025, 10, 15), CheckOutDate = null, HousingStatus = "Active" },
                new HousingRecord { HousingId = 5, StudentId = 5, RoomId = 3, CheckInDate = new DateTime(2025, 9, 20), CheckOutDate = new DateTime(2026, 2, 20), HousingStatus = "CheckedOut" },
                new HousingRecord { HousingId = 6, StudentId = 6, RoomId = 3, CheckInDate = new DateTime(2025, 10, 5), CheckOutDate = null, HousingStatus = "Active" },
                new HousingRecord { HousingId = 7, StudentId = 7, RoomId = 3, CheckInDate = new DateTime(2025, 10, 10), CheckOutDate = null, HousingStatus = "Active" }
            );

            // ===== Payments (8 payments, mixed statuses) =====
            modelBuilder.Entity<Payment>().HasData(
                new Payment { PaymentId = 1, StudentId = 1, Amount = 2500m, DueDate = new DateTime(2025, 10, 15), PaidDate = new DateTime(2025, 10, 10), Status = "Paid", Semester = "2025-2026 Fall" },
                new Payment { PaymentId = 2, StudentId = 2, Amount = 2500m, DueDate = new DateTime(2025, 10, 15), PaidDate = new DateTime(2025, 10, 12), Status = "Paid", Semester = "2025-2026 Fall" },
                new Payment { PaymentId = 3, StudentId = 3, Amount = 2500m, DueDate = new DateTime(2025, 11, 15), PaidDate = null, Status = "Pending", Semester = "2025-2026 Fall" },
                new Payment { PaymentId = 4, StudentId = 4, Amount = 2500m, DueDate = new DateTime(2025, 10, 15), PaidDate = null, Status = "Overdue", Semester = "2025-2026 Fall" },
                new Payment { PaymentId = 5, StudentId = 1, Amount = 2750m, DueDate = new DateTime(2026, 2, 15), PaidDate = new DateTime(2026, 2, 10), Status = "Paid", Semester = "2025-2026 Spring" },
                new Payment { PaymentId = 6, StudentId = 2, Amount = 2750m, DueDate = new DateTime(2026, 2, 15), PaidDate = null, Status = "Pending", Semester = "2025-2026 Spring" },
                new Payment { PaymentId = 7, StudentId = 6, Amount = 2750m, DueDate = new DateTime(2026, 2, 15), PaidDate = new DateTime(2026, 2, 14), Status = "Paid", Semester = "2025-2026 Spring" },
                new Payment { PaymentId = 8, StudentId = 7, Amount = 2750m, DueDate = new DateTime(2026, 2, 15), PaidDate = null, Status = "Pending", Semester = "2025-2026 Spring" }
            );

            // ===== Penalties (2 records) =====
            modelBuilder.Entity<Penalty>().HasData(
                new Penalty { PenaltyId = 1, StudentId = 4, Reason = "Late payment fee", Amount = 125m, DueDate = new DateTime(2025, 11, 15), Status = "Pending" },
                new Penalty { PenaltyId = 2, StudentId = 3, Reason = "Dormitory rules violation (noise)", Amount = 250m, DueDate = new DateTime(2025, 12, 20), Status = "Pending" }
            );

            // ===== Maintenance Requests (3 records) =====
            modelBuilder.Entity<MaintenanceRequest>().HasData(
                new MaintenanceRequest { RequestId = 1, RoomId = 1, ReportedByStudentId = 1, IssueTitle = "Tap leakage", Priority = "High", Status = "Assigned", CreatedAt = new DateTime(2025, 10, 8, 10, 30, 0), CompletedAt = null, AssignedStaffId = null },
                new MaintenanceRequest { RequestId = 2, RoomId = 3, ReportedByStudentId = 6, IssueTitle = "Heater not working", Priority = "Medium", Status = "Open", CreatedAt = new DateTime(2025, 10, 15, 14, 15, 0), CompletedAt = null, AssignedStaffId = null },
                new MaintenanceRequest { RequestId = 3, RoomId = 2, ReportedByStudentId = 3, IssueTitle = "Window glass cracked", Priority = "Low", Status = "Closed", CreatedAt = new DateTime(2025, 9, 1, 9, 0, 0), CompletedAt = new DateTime(2025, 9, 5, 16, 0, 0), AssignedStaffId = null }
            );

            // ===== Notifications (2 records for admin) =====
            modelBuilder.Entity<Notification>().HasData(
                new Notification { NotificationId = 1, UserId = 1, Message = "Monthly dormitory occupancy report is ready.", Type = "Info", IsRead = false, CreatedAt = new DateTime(2026, 4, 1, 9, 0, 0) },
                new Notification { NotificationId = 2, UserId = 1, Message = "There are 2 open maintenance requests.", Type = "Warning", IsRead = false, CreatedAt = new DateTime(2026, 4, 10, 14, 0, 0) }
            );
        }
    }
}
