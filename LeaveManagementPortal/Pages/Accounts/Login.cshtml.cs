using LeaveManagementPortal.Services;
using Core_Layer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mysqlx.Notice;
using Service_Layer;
using System.Security.Claims;

namespace LeaveManagementPortal.Pages.Accounts
{
    [BindProperties]
    public class LoginModel : BaseModel
    {
        private readonly IEmployeeService employeeService;
        public LoginModel(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }
        public string Email { get; set; }
        public string Password { get; set; }

        public IActionResult OnPost()
        {
            Employee employee = employeeService.GetEmployeeByEmailAndPassword(Email, Password);

            if (employee == null)
            {
                Error("Login failed. Invalid email or password.");
                return Page();
            }

            List<Claim> claims = new List<Claim>();
            Claim claim = new Claim(ClaimTypes.Sid, employee.Id.ToString(), ClaimValueTypes.Integer32);
            claims.Add(claim);

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            AuthenticationHttpContextExtensions.SignInAsync(HttpContext, "CookieAuth", 
                                                            new ClaimsPrincipal(identity), 
                                                            new AuthenticationProperties()  
                                                            { 
                                                                IsPersistent = false, 
                                                            });

            string employeeName = employee.Name;
            HttpContext.Session.SetString("Current Employee", employeeName);

            //Success("Login successful for employee: " + employee.Name);
            return RedirectToPage("/Index");


        }
    }
}