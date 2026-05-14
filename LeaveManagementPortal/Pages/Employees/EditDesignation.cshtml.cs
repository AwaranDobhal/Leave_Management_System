using Core_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;
using System;

namespace LeaveManagementPortal.Pages.Employees
{
    [Authorize]
    public class EditDesignationModel : PageModel
    {
        private readonly IDesignationService designationService;

        public EditDesignationModel(IDesignationService designationService)
        {
            this.designationService = designationService;
        }

        [BindProperty]
        public Designation Designation { get; set; }

        // This method triggers when the user clicks the Edit button
        public IActionResult OnGet(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage("/Employees/DesignationList");
            }

            // Fetch the existing record
            Designation = designationService.GetDesignationById(id);

            if (Designation == null)
            {
                TempData["error"] = "Designation not found.";
                return RedirectToPage("/Employees/DesignationList");
            }

            return Page();
        }

        // This method triggers when the user clicks "Update Designation"
        public IActionResult OnPost()
        {
            // Ignore system/audit fields during validation
            ModelState.Remove("Designation.CreatedBy");
            ModelState.Remove("Designation.UpdatedBy");
            ModelState.Remove("Designation.CreatedOnUTC");
            ModelState.Remove("Designation.UpdatedOnUTC");
            ModelState.Remove("Designation.IPAddress");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Set system fields automatically
            string userIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            Designation.IPAddress = string.IsNullOrWhiteSpace(userIp) ? "127.0.0.1" : userIp;

            Designation.UpdatedBy = User.Identity?.Name ?? "System";
            Designation.UpdatedOnUTC = DateTime.UtcNow;

            // Call the service to update
            OperationResult result = designationService.UpdateDesignation(Designation);

            if (result.Status == (int)OperationStatus.Success)
            {
                TempData["success"] = result.Message;
                return RedirectToPage("/Employees/DesignationList");
            }

            ModelState.AddModelError(string.Empty, result.Message);
            return Page();
        }
    }
}