using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace LeaveManagementPortal.Pages.Tutorials
{
    [BindProperties]
    public class ValidationsModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public ValidationsModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [Required(ErrorMessage = "Please Enter Name")]
        [StringLength(20, ErrorMessage ="Max character limit exceeded!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please Enter Email")]
        [EmailAddress(ErrorMessage ="Please Enter Valid Email Address")]
        public string Email { get; set; }

        [StringLength(12, ErrorMessage = "Phone Number maximum limit exceeded!")]
        public string Phone { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            string name = Name;
            string email = Email;
            string phone = Phone;
        }
    }
}