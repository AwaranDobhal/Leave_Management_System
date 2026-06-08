using Core_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;

namespace LeaveManagementPortal.Pages.Employees
{
    public class AddLeaveCategoryModel : PageModel
    {
        private readonly ILeaveService leaveService;

        public AddLeaveCategoryModel(ILeaveService leaveService)
        {
            this.leaveService = leaveService;
        }

        [BindProperty]
        public LeaveCategory LeaveCategory { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("LeaveCategory.CreatedBy");
            ModelState.Remove("LeaveCategory.UpdatedBy");
            ModelState.Remove("LeaveCategory.CreatedOnUTC");
            ModelState.Remove("LeaveCategory.UpdatedOnUTC");
            ModelState.Remove("LeaveCategory.IPAddress");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool isDuplicate = leaveService.IsLeaveCategoryExists(LeaveCategory.Title);

            if(isDuplicate)
            {
                ModelState.AddModelError(string.Empty, "Leave category already exists.");
                return Page();
            }

            string userIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            LeaveCategory.IPAddress = string.IsNullOrWhiteSpace(userIp) ? "127.0.0.1" : userIp;

            OperationResult result = leaveService.AddLeaveCategory(LeaveCategory);

            if (result.Status == (int)OperationStatus.Success)
            {
                TempData["success"] = result.Message;
                return RedirectToPage("/Employees/LeaveCategoryList");
            }
            ModelState.AddModelError(string.Empty, result.Message);
            return Page();
        }
    }
}