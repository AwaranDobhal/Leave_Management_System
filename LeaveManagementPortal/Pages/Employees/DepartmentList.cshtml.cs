using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NLog;
using Service_Layer;
using System.Collections.Generic;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class DepartmentListModel : PageModel
    {
        public static Logger log = LogManager.GetLogger("LeaveManagementPortal");

        private readonly IDepartmentService departmentService;

        public DepartmentListModel(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        public List<Department> DepartmentList { get; set; } = new List<Department>();

        public void OnGet()
        {
            log.Debug("Calling department list on get method");

            DepartmentList = departmentService.GetAllDepartments();

            log.Debug("Department list page On Get method executed");
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage();
            }

            OperationResult result = departmentService.DeleteDepartment(id);

            if (result.Status == (int)OperationStatus.Success)
            {
                TempData["success"] = result.Message;
            }
            else
            {
                TempData["error"] = result.Message;
            }

            return RedirectToPage();
        }
    }
}