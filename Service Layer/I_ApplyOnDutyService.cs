using Core_Layer;
using Core_Layer.Business_Object;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service_Layer
{
    public interface IApplyOnDutyService
    {
        OperationResult AddOnDutyApplication(ApplyOnDuty application);
        List<ApplyOnDuty> GetOnDutyByEmployeeName(string employeeName);
        OperationResult DeleteOnDutyApplication(int id);
    }
}
