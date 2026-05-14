using LeaveManagementPortal.ApplicationCodes;
using Core_Layer;
using System;

namespace LeaveManagementPortal.CommonFunctionality
{
    public static class CommonFunction
    {
        public static List<string> GetStatuses()
        {
            List<string> statuses = new List<string>();
            statuses.Add(Constants.Active);
            statuses.Add(Constants.Inactive);
            statuses.Add(Constants.Suspended);
            statuses.Add(Constants.Terminated);
            return statuses;
        }


        // This method is currently not in use, but can be implemented in the future if needed for static leave type management.
        // Currently I am using dynamic leave types from the database to show leaves dropdown in the UI.
        //public static List<string> GetLeaveTypes()
        //{
        //    List<string> leaveTypes = new List<string>();
        //    leaveTypes.Add(Constants.SickLeave);
        //    leaveTypes.Add(Constants.CasualLeave);
        //    leaveTypes.Add(Constants.AnnualLeave);
        //    leaveTypes.Add(Constants.MaternityPaternityLeave);
        //    return leaveTypes;
        //}
    }
}
