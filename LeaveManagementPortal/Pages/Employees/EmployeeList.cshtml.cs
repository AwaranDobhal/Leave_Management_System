using LeaveManagementPortal.Services;
using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NLog;
using Service_Layer;
using System.Collections.Generic;
using static Service_Layer.ServiceConstant;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class EmployeeListModel : BaseModel
    {
        public static Logger log = LogManager.GetLogger("LeaveManagementPortal");

        private readonly IEmployeeService employeeService;

        public EmployeeListModel(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }

        public List<Employee> EmployeeList { get; set; } = new List<Employee>();
        public void OnGet()
        {
            log.Debug("Calling list on get method");

            EmployeeList = employeeService.GetAllEmployees();

            ViewData["currentEmployee"] = HttpContext.Session.GetString("Current Employee");

            log.Debug("List page On Get method executed");
        }
        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage();
            }
            employeeService.DeleteEmployee(id);
            Success(Messages.EmployeeDeletedSuccessMessage);
            return RedirectToPage(); 
        }
    }
}