using DormitoryManagementSystem.Business.Services.Interfaces;
using DormitoryManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DormitoryManagementSystem.Web.Controllers
{
    [Authorize]
    public class MaintenanceController : Controller
    {
        private readonly IMaintenanceService _maintenanceService;
        private readonly IRoomService _roomService;
        private readonly IStudentService _studentService;
        private readonly IHousingService _housingService;
        private readonly INotificationAuditService _auditService;

        public MaintenanceController(
            IMaintenanceService maintenanceService,
            IRoomService roomService,
            IStudentService studentService,
            IHousingService housingService,
            INotificationAuditService auditService)
        {
            _maintenanceService = maintenanceService;
            _roomService = roomService;
            _studentService = studentService;
            _housingService = housingService;
            _auditService = auditService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _maintenanceService.GetAllRequestsAsync();

            // Students may only see requests for their own room or reports they filed.
            if (User.IsInRole("Student"))
            {
                var scoped = await ScopeRequestsToStudentAsync(requests);
                ViewBag.IsStudent = true;
                return View(scoped);
            }

            ViewBag.IsStudent = false;
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (User.IsInRole("Student"))
            {
                // Students file requests only against their current room as themselves.
                var (student, housing) = await GetCurrentStudentAndHousingAsync();
                if (student == null || housing == null)
                {
                    TempData["Error"] = "You do not have an active room; maintenance requests are disabled.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.IsStudent = true;
                ViewBag.StudentName = student.FullName;
                ViewBag.StudentId = student.StudentId;
                ViewBag.RoomNumber = housing.Room?.RoomNumber;
                ViewBag.RoomId = housing.RoomId;
                ViewBag.BuildingName = housing.Room?.Building?.BuildingName;
                return View(new MaintenanceRequest
                {
                    RoomId = housing.RoomId,
                    ReportedByStudentId = student.StudentId
                });
            }

            ViewBag.IsStudent = false;
            ViewBag.Rooms = await _roomService.GetAllRoomsAsync();
            ViewBag.Students = await _studentService.GetAllStudentsAsync();
            return View(new MaintenanceRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceRequest request)
        {
            // Students cannot impersonate another room/student — always overwrite from session
            if (User.IsInRole("Student"))
            {
                var (student, housing) = await GetCurrentStudentAndHousingAsync();
                if (student == null || housing == null)
                {
                    TempData["Error"] = "You do not have an active room; maintenance requests are disabled.";
                    return RedirectToAction(nameof(Index));
                }
                request.ReportedByStudentId = student.StudentId;
                request.RoomId = housing.RoomId;
                ModelState.Remove(nameof(MaintenanceRequest.ReportedByStudentId));
                ModelState.Remove(nameof(MaintenanceRequest.RoomId));
            }

            if (!ModelState.IsValid)
            {
                if (User.IsInRole("Student"))
                {
                    var (s, h) = await GetCurrentStudentAndHousingAsync();
                    ViewBag.IsStudent = true;
                    ViewBag.StudentName = s?.FullName;
                    ViewBag.StudentId = s?.StudentId;
                    ViewBag.RoomNumber = h?.Room?.RoomNumber;
                    ViewBag.RoomId = h?.RoomId;
                    ViewBag.BuildingName = h?.Room?.Building?.BuildingName;
                }
                else
                {
                    ViewBag.IsStudent = false;
                    ViewBag.Rooms = await _roomService.GetAllRoomsAsync();
                    ViewBag.Students = await _studentService.GetAllStudentsAsync();
                }
                return View(request);
            }

            await _maintenanceService.CreateRequestAsync(request);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            await _auditService.LogActionAsync(userId, "Create", "Maintenance",
                $"Maintenance request created: {request.IssueTitle}");

            TempData["Success"] = "Maintenance request submitted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SystemAdmin,DormitoryManager,DormitoryStaff")]
        public async Task<IActionResult> AssignStaff(int requestId, int staffId)
        {
            await _maintenanceService.AssignStaffAsync(requestId, staffId);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            await _auditService.LogActionAsync(userId, "Update", "Maintenance",
                $"Staff assigned: RequestId={requestId}, StaffId={staffId}");

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SystemAdmin,DormitoryManager,DormitoryStaff")]
        public async Task<IActionResult> Close(int requestId)
        {
            await _maintenanceService.CloseRequestAsync(requestId);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            await _auditService.LogActionAsync(userId, "Update", "Maintenance",
                $"Maintenance request closed: RequestId={requestId}");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Filter maintenance requests so the current student only sees:
        ///   (a) requests they personally filed, or
        ///   (b) requests filed against the room they currently live in.
        /// </summary>
        private async Task<IEnumerable<MaintenanceRequest>> ScopeRequestsToStudentAsync(
            IEnumerable<MaintenanceRequest> all)
        {
            var (student, housing) = await GetCurrentStudentAndHousingAsync();
            if (student == null) return Enumerable.Empty<MaintenanceRequest>();

            var myRoomId = housing?.RoomId;
            return all.Where(r =>
                r.ReportedByStudentId == student.StudentId ||
                (myRoomId.HasValue && r.RoomId == myRoomId.Value));
        }

        /// <summary>
        /// Resolve the logged-in user's Student profile and active housing record.
        /// </summary>
        private async Task<(Student? student, HousingRecord? housing)> GetCurrentStudentAndHousingAsync()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var student = await _studentService.GetStudentByUserIdAsync(userId);
            if (student == null) return (null, null);
            var housing = await _housingService.GetActiveRecordByStudentAsync(student.StudentId);
            return (student, housing);
        }
    }
}
