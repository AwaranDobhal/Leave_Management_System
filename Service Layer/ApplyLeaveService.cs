using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using NLog;
using System;

namespace Service_Layer
{
    public class ApplyLeaveService : IApplyLeaveService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");

        private readonly ApplyLeaveDB applyLeaveDb;
        public ApplyLeaveService(ApplyLeaveDB applyLeaveDb)
        {
            this.applyLeaveDb = applyLeaveDb;
        }
        public OperationResult AddLeaveApplication(ApplyLeave application)
        {
            Log.Debug($"Attempting to submit Leave Application for: {application.EmployeeName}");

            if (applyLeaveDb == null)
            {
                return new OperationResult((int)OperationStatus.Failure, "Database connection not initialized.", application);
            }


            //ApplyLeave existingByName = applyLeaveDb.GetLeaveByLeaveType(application.LeaveType);
            //if (existingByName != null)
            //{
            //    return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.LeaveApplied_Duplicate_Message, application);
            //}

            try
            {
                applyLeaveDb.SubmitApplyLeave(application);

                return new OperationResult((int)OperationStatus.Success, "Leave application submitted successfully.", application);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to submit leave application for {application.EmployeeName}. Error: {ex.Message}");
                return new OperationResult((int)OperationStatus.Failure, "An error occurred while processing your request. Please try again.", application);
            }
        }

        public List<ApplyLeave> GetLeavesByEmployeeName(string employeeName)
        {
            List<ApplyLeave> applicationList = applyLeaveDb.GetLeavesByEmployeeName(employeeName) ?? new List<ApplyLeave>();
            Log.Debug($"Retrieved {applicationList.Count} leave records for Employee: {employeeName}");
            return applicationList;
        }

        public OperationResult DeleteLeaveApplication(int id)
        {
            try
            {
                applyLeaveDb.DeleteLeaveRequest(id);
                return new OperationResult((int)OperationStatus.Success, "Leave request cancelled and deleted successfully.", null);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to delete Leave request {id}. Error: {ex.Message}");
                return new OperationResult((int)OperationStatus.Failure, $"Error cancelling request: {ex.Message}", null);
            }
        }
    }
}