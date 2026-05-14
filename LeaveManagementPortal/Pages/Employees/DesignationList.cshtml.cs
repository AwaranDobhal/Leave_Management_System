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
    public class DesignationListModel : PageModel
    {
        public static Logger log = LogManager.GetLogger("LeaveManagementPortal");

        private readonly IDesignationService designationService;

        public DesignationListModel(IDesignationService designationService)
        {
            this.designationService = designationService;
        }

        public List<Designation> DesignationList { get; set; } = new List<Designation>();

        public void OnGet()
        {
            log.Debug("Calling designation list on get method");

            DesignationList = designationService.GetAllDesignations();

            log.Debug("Designation list page On Get method executed");
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage();
            }

            OperationResult result = designationService.DeleteDesignation(id);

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