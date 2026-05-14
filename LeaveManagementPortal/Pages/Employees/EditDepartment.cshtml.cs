using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;
using System;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class EditDepartmentModel : PageModel
    {
        private readonly IDepartmentService departmentService;

        public EditDepartmentModel(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        [BindProperty]
        public Department Department { get; set; }

        public IActionResult OnGet(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage("/Employees/DepartmentList");
            }

            Department = departmentService.GetDepartmentById(id);

            if (Department == null)
            {
                TempData["error"] = "Department not found.";
                return RedirectToPage("/Employees/DepartmentList");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("Department.CreatedBy");
            ModelState.Remove("Department.UpdatedBy");
            ModelState.Remove("Department.CreatedOnUTC");
            ModelState.Remove("Department.UpdatedOnUTC");
            ModelState.Remove("Department.IPAddress");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string userIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            Department.IPAddress = string.IsNullOrWhiteSpace(userIp) ? "127.0.0.1" : userIp;

            Department.UpdatedBy = User.Identity?.Name ?? "System";
            Department.UpdatedOnUTC = DateTime.UtcNow;

            OperationResult result = departmentService.UpdateDepartment(Department);

            if (result.Status == (int)OperationStatus.Success)
            {
                TempData["success"] = result.Message;
                return RedirectToPage("/Employees/DepartmentList");
            }
            ModelState.AddModelError(string.Empty, result.Message);
            return Page();
        }
    }
}