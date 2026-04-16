# Dormitory Management System (DMS)

**OSTİM Technical University · SENG321 · 2026 Spring Semester**

Prepared by: Ulaş Sarp Kaya (220201035), Emirhan Yıldız (220201016), Kaan Güllü (220201007)

---

## Proje Yapısı ve Rapor Eşleştirmesi

```
DormitoryManagementSystem/
├── Domain/                          ← Rapor Bölüm 1: Domain Layer
│   └── Entities/
│       ├── Role.cs                  ← Rapor Bölüm 6: Roles tablosu
│       ├── User.cs                  ← Rapor Bölüm 3 & 6: User sınıfı
│       ├── Student.cs               ← Rapor Bölüm 3 & 6: Student sınıfı
│       ├── Building.cs              ← Rapor Bölüm 6: Buildings tablosu
│       ├── Room.cs                  ← Rapor Bölüm 3 & 6: Room sınıfı
│       ├── HousingRecord.cs         ← Rapor Bölüm 6: Housing Records tablosu
│       ├── Payment.cs               ← Rapor Bölüm 3 & 6: Payment sınıfı
│       ├── Penalty.cs               ← Rapor Bölüm 6: Penalties tablosu
│       ├── MaintenanceRequest.cs    ← Rapor Bölüm 3 & 6: MaintenanceRequest sınıfı
│       ├── Document.cs              ← Rapor Bölüm 6: Documents tablosu
│       ├── Notification.cs          ← Rapor Bölüm 6: Notifications tablosu
│       └── AuditLog.cs              ← Rapor Bölüm 6: Audit Logs tablosu
│
├── DataAccess/                      ← Rapor Bölüm 1: Data Access Layer
│   ├── Context/
│   │   └── DormitoryDbContext.cs    ← Rapor Bölüm 6: Tüm tablo tanımları, ilişkiler, 3NF
│   └── Repositories/
│       ├── IRepository.cs           ← Rapor Bölüm 1: Repository pattern
│       ├── Repository.cs            ← Rapor Bölüm 1: EF Core implementasyonu
│       ├── IUnitOfWork.cs           ← Transaction handling
│       └── UnitOfWork.cs            ← Transaction handling
│
├── Business/                        ← Rapor Bölüm 1: Business Layer
│   └── Services/
│       ├── Interfaces/
│       │   ├── IAuthService.cs      ← Rapor Bölüm 2 - Modül 1
│       │   ├── IUserService.cs      ← Rapor Bölüm 2 - Modül 2
│       │   ├── IStudentService.cs   ← Rapor Bölüm 2 - Modül 3
│       │   ├── IRoomService.cs      ← Rapor Bölüm 2 - Modül 4
│       │   ├── IHousingService.cs   ← Rapor Bölüm 2 - Modül 5
│       │   ├── IPaymentService.cs   ← Rapor Bölüm 2 - Modül 6
│       │   ├── IMaintenanceService.cs ← Rapor Bölüm 2 - Modül 7
│       │   ├── IDashboardService.cs ← Rapor Bölüm 2 - Modül 8
│       │   └── INotificationAuditService.cs ← Rapor Bölüm 2 - Modül 9
│       └── Implementations/
│           ├── AuthService.cs       ← Modül 1: Login, Logout, ChangePassword
│           ├── UserService.cs       ← Modül 2: User/Role CRUD
│           ├── StudentService.cs    ← Modül 3: Student CRUD, ViewHousingHistory
│           ├── RoomService.cs       ← Modül 4: Room allocation, GetAvailableBeds
│           ├── HousingService.cs    ← Modül 5: CheckIn, CheckOut, Transfer
│           ├── PaymentService.cs    ← Modül 6: RecordPayment, CalculateBalance
│           ├── MaintenanceService.cs ← Modül 7: AssignStaff, CloseRequest
│           ├── DashboardService.cs  ← Modül 8: KPI hesaplamaları
│           └── NotificationAuditService.cs ← Modül 9: Audit logging
│
├── Web/                             ← Rapor Bölüm 1: Presentation Layer
│   ├── Program.cs                   ← Rapor Bölüm 7: DI, Auth, MVC yapılandırması
│   ├── appsettings.json             ← Rapor Bölüm 2 - Modül 10: System Settings
│   ├── ViewModels/
│   │   └── ViewModels.cs            ← Dashboard, Login, Student/Payment Report VM'leri
│   ├── Controllers/
│   │   ├── AuthController.cs        ← Rapor Bölüm 4 Use Case: Login
│   │   ├── HomeController.cs        ← Rapor Bölüm 5 Fig 5.1: Dashboard
│   │   ├── StudentController.cs     ← Rapor Bölüm 4: Register & View Students
│   │   ├── RoomController.cs        ← Rapor Bölüm 4: Manage/Assign Rooms
│   │   ├── PaymentController.cs     ← Rapor Bölüm 4: Record Payment
│   │   ├── MaintenanceController.cs ← Rapor Bölüm 4: Record Maintenance
│   │   ├── ReportController.cs      ← Rapor Bölüm 4: View Reports & Dashboard
│   │   ├── UserController.cs        ← Rapor Bölüm 4: Manage Users (Admin)
│   │   └── SettingsController.cs    ← Rapor Bölüm 2 - Modül 10
│   └── Views/
│       ├── Auth/Login.cshtml        ← Rapor Bölüm 5 Fig 5.2: Login Interface
│       ├── Home/Index.cshtml        ← Rapor Bölüm 5 Fig 5.1: Overview Dashboard
│       ├── Student/Index.cshtml     ← Rapor Bölüm 5 Fig 5.2: Student Report
│       ├── Room/Index.cshtml        ← Rapor Bölüm 2 - Modül 4 oda listesi
│       ├── Payment/Index.cshtml     ← Rapor Bölüm 5 Sidebar: Payments
│       ├── Maintenance/Index.cshtml ← Rapor Bölüm 5 Fig 5.2: Open Maintenance
│       ├── Report/PaymentMaintenance.cshtml ← Rapor Fig 5.2: Payment & Maint. Report
│       └── Settings/Index.cshtml    ← Rapor Bölüm 2 - Modül 10
```

