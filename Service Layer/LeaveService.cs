using System;
using System.Collections.Generic;
using Core_Layer;
using Data_Layer;
using NLog;

namespace Service_Layer
{
    public class LeaveService : ILeaveService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");
        private readonly LeaveCategoryDB leaveCategoryDb;

        public LeaveService(LeaveCategoryDB leaveCategoryDb)
        {
            this.leaveCategoryDb = leaveCategoryDb;
        }

        public OperationResult AddLeaveCategory(LeaveCategory category)
        {
            Log.Debug(string.Format(ServiceConstant.AuditMessages.LeaveCategory_Add_Attempt, category.Title));
            if (leaveCategoryDb == null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.Database_Not_Initialized_Message, category);
            }

            category.CreatedBy = "System";
            category.UpdatedBy = "System";
            category.CreatedOnUTC = DateTime.UtcNow;
            category.UpdatedOnUTC = DateTime.UtcNow;

            leaveCategoryDb.AddLeaveCategory(category);
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.LeaveCategoryAddedSuccessMessage, category);
        }

        public List<LeaveCategory> GetAllCategories()
        {
            List<LeaveCategory> categoryList = leaveCategoryDb.GetAllLeaveCategories() ?? new List<LeaveCategory>();
            Log.Debug(string.Format(ServiceConstant.AuditMessages.LeaveCategory_GetAll, categoryList.Count));
            return categoryList;
        }

        public LeaveCategory GetCategoryById(int id)
        {
            return leaveCategoryDb.GetLeaveCategoryById(id);
        }

        public OperationResult UpdateLeaveCategory(LeaveCategory category)
        {
            Log.Debug(string.Format(ServiceConstant.AuditMessages.LeaveCategory_Update_Attempt, category.Id));
            LeaveCategory existing = leaveCategoryDb.GetLeaveCategoryById(category.Id);
            if (existing == null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.LeaveCategory_Not_Found_Message, null);
            }

            category.CreatedBy = existing.CreatedBy;
            category.CreatedOnUTC = existing.CreatedOnUTC;
            category.UpdatedBy = "System";
            category.UpdatedOnUTC = DateTime.UtcNow;

            leaveCategoryDb.UpdateLeaveCategory(category);
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.LeaveCategoryUpdatedSuccessMessage, category);
        }

        public OperationResult DeleteLeaveCategory(int id)
        {
            Log.Debug(string.Format(ServiceConstant.AuditMessages.LeaveCategory_Delete_Attempt, id));
            leaveCategoryDb.DeleteLeaveCategory(id);
            return new OperationResult((int)OperationStatus.Success, ServiceConstant.Messages.LeaveCategoryDeletedSuccessMessage, null);
        }

        public bool IsDocumentRequired(int categoryId)
        {
            LeaveCategory category = leaveCategoryDb.GetLeaveCategoryById(categoryId);
            return category?.IsDocumentRequired ?? false;
        }
    }
}