using System;
using System.Collections.Generic;
using Core_Layer;
using Data_Layer;
using NLog;

namespace Service_Layer
{
    public class DesignationService : IDesignationService
    {
        public static Logger Log = LogManager.GetLogger("Service Layer");
        private readonly DesignationDB designationDb;

        public DesignationService(DesignationDB designationDb)
        {
            this.designationDb = designationDb;
        }

        public OperationResult AddDesignation(Designation designation)
        {
            Designation existingByName = designationDb.GetDesignationByName(designation.Name);
            if (existingByName != null)
            {
                return new OperationResult((int)OperationStatus.Failure, "Designation name already exists.", designation);
            }

            designation.CreatedBy = "System";
            designation.UpdatedBy = "System";
            designation.CreatedOnUTC = DateTime.UtcNow;
            designation.UpdatedOnUTC = DateTime.UtcNow;

            designationDb.AddDesignation(designation);

            return new OperationResult((int)OperationStatus.Success, "Designation added successfully.", designation);
        }

        public OperationResult UpdateDesignation(Designation designation)
        {
            try
            {
                designationDb.UpdateDesignation(designation);
                // ... success code ...
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to update designation ID: {designation.Id}");

                // TEMPORARY FIX: Show the real error message on the screen!
                return new OperationResult((int)OperationStatus.Failure, $"DATABASE ERROR: {ex.Message}");
            }
            return new OperationResult((int)OperationStatus.Success, "Designation updated successfully.", designation);
        }

        public List<Designation> GetAllDesignations()
        {
            return designationDb.GetAllDesignations() ?? new List<Designation>();
        }

        public Designation GetDesignationById(int id)
        {
            return designationDb.GetDesignationById(id);
        }

        public OperationResult DeleteDesignation(int id)
        {
            designationDb.DeleteDesignation(id);
            return new OperationResult((int)OperationStatus.Success, "Designation deleted successfully.", null);
        }

        public bool IsDesignationExists(string designationName)
        {
            return designationDb.IsDesignationExists(designationName);
        }
    }
}