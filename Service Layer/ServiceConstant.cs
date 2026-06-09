namespace Service_Layer
{
    public static class ServiceConstant
    {
        public static class Messages
        {
            public const string EmployeeAddedSuccessMessage = "Employee added successfully.";
            public const string EmployeeUpdatedSuccessMessage = "Employee updated successfully.";
            public const string EmployeeDeletedSuccessMessage = "Employee deleted successfully.";
            public const string Employee_Phone_Failure_Message = "Phone number must not exceed 12 characters.";
            public const string Employee_Email_Duplicate_Message = "An employee with this email address already exists.";
            public const string Employee_Id_Duplicate_Message = "An employee with this ID already exists.";
            public const string Database_Not_Initialized_Message = "Database connection is not initialized.";
            public const string Employee_Not_Found_Message = "Employee not found in the database.";
            public const string Employee_Invalid_Id_Message = "Invalid Employee ID. The frontend must supply a valid positive integer ID.";

            public const string DepartmentAddedSuccessMessage = "Department added successfully.";
            public const string DepartmentUpdatedSuccessMessage = "Department updated successfully.";
            public const string DepartmentDeletedSuccessMessage = "Department deleted successfully.";
            public const string DepartmentNameDuplicateMessage = "A department with this name already exists.";
            public const string Department_Not_Found_Message = "Department not found in the database.";
            public const string Department_Invalid_Id_Message = "Invalid Department ID.";

            public const string LeaveCategoryAddedSuccessMessage = "Leave category added successfully.";
            public const string LeaveCategoryUpdatedSuccessMessage = "Leave category updated successfully.";
            public const string LeaveCategoryDeletedSuccessMessage = "Leave category deleted successfully.";
            public const string LeaveCategory_Not_Found_Message = "Leave category not found in the database.";
            public const string LeaveCategory_Title_Duplicate_Message = "A leave category with this title already exists.";

            public const string LeaveApplied_Duplicate_Message = "A leave with this name already applied.";

        }

        public static class AuditMessages
        {
            public const string Employee_Add_Attempt = "AUDIT | Action=AddEmployee     | Employee={0}";
            public const string Employee_Add_Success = "AUDIT | Action=AddEmployee     | Status=Success  | EmployeeId={0} | Name={1}";
            public const string Employee_Add_Failure = "AUDIT | Action=AddEmployee     | Status=Failure  | Reason={0}";
            public const string Employee_Update_Attempt = "AUDIT | Action=UpdateEmployee  | EmployeeId={0}";
            public const string Employee_Update_Success = "AUDIT | Action=UpdateEmployee  | Status=Success  | EmployeeId={0}";
            public const string Employee_Update_Failure = "AUDIT | Action=UpdateEmployee  | Status=Failure  | EmployeeId={0} | Reason={1}";
            public const string Employee_Delete_Attempt = "AUDIT | Action=DeleteEmployee  | EmployeeId={0}";
            public const string Employee_Delete_Success = "AUDIT | Action=DeleteEmployee  | Status=Success  | EmployeeId={0}";
            public const string Employee_GetAll = "AUDIT | Action=GetAllEmployees | RecordCount={0}";

            public const string Department_Add_Attempt = "AUDIT | Action=AddDepartment    | Name={0}";
            public const string Department_Add_Success = "AUDIT | Action=AddDepartment    | Status=Success | DepartmentId={0} | Name={1}";
            public const string Department_Add_Failure = "AUDIT | Action=AddDepartment    | Status=Failure | Reason={0}";
            public const string Department_Update_Attempt = "AUDIT | Action=UpdateDepartment | DepartmentId={0}";
            public const string Department_Update_Success = "AUDIT | Action=UpdateDepartment | Status=Success | DepartmentId={0}";
            public const string Department_Update_Failure = "AUDIT | Action=UpdateDepartment | Status=Failure | DepartmentId={0} | Reason={1}";
            public const string Department_Delete_Attempt = "AUDIT | Action=DeleteDepartment | DepartmentId={0}";
            public const string Department_Delete_Success = "AUDIT | Action=DeleteDepartment | Status=Success | DepartmentId={0}";
            public const string Department_GetAll = "AUDIT | Action=GetAllDepartments | RecordCount={0}";

            public const string LeaveCategory_Add_Attempt = "AUDIT | Action=AddLeaveCategory | Title={0}";
            public const string LeaveCategory_Update_Attempt = "AUDIT | Action=UpdateLeaveCategory | Id={0}";
            public const string LeaveCategory_Delete_Attempt = "AUDIT | Action=DeleteLeaveCategory | Id={0}";
            public const string LeaveCategory_GetAll = "AUDIT | Action=GetAllLeaveCategories | RecordCount={0}";
        }

        public static class Rules
        {
            public const int MaxPhoneLength = 12;
            public const string SystemUser = "System";
        }
    }
}