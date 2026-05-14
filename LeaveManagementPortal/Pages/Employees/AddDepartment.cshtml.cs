using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class AddDepartmentModel : PageModel
    {
        private readonly IDepartmentService departmentService;

        public AddDepartmentModel(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        [BindProperty]
        public Department Department { get; set; } = new Department();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("Department.CreatedBy");
            ModelState.Remove("Department.UpdatedBy");
            ModelState.Remove("Department.IPAddress");
            ModelState.Remove("Department.CreatedOnUTC");
            ModelState.Remove("Department.UpdatedOnUTC");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string userIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            Department.IPAddress = string.IsNullOrWhiteSpace(userIp) ? "127.0.0.1" : userIp;

            OperationResult result = departmentService.AddDepartment(Department);

            if (result.Status == (int)OperationStatus.Success)
            {
                TempData["success"] = result.Message;
                return RedirectToPage("/Employees/DepartmentList");
            }

            TempData["error"] = result.Message;
            return Page();
        }
    }
}