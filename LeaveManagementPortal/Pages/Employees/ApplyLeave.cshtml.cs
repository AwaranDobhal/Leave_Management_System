using LeaveManagementPortal.CommonFunctionality;
using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Service_Layer;
namespace LeaveManagementPortal.Pages.Leaves
{
    [Authorize]
    public class ApplyLeaveModel : PageModel
    {
        private readonly ApplyLeaveDB leaveDb;
        private readonly ILeaveService leaveService;

        public ApplyLeaveModel(ApplyLeaveDB leaveDb, ILeaveService leaveService)
        {
            this.leaveDb = leaveDb;
            this.leaveService = leaveService;
        }

        [BindProperty]
        public ApplyLeave LeaveApplication { get; set; }

        [BindProperty]
        public IFormFile ? SupportingDocument { get; set; }

        public SelectList LeaveTypes { get; set; }

        public void OnGet()
        {
            var leaveTypeList = leaveService.GetAllCategories();
            LeaveTypes = new SelectList(leaveTypeList, "Title", "Title");

            LeaveApplication = new ApplyLeave { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1) };
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("LeaveApplication.Status");
            ModelState.Remove("LeaveApplication.DocumentPath");
            ModelState.Remove("LeaveApplication.EmployeeName");
            ModelState.Remove("SupportingDocument");
            ModelState.Remove("LeaveApplication.CreatedBy");
            ModelState.Remove("LeaveApplication.UpdatedBy");
            ModelState.Remove("LeaveApplication.CreatedOnUTC");
            ModelState.Remove("LeaveApplication.UpdatedOnUTC");
            ModelState.Remove("LeaveApplication.IPAddress");
            ModelState.Remove("LeaveApplication.Id");

            if (!ModelState.IsValid)
            {
                var leaveTypeList = leaveService.GetAllCategories();
                LeaveTypes = new SelectList(leaveTypeList, "Id", "Title");

                return Page();
            }

            if (LeaveApplication.EndDate < LeaveApplication.StartDate)
            {
                ModelState.AddModelError("LeaveApplication.EndDate", "End date cannot be earlier than start date.");

                var leaveTypeList = leaveService.GetAllCategories();
                LeaveTypes = new SelectList(leaveTypeList, "Id", "Title");

                return Page();
            }

            LeaveApplication.EmployeeName = HttpContext.Session.GetString("Current Employee") ?? "Unknown User";

            bool isDuplicate = leaveDb.CheckIfLeaveExists(LeaveApplication.EmployeeName, LeaveApplication.LeaveType, LeaveApplication.StartDate, LeaveApplication.EndDate);

            if (isDuplicate)
            {
                // Add an error that will display in the asp-validation-summary at the top of the form
                ModelState.AddModelError(string.Empty, $"You have already applied for a {LeaveApplication.LeaveType} on this period.");

                var leaveTypeList = leaveService.GetAllCategories();
                LeaveTypes = new SelectList(leaveTypeList, "Id", "Title");

                return Page();
            }

            if (SupportingDocument != null && SupportingDocument.Length > 0)
            {
                string uniqueFileName = $"{Guid.NewGuid()}_{SupportingDocument.FileName}";

                string FilePath = $"E:\\Microsoft Visual Studio\\Leave Management System\\LeaveManagementPortal\\LeaveDocuments\\{uniqueFileName}";

                using (Stream filestream = new FileStream(FilePath, FileMode.Create, FileAccess.Write))
                {
                    SupportingDocument.CopyTo(filestream);
                }
                LeaveApplication.DocumentPath = uniqueFileName;
            }

            try
            {
                leaveDb.SubmitApplyLeave(LeaveApplication);
                TempData["success"] = "Your leave application has been submitted successfully!";
                return RedirectToPage("/Employees/AppliedLeaveList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"CRITICAL DATABASE ERROR: {ex.Message}");

                var leaveTypeList = leaveService.GetAllCategories();
                LeaveTypes = new SelectList(leaveTypeList, "Title", "Title");

                return Page();
            }
        }
    }
}