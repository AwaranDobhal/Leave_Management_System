using Core_Layer;
using Core_Layer.Business_Object; // Ensure this matches your namespace
using Data_Layer;
using System.Collections;
using System.Collections.Generic;

namespace Service_Layer
{
    public interface IApplyLeaveService
    {
        // New methods for Leave Applications
        OperationResult AddLeaveApplication(ApplyLeave application);
        List<ApplyLeave> GetLeavesByEmployeeName(string employeeName);
        OperationResult DeleteLeaveApplication(int id);
    }
}