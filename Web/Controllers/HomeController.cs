using DormitoryManagementSystem.Business.Services.Interfaces;
using DormitoryManagementSystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DormitoryManagementSystem.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IStudentService _studentService;
        private readonly IHousingService _housingService;
        private readonly IMaintenanceService _maintenanceService;

        public HomeController(
            IDashboardService dashboardService,
            IStudentService studentService,
            IHousingService housingService,
            IMaintenanceService maintenanceService)
        {
            _dashboardService = dashboardService;
            _studentService = studentService;
            _housingService = housingService;
            _maintenanceService = maintenanceService;
        }

        public async Task<IActionResult> Index()
        {
            // Student role: personalised welcome panel, no admin data
            if (User.IsInRole("Student"))
            {
                var model = await BuildStudentDashboardAsync();
                return View("StudentHome", model);
            }

            // Staff / Admin: Overview Dashboard (Fig 5.1)
            var adminModel = new DashboardViewModel
            {
                ActiveStudents = await _dashboardService.GetActiveStudentCountAsync(),
                OccupancyRate = await _dashboardService.GetOccupancyRateAsync(),
                CollectedFees = await _dashboardService.GetCollectedFeesAsync(),
                OpenRequests = await _dashboardService.GetOpenRequestCountAsync(),
                OccupancyByBuilding = await _dashboardService.GetOccupancyByBuildingAsync(),
                PaymentStatusDistribution = await _dashboardService.GetPaymentStatusDistributionAsync()
            };

            return View(adminModel);
        }

        public IActionResult Error()
        {
            return View();
        }

        /// <summary>
        /// Build the Student Home view model: profile + active housing +
        /// maintenance requests that are either raised by this student
        /// or filed against this student's current room.
        /// </summary>
        private async Task<StudentDashboardViewModel> BuildStudentDashboardAsync()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var student = await _studentService.GetStudentByUserIdAsync(userId);

            var model = new StudentDashboardViewModel { Student = student };
            if (student == null) return model;

            var activeHousing = await _housingService.GetActiveRecordByStudentAsync(student.StudentId);
            model.ActiveHousing = activeHousing;

            // All maintenance requests relevant to this student:
            // either reported by them, or filed against their current room.
            var allRequests = await _maintenanceService.GetAllRequestsAsync();
            var visible = allRequests.Where(r =>
                r.ReportedByStudentId == student.StudentId ||
                (activeHousing != null && r.RoomId == activeHousing.RoomId)
            ).ToList();

            model.TotalRequestCount = visible.Count;
            model.OpenRequestCount = visible.Count(r => r.Status != "Closed");
            model.RecentRequests = visible
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .ToList();

            return model;
        }
    }
}
