using System.Collections.Generic;
using Core_Layer;

namespace Service_Layer
{
    public interface ILeaveService
    {
        List<LeaveCategory> GetAllCategories();
        LeaveCategory GetCategoryById(int id);
        OperationResult AddLeaveCategory(LeaveCategory category);
        bool IsLeaveCategoryExists(string categoryName);
        OperationResult UpdateLeaveCategory(LeaveCategory category);
        OperationResult DeleteLeaveCategory(int id);
        bool IsDocumentRequired(int categoryId);
    }
}