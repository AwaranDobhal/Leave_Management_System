using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NLog;
using Service_Layer;
using System.Collections.Generic;

namespace LeaveManagementPortal.Pages.Admin
{
    [Authorize]
    public class LeaveCategoryListModel : PageModel
    {
        public static Logger log = LogManager.GetLogger("LeaveManagementPortal");

        private readonly ILeaveService leaveService;

        public LeaveCategoryListModel(ILeaveService leaveService)
        {
            this.leaveService = leaveService;
        }

        public List<LeaveCategory> LeaveCategoryList { get; set; } = new List<LeaveCategory>();

        public void OnGet()
        {
            log.Debug("Calling leave category list on get method");

            LeaveCategoryList = leaveService.GetAllCategories();

            log.Debug("Leave category list page On Get method executed");
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage();
            }

            OperationResult result = leaveService.DeleteLeaveCategory(id);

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