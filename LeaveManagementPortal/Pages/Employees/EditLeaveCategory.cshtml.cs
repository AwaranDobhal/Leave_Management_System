using Core_Layer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Layer;

namespace LeaveManagementPortal.Pages.Admin
{
    public class EditLeaveCategoryModel : PageModel
    {
        private readonly ILeaveService leaveService;

        public EditLeaveCategoryModel(ILeaveService leaveService)
        {
            this.leaveService = leaveService;
        }

        [BindProperty]
        public LeaveCategory LeaveCategory { get; set; }

        public IActionResult OnGet(int id)
        { 
            LeaveCategory = leaveService.GetCategoryById(id);

            if (LeaveCategory == null)
            {
                return RedirectToPage("/Employees/LeaveCategoryList");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            ModelState.Remove("LeaveCategory.CreatedBy");
            ModelState.Remove("LeaveCategory.UpdatedBy");
            ModelState.Remove("LeaveCategory.CreatedOnUTC");
            ModelState.Remove("LeaveCategory.UpdatedOnUTC");
            ModelState.Remove("LeaveCategory.IPAddress");

            if (string.IsNullOrEmpty(LeaveCategory.IPAddress))
            {
                LeaveCategory.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string userIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            LeaveCategory.IPAddress = string.IsNullOrWhiteSpace(userIp) ? "127.0.0.1" : userIp;

            OperationResult result = leaveService.UpdateLeaveCategory(LeaveCategory);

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