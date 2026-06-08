using Core_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;

namespace LeaveManagementPortal.Pages.Employees
{
    public class AddDesignationModel : PageModel
    {
        private readonly IDesignationService designationService;

        public AddDesignationModel(IDesignationService designationService)
        {
            this.designationService = designationService;
        }

        [BindProperty]
        public Designation Designation { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("Designation.CreatedBy");
            ModelState.Remove("Designation.UpdatedBy");
            ModelState.Remove("Designation.CreatedOnUTC");
            ModelState.Remove("Designation.UpdatedOnUTC");
            ModelState.Remove("Designation.IPAddress");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool isDuplicate = designationService.IsDesignationExists(Designation.Name);
            if (isDuplicate)
            {
                ModelState.AddModelError(string.Empty, "Designation already exists.");
                return Page();
            }

            string userIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            Designation.IPAddress = string.IsNullOrWhiteSpace(userIp) ? "127.0.0.1" : userIp;

            OperationResult result = designationService.AddDesignation(Designation);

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