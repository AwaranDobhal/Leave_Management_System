using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using NLog;
using System;
using System.Collections.Generic;

namespace Service_Layer
{
    public class ApplyWfhService : IApplyWfhService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");

        private readonly ApplyWfhDB wfhDb;

        public ApplyWfhService(ApplyWfhDB wfhDb)
        {
            this.wfhDb = wfhDb;
        }

        public OperationResult AddWfhApplication(ApplyWfh application)
        {
            Log.Debug($"Attempting to submit WFH Application for: {application.EmployeeName}");

            if (wfhDb == null)
            {
                return new OperationResult((int)OperationStatus.Failure, "Database connection not initialized.", application);
            }

            try
            {
                wfhDb.SubmitApplyWfh(application);
                return new OperationResult((int)OperationStatus.Success, "WFH application submitted successfully.", application);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to submit WFH application for {application.EmployeeName}. Error: {ex.Message}");
                return new OperationResult((int)OperationStatus.Failure, "An error occurred while processing your request. Please try again.", application);
            }
        }

        public List<ApplyWfh> GetWfhByEmployeeName(string employeeName)
        {
            List<ApplyWfh> applicationList = wfhDb.GetWfhByEmployeeName(employeeName) ?? new List<ApplyWfh>();
            Log.Debug($"Retrieved {applicationList.Count} WFH records for Employee: {employeeName}");
            return applicationList;
        }

        public OperationResult DeleteWfhApplication(int id)
        {
            try
            {
                wfhDb.DeleteWfhRequest(id);
                return new OperationResult((int)OperationStatus.Success, "WFH request cancelled and deleted successfully.", null);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to delete WFH request {id}. Error: {ex.Message}");
                return new OperationResult((int)OperationStatus.Failure, $"Error cancelling request: {ex.Message}", null);
            }
        }
    }
}