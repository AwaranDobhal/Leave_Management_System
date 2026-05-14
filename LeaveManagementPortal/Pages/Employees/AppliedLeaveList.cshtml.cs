using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NLog;
using Service_Layer;
using System.Collections.Generic;

namespace LeaveManagementPortal.Pages.Leaves
{
    [Authorize]
    public class AppliedLeaveListModel : PageModel
    {
        public static Logger log = LogManager.GetLogger("Data Layer");

        private readonly IApplyLeaveService leaveService;
        public AppliedLeaveListModel(IApplyLeaveService leaveService)
        {
            this.leaveService = leaveService;
        }
        public List<ApplyLeave> LeaveList { get; set; } = new List<ApplyLeave>();

        public void OnGet()
        {
            log.Debug("Calling Applied Leave List OnGet method");

            string employeeName = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";

            LeaveList = leaveService.GetLeavesByEmployeeName(employeeName);

            log.Debug("Applied Leave List page OnGet method executed");
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0) return RedirectToPage();

            OperationResult result = leaveService.DeleteLeaveApplication(id);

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