using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LeaveManagementPortal.Pages
{
    public class BaseModel : PageModel
    {
        public void Success(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        public void Error(string message)
        {
            TempData["ErrorMessage"] = message;
        }
    }
}
