using Core_Layer;
using Core_Layer.Business_Object;
using Data_Layer;
using NLog;
using System;
using System.Collections.Generic;

namespace Service_Layer
{
    public class LeaveCategoryService : ILeaveService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");
        private readonly LeaveCategoryDB leaveCategoryDb;

        public LeaveCategoryService(LeaveCategoryDB leaveCategoryDb)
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

            LeaveCategory existingByName = leaveCategoryDb.GetLeaveCategoryByName(category.Title);
            if (existingByName != null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.LeaveCategory_Title_Duplicate_Message, category);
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

            LeaveCategory existingByName = leaveCategoryDb.GetLeaveCategoryByName(category.Title);
            if (existingByName != null)
            {
                return new OperationResult((int)OperationStatus.Failure, ServiceConstant.Messages.LeaveCategory_Title_Duplicate_Message, category);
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