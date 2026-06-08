using LeaveManagementPortal.ApplicationCodes;
using LeaveManagementPortal.CommonFunctionality;
using LeaveManagementPortal.Services;
using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Service_Layer;
using System;
using System.IO;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class EditEmployeeModel : BaseModel
    {
        private readonly IEmployeeService employeeService;
        private readonly IDepartmentService departmentService; 

        public EditEmployeeModel(IEmployeeService employeeService, IDepartmentService departmentService)             
        {
            this.employeeService = employeeService;
            this.departmentService = departmentService;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty]
        public Employee EmployeeData { get; set; }

        public SelectList Department { get; set; }
        public SelectList Status { get; set; }

        [BindProperty]
        public IFormFile ProfilePicture { get; set; }

        public IActionResult OnGet(int id)
        {
            EmployeeData = employeeService.GetEmployeeById(id);

            if (EmployeeData == null)
            {
                return RedirectToPage("/Employees/EmployeeList");
            }
            var departmentList = departmentService.GetAllDepartments();
            Department = new SelectList(departmentList, "Id", "Name");

            var statusList = CommonFunction.GetStatuses();
            Status = new SelectList(statusList);

            ViewData["currentEmployee"] = HttpContext.Session.GetString("Current Employee");

            return Page();
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("ProfilePicture");
            ModelState.Remove("EmployeeData.ProfilePicture");
            ModelState.Remove("EmployeeData.Password");
            if (EmployeeData == null)
            {
                Error("Invalid employee data submitted.");
                var departmentList = departmentService.GetAllDepartments();
                Department = new SelectList(departmentList, "Id", "Name");

                var statusList = CommonFunction.GetStatuses();
                Status = new SelectList(statusList);
                return Page();
            }

            var existingEmployee = employeeService.GetEmployeeById(Id);
            if (existingEmployee == null) return NotFound();

            EmployeeData.Id = Id;
            EmployeeData.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            if (string.IsNullOrEmpty(EmployeeData.Password))
                EmployeeData.Password = existingEmployee.Password;


            if (ProfilePicture != null && ProfilePicture.Length > 0)
            {
                string fileName = $"{Guid.NewGuid()}_{ProfilePicture.FileName}";
                string FilePath = $"E:\\Microsoft Visual Studio\\Leave Management System\\LeaveManagementPortal\\ProfilePicture\\{fileName}";

                using (Stream filestream = new FileStream(FilePath, FileMode.Create, FileAccess.Write))
                {
                    ProfilePicture.CopyTo(filestream);
                }
                EmployeeData.ProfilePicture = fileName;
            }
            else
            {
                EmployeeData.ProfilePicture = existingEmployee.ProfilePicture;
            }

            OperationResult operationResult = employeeService.UpdateEmployee(EmployeeData);

            // Add this
            Console.WriteLine("Status: " + operationResult.Status);
            Console.WriteLine("Message: " + operationResult.Message);
            if (operationResult.Status == (int)OperationStatus.Success)
            {
                Success(operationResult.Message);
                return RedirectToPage("/Employees/EmployeeList");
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
        }
    }
}