using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LeaveManagementPortal.Pages.Tutorials
{
    [BindProperties]                  // Applied to a single public property. By default, it only binds data from non-GET requests (e.g., POST, PUT).
    public class TestModel : PageModel
    {
        //public string Name { get; set; }
        //public string Location { get; set; }
        //public int Age { get; set; }

        public List<Employee> EmployeeList { get; set; }

        public class Employee
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
        }
        public void OnGet()
        {
            //Name = "Awaran Dobhal";
            //Location = "Srinagar Garhwal";
            Employee employee = new Employee();
            employee.Name = "Awaran Dobhal";
            employee.Age = 23;
            employee.Email = "awarandobhal796@gmail.com";
            employee.Phone = "6435346242";

            Employee employee2 = new Employee();
            employee2.Name = "Ashutosh Rawat";
            employee2.Age = 22;
            employee2.Email = "ashutoshrawat96@gmail.com";
            employee2.Phone = "6435342442";

            EmployeeList = new List<Employee>();    
            EmployeeList.Add(employee);
            EmployeeList.Add(employee2);
        }

        public void OnPost()
        {
            //int age = Age;
        }
    }
}
