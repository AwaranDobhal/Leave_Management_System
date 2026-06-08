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
                string path = $"E:\\Microsoft Visual Studio\\Leave Management System\\LeaveManagementPortal\\ProfilePicture\\{fileName}"; ;
                return File(System.IO.File.ReadAllBytes(path), "image/jpeg");
            }
            else 
            { 
                return NotFound(); 
            }
        }
    }
}
