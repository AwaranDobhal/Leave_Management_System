using Core_Layer.Business_Object;
using Microsoft.Practices.EnterpriseLibrary.Data;
using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class ApplyLeaveDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly Database db;

        public ApplyLeaveDB()
        {
            db = DatabaseFactory.CreateDatabase("Local");
        }

        // ==================== ADD ====================

        public void SubmitApplyLeave(ApplyLeave application)
        {
            try
            {
                string query = "INSERT INTO ApplyLeave(EmployeeName, LeaveType, StartDate, EndDate, Duration, Reason, Status, DocumentPath, " +
                                 "CreatedBy, UpdatedBy, IPAddress, CreatedOnUTC, UpdatedOnUTC) VALUES(@EmployeeName, @LeaveType, @StartDate, " +
                                    "@EndDate, @Duration, @Reason, @Status, @DocumentPath, @CreatedBy, @UpdatedBy, @IPAddress, @CreatedOnUTC, " +
                                        "@UpdatedOnUTC); SELECT LAST_INSERT_ID();";

                DbCommand cmd = db.GetSqlStringCommand(query);

                db.AddInParameter(cmd, "@EmployeeName", DbType.String, application.EmployeeName);
                db.AddInParameter(cmd, "@LeaveType", DbType.String, application.LeaveType);
                db.AddInParameter(cmd, "@StartDate", DbType.DateTime, application.StartDate);
                db.AddInParameter(cmd, "@EndDate", DbType.DateTime, application.EndDate);
                db.AddInParameter(cmd, "@Duration", DbType.Int32, application.Duration);
                db.AddInParameter(cmd, "@Reason", DbType.String, application.Reason);
                db.AddInParameter(cmd, "@Status", DbType.String, "Pending");
                db.AddInParameter(cmd, "@DocumentPath", DbType.String, application.DocumentPath ?? (object)DBNull.Value);
                db.AddInParameter(cmd, "@CreatedBy", DbType.String, application.CreatedBy);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, application.UpdatedBy);
                db.AddInParameter(cmd, "@IPAddress", DbType.String, application.IPAddress);
                db.AddInParameter(cmd, "@CreatedOnUTC", DbType.DateTime, application.CreatedOnUTC);
                db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, application.UpdatedOnUTC);

                application.Id = Convert.ToInt32(db.ExecuteScalar(cmd));
                Log.Info($"Employee {application.EmployeeName} applied for {application.LeaveType}. ID: {application.Id}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DATABASE ERROR: " + ex.Message);
                throw;
            }
        }

        // ==================== READ ====================

        public List<ApplyLeave> GetLeavesByEmployeeName(string employeeName)
        {
            List<ApplyLeave> leaveList = new List<ApplyLeave>();

            string query = "SELECT Id, EmployeeName, LeaveType, StartDate, EndDate, Duration, Reason, Status, DocumentPath, CreatedBy, UpdatedBy," +
                            "IPAddress, CreatedOnUTC, UpdatedOnUTC FROM ApplyLeave WHERE EmployeeName = @EmployeeName";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@EmployeeName", DbType.String, employeeName);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                while (reader.Read())
                    leaveList.Add(new ApplyLeave(reader));
            }

            return leaveList;
        }

        // ==================== DELETE ====================

        public void DeleteLeaveRequest(int id)
        {
            try
            {
                string query = "DELETE FROM ApplyLeave WHERE Id = @Id;";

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

        public bool CheckIfLeaveExists(string employeeName, string leaveType, DateTime startDate, DateTime endDate)
        {
            string query = "SELECT EXISTS(SELECT 1 FROM ApplyLeave WHERE EmployeeName = @EmployeeName AND LeaveType = @LeaveType AND " +
                            "StartDate <= @EndDate AND EndDate >= @StartDate)";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@EmployeeName", DbType.String, employeeName);
            db.AddInParameter(cmd, "@LeaveType", DbType.String, leaveType);
            db.AddInParameter(cmd, "@StartDate", DbType.DateTime, startDate.Date);
            db.AddInParameter(cmd, "@EndDate", DbType.DateTime, endDate.Date);

            return Convert.ToBoolean(db.ExecuteScalar(cmd));
        }


        //public ApplyLeave GetLeaveByLeaveType(string leaveType)
        //{
        //    string query = "SELECT * FROM ApplyLeave WHERE LeaveType = @LeaveType";

        //    DbCommand cmd = db.GetSqlStringCommand(query);
        //    db.AddInParameter(cmd, "@LeaveType", DbType.String, leaveType);

        //    using (IDataReader reader = db.ExecuteReader(cmd))
        //    {
        //        if (reader.Read())
        //        {
        //            return new ApplyLeave
        //            {
        //                LeaveType = reader["LeaveType"].ToString(),
        //                StartDate = Convert.ToDateTime(reader["StartDate"]),
        //                EndDate = Convert.ToDateTime(reader["EndDate"]),
        //            };

        //        }
        //    }
        //    return null;
        //}


    }
}