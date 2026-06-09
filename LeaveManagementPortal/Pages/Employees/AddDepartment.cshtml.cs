using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;
using LeaveManagementPortal.CommonFunctionality;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class AddDepartmentModel : BaseModel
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

            OperationResult operationResult = departmentService.AddDepartment(Department);

            if (operationResult.Status == (int)OperationStatus.Success)
            {
                Success(operationResult.Message);
                return RedirectToPage("/Employees/DepartmentList");
            }

            Error(operationResult.Message);
            return Page();
        }
    }
}