---

## Ek Proje Bileşenleri (Rapor Dışı)

| Dosya | Neden Eklendi |
|---|---|
| `IUnitOfWork.cs` / `UnitOfWork.cs` | Raporda "transaction handling" geçiyor ama UoW pattern açıkça belirtilmemiş. Transaction yönetimi için eklendi. |
| `MaintenanceRequest.AssignedStaffId` | Rapor Modül 7'de "assigned staff" geçiyor ama entity'de bu field yok. Staff atama için eklendi. |
| `Document.FilePath` | Raporda Documents tablosunda FileName var ama dosya yolu saklamak için path eklendi. |
| `DormitoryDbContext.SeedData()` | Raporda başlangıç verisi tanımı yok. Test amaçlı roller, admin kullanıcı ve binalar eklendi. |
| `AuthService.HashPassword()` | Raporda şifre hash yöntemi belirtilmemiş. Basit SHA256 kullanıldı (production'da BCrypt gerekir). |
| `StudentService.SearchStudentsAsync()` | Rapor Fig 5.2'deki filtreler (Building, Year, Status) için eklendi. |
| `ViewModels.cs` (tüm VM'ler) | Raporda ViewModel tanımı yok. Controller-View veri aktarımı için eklendi. |
| `appsettings.json > DormitorySettings` | Modül 10 (System Settings) raporda genel tanımlanmış, somut ayarlar elle eklendi. |
| `wwwroot/css/site.css` | Rapor "Bootstrap-based" diyor ama özel CSS tanımı yok. Mockuplara uygun stil eklendi. |
| `Session yapılandırması (Program.cs)` | Rapor Modül 1'de "session control" geçiyor, ASP.NET session middleware eklendi. |
| `Chart.js entegrasyonu` | Rapor Fig 5.1'deki bar/donut chart'lar için Chart.js kütüphanesi eklendi. |
| `Settings/Index.cshtml` | Rapor Modül 10 için ayrıntılı UI mockup yok, appsettings okuma sayfası oluşturuldu. |
| `Report/AuditLog.cshtml` | Rapor Bölüm 7 audit logging gereksinimine karşılık, log görüntüleme sayfası eklendi. |
| `Payment/Overdue.cshtml` | Modül 6'daki "overdue balances" takibi için ayrı sayfa eklendi. |
| `Payment/StudentPayments.cshtml` | Öğrenci bazlı ödeme detay sayfası eklendi. |
| `Auth/AccessDenied.cshtml` | Role-based authorization için erişim engeli sayfası eklendi. |

---

## Rapor ↔ Kod Eşleştirme Özeti

### Rapor Bölüm 1: Architecture
- **Presentation Layer** → `Web/Controllers/`, `Web/Views/`
- **Business Layer** → `Business/Services/`
- **Data Access Layer** → `DataAccess/Repositories/`, `DataAccess/Context/`
- **Domain Layer** → `Domain/Entities/`

### Rapor Bölüm 2: 10 Modül
1. Auth → `AuthService`, `AuthController`
2. User/Role → `UserService`, `UserController`
3. Student → `StudentService`, `StudentController`
4. Room → `RoomService`, `RoomController`
5. Housing → `HousingService`, `RoomController` (CheckIn/CheckOut)
6. Payment → `PaymentService`, `PaymentController`
7. Maintenance → `MaintenanceService`, `MaintenanceController`
8. Dashboard → `DashboardService`, `HomeController`, `ReportController`
9. Notification/Audit → `NotificationAuditService` (tüm controller'larda kullanılır)
10. Settings → `SettingsController`, `appsettings.json`

### Rapor Bölüm 3: Class Structure Methods
- `User.Login()` → `AuthService.LoginAsync()`
- `User.Logout()` → `AuthService.LogoutAsync()`
- `User.ChangePassword()` → `AuthService.ChangePasswordAsync()`
- `Student.UpdateProfile()` → `StudentService.UpdateStudentAsync()`
- `Student.ViewHousingHistory()` → `StudentService.ViewHousingHistoryAsync()`
- `Room.AssignStudent()` → `RoomService.AssignStudentToRoomAsync()`
- `Room.GetAvailableBeds()` → `Room.GetAvailableBeds()` (entity method)
- `Payment.RecordPayment()` → `PaymentService.RecordPaymentAsync()`
- `Payment.CalculateBalance()` → `PaymentService.CalculateBalanceAsync()`
- `MaintenanceRequest.AssignStaff()` → `MaintenanceService.AssignStaffAsync()`
- `MaintenanceRequest.CloseRequest()` → `MaintenanceService.CloseRequestAsync()`

### Rapor Bölüm 4: Use Case Diagram
- **Admin → Login → Manage Users** → `UserController` [Authorize(Roles="SystemAdmin")]
- **Admin → Login → Manage Rooms** → `RoomController.Create()` [Authorize(Roles="SystemAdmin,DormitoryManager")]
- **Admin → Login → View Reports** → `ReportController`, `HomeController`
- **Staff → Register Students** → `StudentController.Create()`
- **Staff → Assign Room** → `RoomController.AssignStudent()`
- **Staff → Record Payment/Maintenance** → `PaymentController`, `MaintenanceController`

### Rapor Bölüm 5: UI Mockups
- **Fig 5.1 Dashboard** → `Views/Home/Index.cshtml` (4 KPI kart + 2 chart)
- **Fig 5.2 Login** → `Views/Auth/Login.cshtml`
- **Fig 5.2 Student Report** → `Views/Student/Index.cshtml`
- **Fig 5.2 Payment & Maintenance** → `Views/Report/PaymentMaintenance.cshtml`

### Rapor Bölüm 6: Database Design (12 tablo)
Tüm tablolar `DormitoryDbContext.OnModelCreating()` içinde FK, PK, index tanımları ile birebir oluşturulmuştur.

### Rapor Bölüm 7: Development Rules
- ✅ SOLID principles → Interface/implementation ayrımı
- ✅ Dependency Injection → `Program.cs` service registrations
- ✅ Layered MVC → Controller – Service – Repository – Entity
- ✅ Validation attributes → `[ValidateAntiForgeryToken]`, `required`
- ✅ Business rules separated from UI → Service layer
- ✅ Audit logging → `NotificationAuditService.LogActionAsync()` her controller'da
- ✅ Role-based authorization → `[Authorize(Roles="...")]`

---

## Çalıştırma

```bash
# 1. Veritabanı bağlantısını ayarlayın (appsettings.json)
# 2. Migration oluşturun
dotnet ef migrations add InitialCreate --project DataAccess --startup-project Web
# 3. Veritabanını güncelleyin
dotnet ef database update --project DataAccess --startup-project Web
# 4. Projeyi çalıştırın
cd Web
dotnet run
```

Varsayılan giriş: `admin` / `Admin123!`
