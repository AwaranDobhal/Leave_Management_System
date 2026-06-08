using Core_Layer.Business_Object;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class ApplyWfhDB
    {
        private readonly Database db;

        public ApplyWfhDB()
        {
            db = DatabaseFactory.CreateDatabase("Local");
        }

        // ==================== ADD ====================

        public void SubmitApplyWfh(ApplyWfh application)
        {
            try
            {
                string query = "INSERT INTO ApplyWfh(EmployeeName, StartDate, EndDate, Duration, Reason, Status, DocumentPath, CreatedBy, " +
                                "UpdatedBy, IPAddress, CreatedOnUTC, UpdatedOnUTC) VALUES(@EmployeeName, @StartDate, @EndDate, @Duration, " +
                                "@Reason, @Status, @DocumentPath, @CreatedBy, @UpdatedBy, @IPAddress, @CreatedOnUTC, @UpdatedOnUTC); " +
                                "SELECT LAST_INSERT_ID();";

                DbCommand cmd = db.GetSqlStringCommand(query);

                db.AddInParameter(cmd, "@EmployeeName", DbType.String, application.EmployeeName);
                db.AddInParameter(cmd, "@StartDate", DbType.DateTime, application.StartDate);
                db.AddInParameter(cmd, "@EndDate", DbType.DateTime, application.EndDate);
                db.AddInParameter(cmd, "@Duration", DbType.Int32, application.Duration);
                db.AddInParameter(cmd, "@Reason", DbType.String, application.Reason);
                db.AddInParameter(cmd, "@Status", DbType.String, "Pending");
                db.AddInParameter(cmd, "@DocumentPath", DbType.String, application.DocumentPath ?? (object)DBNull.Value);
                db.AddInParameter(cmd, "@CreatedBy", DbType.String, application.CreatedBy ?? application.EmployeeName);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, application.UpdatedBy ?? application.EmployeeName);
                db.AddInParameter(cmd, "@IPAddress", DbType.String, application.IPAddress);
                db.AddInParameter(cmd, "@CreatedOnUTC", DbType.DateTime, application.CreatedOnUTC == default ? DateTime.UtcNow : application.CreatedOnUTC);
                db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, application.UpdatedOnUTC == default ? DateTime.UtcNow : application.UpdatedOnUTC);

                application.Id = Convert.ToInt32(db.ExecuteScalar(cmd));
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ==================== READ ====================

        public List<ApplyWfh> GetWfhByEmployeeName(string employeeName)
        {
            List<ApplyWfh> wfhList = new List<ApplyWfh>();

            string query = "SELECT * FROM ApplyWfh WHERE EmployeeName = @EmployeeName ORDER BY Id DESC";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@EmployeeName", DbType.String, employeeName);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                while (reader.Read())
                    wfhList.Add(new ApplyWfh(reader));
            }

            return wfhList;
        }

        // ==================== DELETE ====================

        public void DeleteWfhRequest(int id)
        {
            try
            {
                string query = "DELETE FROM ApplyWfh WHERE Id = @Id;";

                DbCommand cmd = db.GetSqlStringCommand(query);
                db.AddInParameter(cmd, "@Id", DbType.Int32, id);

                db.ExecuteNonQuery(cmd);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ==================== CHECK ====================

        public bool CheckIfWFHExists(string employeeName, DateTime startDate, DateTime endDate)
        {
            string query = "SELECT EXISTS(SELECT 1 FROM ApplyWfh WHERE EmployeeName = @EmployeeName AND StartDate <= @EndDate AND " +
                            "EndDate >= @StartDate)";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@EmployeeName", DbType.String, employeeName);
            db.AddInParameter(cmd, "@StartDate", DbType.DateTime, startDate.Date);
            db.AddInParameter(cmd, "@EndDate", DbType.DateTime, endDate.Date);

            return Convert.ToBoolean(db.ExecuteScalar(cmd));
        }
    }
}