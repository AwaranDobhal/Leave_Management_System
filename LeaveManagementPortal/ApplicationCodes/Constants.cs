using System;

namespace LeaveManagementPortal.ApplicationCodes
{
    public static class Constants
    {
        // Department constants
        public const string HRDepartment = "Human Resource";
        public const string ITDepartment = "Information Technology";
        public const string PayrollDepartment = "Payroll";
        public const string LeaveDepartment = "Leave";
        public const string AttendanceDepartment = "Attendance";

        // Employee status constants
        public const string Active = "Active";
        public const string Inactive = "Inactive";
        public const string Suspended = "Suspended";
        public const string Terminated = "Terminated";

        // Leave type constants
        public const string SickLeave = "Sick Leave";
        public const string CasualLeave = "Casual Leave";
        public const string AnnualLeave = "Annual Leave";
        public const string MaternityPaternityLeave = "Maternity/Paternity Leave";
    }
}
