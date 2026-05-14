using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using Service_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class AppliedWfhListModel : PageModel
    {
        private readonly IApplyWfhService wfhService;
        public AppliedWfhListModel(IApplyWfhService wfhService)
        {
            this.wfhService = wfhService;
        }

        public List<ApplyWfh> WfhList { get; set; } = new List<ApplyWfh>();

        public void OnGet()
        {
            string employeeName = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";
            WfhList = wfhService.GetWfhByEmployeeName(employeeName);
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0) return RedirectToPage();

            OperationResult result = wfhService.DeleteWfhApplication(id);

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