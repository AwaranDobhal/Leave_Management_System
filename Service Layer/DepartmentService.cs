using System;
using System.Collections.Generic;
using Core_Layer;
using Data_Layer;
using NLog;

namespace Service_Layer
{
    public class DepartmentService : IDepartmentService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");
        private readonly DepartmentDB departmentDb;

        public DepartmentService(DepartmentDB departmentDb)
        {
            this.departmentDb = departmentDb;
        }

        public OperationResult AddDepartment(Department department)
        {
            Log.Debug(string.Format(ServiceConstant.AuditMessages.Department_Add_Attempt, department.Name));
            if (departmentDb == null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.Database_Not_Initialized_Message, department); 
            }

            Department existingByName = departmentDb.GetDepartmentByName(department.Name);
            if (existingByName != null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.Department_Name_Duplicate_Message, department); 
            }

            department.CreatedBy = "System";
            department.UpdatedBy = "System";
            department.CreatedOnUTC = DateTime.UtcNow;
            department.UpdatedOnUTC = DateTime.UtcNow;

            departmentDb.AddDepartment(department);

            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.DepartmentAddedSuccessMessage, department); 
        }

        public List<Department> GetAllDepartments()
        {
            List<Department> departmentList = departmentDb.GetAllDepartments() ?? new List<Department>();
            Log.Debug(string.Format(ServiceConstant.AuditMessages.Department_GetAll, departmentList.Count));
            return departmentList;
        }

        public Department GetDepartmentById(int id)
        {
            return departmentDb.GetDepartmentById(id); 
        }

        public OperationResult UpdateDepartment(Department department)
        {
            Department existing = departmentDb.GetDepartmentById(department.Id);
            if (existing == null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.Department_Not_Found_Message, null);
            }

            department.CreatedBy = existing.CreatedBy; 
            department.CreatedOnUTC = existing.CreatedOnUTC;

            department.UpdatedBy = "System";
            department.UpdatedOnUTC = DateTime.UtcNow;

            departmentDb.UpdateDepartment(department);

            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.DepartmentUpdatedSuccessMessage, department);
        }

        public OperationResult DeleteDepartment(int id)
        { 
            departmentDb.DeleteDepartment(id); 
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.DepartmentDeletedSuccessMessage, null);
        }
    }
}