using Core_Layer;
using Core_Layer.Business_Object;
using System.Collections.Generic;

namespace Service_Layer
{
    public interface IApplyWfhService
    {
        OperationResult AddWfhApplication(ApplyWfh application);
        List<ApplyWfh> GetWfhByEmployeeName(string employeeName);
        OperationResult DeleteWfhApplication(int id);
    }
}