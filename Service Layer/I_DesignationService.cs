using System.Collections.Generic;
using Core_Layer;

namespace Service_Layer
{
    public interface IDesignationService
    {
        OperationResult AddDesignation(Designation designation);
        List<Designation> GetAllDesignations();
        Designation GetDesignationById(int id);
        OperationResult DeleteDesignation(int id);
        OperationResult UpdateDesignation(Designation designation);
    }
}