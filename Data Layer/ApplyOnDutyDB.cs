using Core_Layer.Business_Object;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Data_Layer
{
    public class ApplyOnDutyDB
    {
        private readonly I_DatabaseConnection dbConnection;

        public ApplyOnDutyDB(I_DatabaseConnection dbProvider)
        {
            dbConnection = dbProvider;
        }

        public void SubmitApplyOnDuty(ApplyOnDuty application)
        {
            try
            {
                using (MySqlConnection conn = dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO ApplyOnDuty(EmployeeName, StartDate, EndDate, Duration, Reason, Status, DocumentPath, CreatedBy, UpdatedBy, IPAddress, CreatedOnUTC, UpdatedOnUTC)
                                   VALUES(@EmployeeName, @StartDate, @EndDate, @Duration, @Reason, @Status, @DocumentPath, @CreatedBy, @UpdatedBy, @IPAddress, @CreatedOnUTC, @UpdatedOnUTC);
                                   SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeName", application.EmployeeName);
                        cmd.Parameters.AddWithValue("@StartDate", application.StartDate);
                        cmd.Parameters.AddWithValue("@EndDate", application.EndDate);
                        cmd.Parameters.AddWithValue("@Duration", application.Duration);
                        cmd.Parameters.AddWithValue("@Reason", application.Reason);
                        cmd.Parameters.AddWithValue("@Status", "Pending");
                        cmd.Parameters.AddWithValue("@DocumentPath", application.DocumentPath ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CreatedBy", application.CreatedBy ?? application.EmployeeName);
                        cmd.Parameters.AddWithValue("@UpdatedBy", application.UpdatedBy ?? application.EmployeeName);
                        cmd.Parameters.AddWithValue("@IPAddress", application.IPAddress);
                        cmd.Parameters.AddWithValue("@CreatedOnUTC", application.CreatedOnUTC == default ? DateTime.UtcNow : application.CreatedOnUTC);
                        cmd.Parameters.AddWithValue("@UpdatedOnUTC", application.UpdatedOnUTC == default ? DateTime.UtcNow : application.UpdatedOnUTC);

                        application.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<ApplyOnDuty> GetOnDutyByEmployeeName(string employeeName)
        {
            List<ApplyOnDuty> onDutyList = new List<ApplyOnDuty>();

            using (MySqlConnection conn = dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"SELECT * FROM ApplyOnDuty WHERE EmployeeName = @EmployeeName";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeName", employeeName);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            onDutyList.Add(new ApplyOnDuty(reader));
                        }
                    }
                }
            }
            return onDutyList;
        }

        public void DeleteOnDutyRequest(int id)
        {
            try
            {
                using (MySqlConnection conn = dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM ApplyOnDuty WHERE Id = @Id;";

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