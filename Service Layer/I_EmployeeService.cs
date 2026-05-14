using System.Collections.Generic;
using Core_Layer;

namespace Service_Layer
{ 
    public interface IEmployeeService
    {
        OperationResult AddEmployee(Employee employee);
        List<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        Employee GetEmployeeByEmail(string email);
        Employee GetEmployeeByEmailAndPassword(string email, string password);
        OperationResult UpdateEmployee(Employee employee);
        OperationResult DeleteEmployee(int id);
    }
}