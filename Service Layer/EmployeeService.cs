using Core_Layer;
using Data_Layer;
using NLog;
using Service_Layer;
using System.Text.Encodings.Web;

namespace LeaveManagementPortal.Services
{
    public class EmployeeService : IEmployeeService
    {
        public static Logger log = LogManager.GetLogger("Service Layer");

        private readonly EmployeeDB employeeDb;

        public EmployeeService(EmployeeDB employeeDb)
        {
            this.employeeDb = employeeDb;
        }

        public OperationResult AddEmployee(Employee employee)
        {
            if (employeeDb == null)
            {
                return new OperationResult((int)OperationStatus.Failure, "Database connection not initialized.", employee);
            }

            if (employee.Id > 0)
            {
                Employee alreadyExistEmployeeById = employeeDb.GetEmployeeById(employee.Id);
                if (alreadyExistEmployeeById != null)
                {
                    return new OperationResult((int)OperationStatus.Failure, "Employee with this ID already exists.", employee);
                }
            }

            if (!string.IsNullOrEmpty(employee.Phone) && employee.Phone.Length > 12)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.Employee_Phone_Failure_Message, employee);
            }

            Employee alreadyExistEmployee = employeeDb.GetEmployeeByEmail(employee.Email);
            if (alreadyExistEmployee != null)
            {
                return new OperationResult((int)OperationStatus.Failure, "Email is already in use.", employee);
            }
            log.Debug($"Attempting to add employee: {employee.Name}.");

            employee.CreatedBy = "System";
            employee.CreatedOnUTC = DateTime.UtcNow;
            employee.UpdatedOnUTC = DateTime.UtcNow;
            employee.UpdatedBy = "System";

            employeeDb.AddEmployee(employee);
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.EmployeeAddedSuccessMessage, employee);
        }

        public List<Employee> GetAllEmployees()
        {
            log.Debug("Fetched all employee records.");
            return employeeDb.GetAllEmployees();
        }

        public Employee GetEmployeeById(int id)
        {
            return employeeDb.GetEmployeeById(id);
        }

        public Employee GetEmployeeByEmail(string email)
        {
            return employeeDb.GetEmployeeByEmail(email);
        }

        public Employee GetEmployeeByEmailAndPassword(string Email, string Password)
        {
            return employeeDb.GetEmployeeByEmailAndPassword(Email, Password);
        }

        public OperationResult UpdateEmployee(Employee employee)
        {
            if (employee.Id <= 0)
            {
                log.Error("Update failed: Received an ID of 0. The frontend is not passing the Employee ID correctly.");
                return new OperationResult((int)OperationStatus.Failure, "Invalid Employee ID.", null);
            }

            Employee existing = employeeDb.GetEmployeeById(employee.Id);

            if (existing == null)
            {
                log.Warn($"Update failed: No record found in DB for ID {employee.Id}");
                return new OperationResult((int)OperationStatus.Failure, "Employee not found in database.", null);
            }

            employee.CreatedBy = existing.CreatedBy;
            employee.CreatedOnUTC = existing.CreatedOnUTC;

            employee.UpdatedOnUTC = DateTime.UtcNow;
            employee.UpdatedBy = "System";

            employeeDb.UpdateEmployee(employee);
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.EmployeeUpdatedSuccessMessage, employee);
        }

        public OperationResult DeleteEmployee(int id)
        {
            log.Debug($"Attempting to delete employee with ID: {id}");

            employeeDb.DeleteEmployee(id);
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.EmployeeDeletedSuccessMessage, null);
        }

    }
}