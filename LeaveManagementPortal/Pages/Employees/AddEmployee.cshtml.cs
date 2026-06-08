using Core_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using LeaveManagementPortal.CommonFunctionality;
using LeaveManagementPortal.ApplicationCodes;
using Microsoft.AspNetCore.Authorization;
using Service_Layer;

namespace LeaveManagementPortal.Pages.Employees
{
    //[Authorize]
    public class AddEmployeeModel : BaseModel
    {
        private readonly IEmployeeService employeeService;
        private readonly IDepartmentService departmentService;

        public AddEmployeeModel(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            this.employeeService = employeeService;
            this.departmentService = departmentService;
        }

        [BindProperty]
        public Employee NewEmployee { get; set; } = new Employee();
        public SelectList Department { get; set; }
        public SelectList Status { get; set; }
        public IFormFile ProfilePicture { get; set; }

        public void OnGet()
        {
            NewEmployee = new Employee
            {
                DateOfBirth = DateTime.Today
            };

            var departmentList = departmentService.GetAllDepartments();
            Department = new SelectList(departmentList, "Id", "Name");

            var statusList = CommonFunction.GetStatuses();
            Status = new SelectList(statusList);

            ViewData["currentEmployee"] = HttpContext.Session.GetString("Current Employee");
        }

        public IActionResult OnPost()
        {
            Employee employee = new Employee();
            employee.Id = (int)(NewEmployee?.Id);
            employee.Name = NewEmployee?.Name;
            employee.Email = NewEmployee.Email;
            employee.DateOfBirth = NewEmployee.DateOfBirth;
            employee.Phone = NewEmployee.Phone;
            employee.DepartmentId = NewEmployee.DepartmentId;
            employee.Status = NewEmployee.Status;
            employee.CreatedBy = NewEmployee?.CreatedBy ?? "System";
            employee.UpdatedBy = NewEmployee?.UpdatedBy ?? "System";
            employee.CreatedOnUTC = NewEmployee?.CreatedOnUTC ?? DateTime.UtcNow;
            employee.UpdatedOnUTC = NewEmployee?.UpdatedOnUTC ?? DateTime.UtcNow;
            employee.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            employee.ProfilePicture = NewEmployee.ProfilePicture;
            employee.Password = NewEmployee.Password;

            if (ProfilePicture != null && ProfilePicture.Length > 0)
            {
                string folderPath = @"E:\Microsoft Visual Studio\Leave Management System\LeaveManagementPortal\ProfilePicture";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(ProfilePicture.FileName)}";
                string filePath = Path.Combine(folderPath, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    ProfilePicture.CopyTo(fileStream);
                }

                employee.ProfilePicture = uniqueFileName;
            }

            OperationResult operationResult = employeeService.AddEmployee(employee);

            if (operationResult.Status == (int)OperationStatus.Success)
            {
                Success(operationResult.Message);
            }
            else
            {
                Error(operationResult.Message);
                var departmentList = departmentService.GetAllDepartments();
                Department = new SelectList(departmentList, "Id", "Name");

                var statusList = CommonFunction.GetStatuses();
                Status = new SelectList(statusList);

                return Page();
            }

            return RedirectToPage("/Employees/EmployeeList");
        }
    }
}