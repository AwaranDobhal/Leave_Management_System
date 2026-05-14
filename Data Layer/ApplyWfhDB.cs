using Core_Layer.Business_Object;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Data_Layer
{
    public class ApplyWfhDB
    {
        private readonly I_DatabaseConnection dbConnection;

        public ApplyWfhDB(I_DatabaseConnection dbProvider)
        {
            dbConnection = dbProvider;
        }

        public void SubmitApplyWfh(ApplyWfh application)
        {
            try
            {
                using (MySqlConnection conn = dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO ApplyWfh(EmployeeName, StartDate, EndDate, Duration, Reason, Status, DocumentPath, CreatedBy, UpdatedBy, IPAddress, CreatedOnUTC, UpdatedOnUTC)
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

        public List<ApplyWfh> GetWfhByEmployeeName(string employeeName)
        {
            List<ApplyWfh> wfhList = new List<ApplyWfh>();

            using (MySqlConnection conn = dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"SELECT * FROM ApplyWfh WHERE EmployeeName = @EmployeeName ORDER BY Id DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeName", employeeName);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            wfhList.Add(new ApplyWfh(reader));
                        }
                    }
                }
            }
            return wfhList;
        }

        public void DeleteWfhRequest(int id)
        {
            try
            {
                using (MySqlConnection conn = dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM ApplyWfh WHERE Id = @Id;";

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