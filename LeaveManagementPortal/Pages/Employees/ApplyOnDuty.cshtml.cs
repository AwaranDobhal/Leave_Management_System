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
    public class ApplyOnDutyModel : PageModel
    {
        private readonly ApplyOnDutyDB onDutyDb;

        public ApplyOnDutyModel(ApplyOnDutyDB onDutyDb)
        {
            this.onDutyDb = onDutyDb;
        }

        [BindProperty]
        public ApplyOnDuty OnDutyApplication { get; set; }

        [BindProperty]
        public IFormFile? SupportingDocument { get; set; }

        public void OnGet()
        {
            OnDutyApplication = new ApplyOnDuty { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1) };
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("OnDutyApplication.Status");
            ModelState.Remove("OnDutyApplication.DocumentPath");
            ModelState.Remove("OnDutyApplication.EmployeeName");
            ModelState.Remove("SupportingDocument");
            ModelState.Remove("OnDutyApplication.Id");
            ModelState.Remove("OnDutyApplication.CreatedBy");
            ModelState.Remove("OnDutyApplication.UpdatedBy");
            ModelState.Remove("OnDutyApplication.CreatedOnUTC");
            ModelState.Remove("OnDutyApplication.UpdatedOnUTC");
            ModelState.Remove("OnDutyApplication.IPAddress");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (OnDutyApplication.EndDate < OnDutyApplication.StartDate)
            {
                ModelState.AddModelError("OnDutyApplication.EndDate", "End date cannot be earlier than start date.");
                return Page();
            }

            string currentUser = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";
            OnDutyApplication.EmployeeName = currentUser;


            bool isDuplicate = onDutyDb.CheckIfOnDutyExists(currentUser, OnDutyApplication.StartDate, OnDutyApplication.EndDate);

            if (isDuplicate)
            {
                ModelState.AddModelError(string.Empty, "You have already applied for On Duty during this period.");
                return Page();
            }

            if (SupportingDocument != null && SupportingDocument.Length > 0)
            {
                string uniqueFileName = $"{Guid.NewGuid()}_{SupportingDocument.FileName}";
                string FilePath = $"E:\\Microsoft Visual Studio\\Leave Management System\\LeaveManagementPortal\\OnDutyDocuments\\{uniqueFileName}";

                using (Stream filestream = new FileStream(FilePath, FileMode.Create, FileAccess.Write))
                {
                    SupportingDocument.CopyTo(filestream);
                }
                OnDutyApplication.DocumentPath = uniqueFileName;
            }

            try
            {
                onDutyDb.SubmitApplyOnDuty(OnDutyApplication);
                TempData["success"] = "Your On Duty application has been submitted successfully!";
                return RedirectToPage("/Employees/AppliedOnDutyList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"CRITICAL DATABASE ERROR: {ex.Message}");
                return Page();
            }
        }
    }
}