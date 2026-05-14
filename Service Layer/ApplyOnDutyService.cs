using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using NLog;
using System;
using System.Collections.Generic;

namespace Service_Layer
{
    public class ApplyOnDutyService : IApplyOnDutyService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");

        private readonly ApplyOnDutyDB onDutyDb;

        public ApplyOnDutyService(ApplyOnDutyDB onDutyDb)
        {
            this.onDutyDb = onDutyDb;
        }

        public OperationResult AddOnDutyApplication(ApplyOnDuty application)
        {
            Log.Debug($"Attempting to submit On Duty Application for: {application.EmployeeName}");

            if (onDutyDb == null)
            {
                return new OperationResult((int)OperationStatus.Failure, "Database connection not initialized.", application);
            }

            try
            {
                onDutyDb.SubmitApplyOnDuty(application);
                return new OperationResult((int)OperationStatus.Success, "On Duty application submitted successfully.", application);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to submit On Duty application for {application.EmployeeName}. Error: {ex.Message}");
                return new OperationResult((int)OperationStatus.Failure, "An error occurred while processing your request. Please try again.", application);
            }
        }

        public List<ApplyOnDuty> GetOnDutyByEmployeeName(string employeeName)
        {
            List<ApplyOnDuty> applicationList = onDutyDb.GetOnDutyByEmployeeName(employeeName) ?? new List<ApplyOnDuty>();
            Log.Debug($"Retrieved {applicationList.Count} On Duty records for Employee: {employeeName}");
            return applicationList;
        }

        public OperationResult DeleteOnDutyApplication(int id)
        {
            try
            {
                onDutyDb.DeleteOnDutyRequest(id);
                return new OperationResult((int)OperationStatus.Success, "On Duty request cancelled and deleted successfully.", null);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to delete On Duty request {id}. Error: {ex.Message}");
                return new OperationResult((int)OperationStatus.Failure, $"Error cancelling request: {ex.Message}", null);
            }
        }
    }
}