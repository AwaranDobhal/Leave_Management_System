using Core_Layer.Business_Object;
using Data_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class ApplyWfhModel : PageModel
    {
        private readonly ApplyWfhDB wfhDb;

        public ApplyWfhModel(ApplyWfhDB wfhDb)
        {
            this.wfhDb = wfhDb;
        }

        [BindProperty]
        public ApplyWfh WfhApplication { get; set; }

        [BindProperty]
        public IFormFile? SupportingDocument { get; set; }

        public void OnGet()
        {
            WfhApplication = new ApplyWfh { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1) };
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("WfhApplication.Status");
            ModelState.Remove("WfhApplication.DocumentPath");
            ModelState.Remove("WfhApplication.EmployeeName");
            ModelState.Remove("SupportingDocument");
            ModelState.Remove("WfhApplication.CreatedBy");
            ModelState.Remove("WfhApplication.UpdatedBy");
            ModelState.Remove("WfhApplication.CreatedOnUTC");
            ModelState.Remove("WfhApplication.UpdatedOnUTC");
            ModelState.Remove("WfhApplication.IPAddress");
            ModelState.Remove("WfhApplication.Id");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (WfhApplication.EndDate < WfhApplication.StartDate)
            {
                ModelState.AddModelError("WfhApplication.EndDate", "End date cannot be earlier than start date.");
                return Page();
            }

            string currentUser = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";
            WfhApplication.EmployeeName = currentUser;
            WfhApplication.CreatedBy = currentUser;
            WfhApplication.UpdatedBy = currentUser;
            WfhApplication.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            WfhApplication.CreatedOnUTC = DateTime.UtcNow;
            WfhApplication.UpdatedOnUTC = DateTime.UtcNow;

            bool isDuplicate = wfhDb.CheckIfWFHExists(currentUser, WfhApplication.StartDate, WfhApplication.EndDate);

            if (isDuplicate)
            {
                ModelState.AddModelError(string.Empty, "You have already applied for WFH on this period.");
                return Page();
            }

            if (SupportingDocument != null && SupportingDocument.Length > 0)
            {
                string uniqueFileName = $"{Guid.NewGuid()}_{SupportingDocument.FileName}";
                string FilePath = $"E:\\Microsoft Visual Studio\\Leave Management System\\LeaveManagementPortal\\WFHDocuments\\{uniqueFileName}";

                using (Stream filestream = new FileStream(FilePath, FileMode.Create, FileAccess.Write))
                {
                    SupportingDocument.CopyTo(filestream);
                }
                WfhApplication.DocumentPath = uniqueFileName;
            }

            try
            {
                wfhDb.SubmitApplyWfh(WfhApplication);
                TempData["success"] = "Your WFH application has been submitted successfully!";
                return RedirectToPage("/Employees/AppliedWfhList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"CRITICAL DATABASE ERROR: {ex.Message}");
                return Page();
            }
        }
    }
}