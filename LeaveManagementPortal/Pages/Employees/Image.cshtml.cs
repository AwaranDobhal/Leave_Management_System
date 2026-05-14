using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LeaveManagementPortal.Pages.Employees
{
    public class ImageModel : BaseModel
    {
        public IActionResult OnGet(string fileName)
        {
            if(!string.IsNullOrEmpty(fileName))
            {
                string path = $"E:\\Visual Studio\\C# Programming\\LeaveManagementPortal\\ProfilePicture\\{fileName}"; ;
                return File(System.IO.File.ReadAllBytes(path), "image/jpeg");
            }
            else 
            { 
                return NotFound(); 
            }
        }
    }
}
