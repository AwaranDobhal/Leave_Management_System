using System.Collections.Generic;
using Core_Layer;

namespace Service_Layer
{
    /// <summary>
    /// Defines the contract for all department-related business operations.
    /// Implementations must reside in the Service Layer; no data-access code is permitted here.
    /// </summary>
    public interface IDepartmentService
    {
        OperationResult AddDepartment(Department department);
        List<Department> GetAllDepartments();
        Department GetDepartmentById(int id);
        OperationResult UpdateDepartment(Department department);
        OperationResult DeleteDepartment(int id);
    }
}