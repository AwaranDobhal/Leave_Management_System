using Core_Layer.Business_Object;
using MySql.Data.MySqlClient;
using NLog;
using System;

namespace Data_Layer
{
    public class ApplyLeaveDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly I_DatabaseConnection dbConnection;

        public ApplyLeaveDB(I_DatabaseConnection dbProvider)
        {
            this.dbConnection = dbProvider;
        }

        public void SubmitApplyLeave(ApplyLeave application)
        {
            try
            {
                using (MySqlConnection conn = this.dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO ApplyLeave(EmployeeName, LeaveType, StartDate, EndDate, Duration, Reason, Status, 
                                    DocumentPath, CreatedBy, UpdatedBy, IPAddress, CreatedOnUTC, UpdatedOnUTC) VALUES(@EmployeeName, 
                                    @LeaveType, @StartDate, @EndDate, @Duration, @Reason, @Status, @DocumentPath, @CreatedBy, 
                                    @UpdatedBy, @IPAddress, @CreatedOnUTC, @UpdatedOnUTC); SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeName", application.EmployeeName);
                        cmd.Parameters.AddWithValue("@LeaveType", application.LeaveType);
                        cmd.Parameters.AddWithValue("@StartDate", application.StartDate);
                        cmd.Parameters.AddWithValue("@EndDate", application.EndDate);
                        cmd.Parameters.AddWithValue("@Duration", application.Duration);
                        cmd.Parameters.AddWithValue("@Reason", application.Reason);
                        cmd.Parameters.AddWithValue("@Status", "Pending");                    // Always starts as pending
                        cmd.Parameters.AddWithValue("@DocumentPath", application.DocumentPath ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CreatedBy", application.CreatedBy);
                        cmd.Parameters.AddWithValue("@UpdatedBy", application.UpdatedBy);
                        cmd.Parameters.AddWithValue("@IPAddress", application.IPAddress);
                        cmd.Parameters.AddWithValue("@CreatedOnUTC", application.CreatedOnUTC);
                        cmd.Parameters.AddWithValue("@UpdatedOnUTC", application.UpdatedOnUTC);

                        application.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                Log.Info($"Employee {application.EmployeeName} applied for {application.LeaveType}. ID: {application.Id}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DATABASE ERROR: " + ex.Message);
                throw;
            }
        }


        public List<ApplyLeave> GetLeavesByEmployeeName(string employeeName)
        {
            List<ApplyLeave> leaveList = new List<ApplyLeave>();

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();

                string query = @"SELECT Id, EmployeeName, LeaveType, StartDate, EndDate, Duration, Reason, Status, DocumentPath, 
                                CreatedBy, UpdatedBy, IPAddress, CreatedOnUTC, UpdatedOnUTC FROM ApplyLeave WHERE 
                                 EmployeeName = @EmployeeName";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeName", employeeName);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            leaveList.Add(new ApplyLeave(reader));
                        }
                    }
                }
            }
            return leaveList;
        }

        public void DeleteLeaveRequest(int id)
        {
            try
            {
                using (MySqlConnection conn = this.dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM ApplyLeave WHERE Id = @Id;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}