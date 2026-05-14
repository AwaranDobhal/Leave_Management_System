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
    public class AppliedOnDutyListModel : PageModel
    {
        private readonly IApplyOnDutyService onDutyService;
        public AppliedOnDutyListModel(IApplyOnDutyService onDutyService)
        {
            this.onDutyService = onDutyService;
        }

        public List<ApplyOnDuty> OnDutyList { get; set; } = new List<ApplyOnDuty>();

        public void OnGet()
        {
            string employeeName = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";
            OnDutyList = onDutyService.GetOnDutyByEmployeeName(employeeName);
        }

        public IActionResult OnGetDelete(int id)
        {
            if (id <= 0) return RedirectToPage();

            OperationResult result = onDutyService.DeleteOnDutyApplication(id);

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