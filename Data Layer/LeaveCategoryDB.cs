using Core_Layer;
using Core_Layer.Business_Object;
using MySql.Data.MySqlClient;
using NLog;
using System;
using System.Collections.Generic;

namespace Data_Layer
{
    public class LeaveCategoryDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly I_DatabaseConnection dbConnection;

        public LeaveCategoryDB(I_DatabaseConnection dbProvider)
        {
            this.dbConnection = dbProvider;
        }

        private const string SelectColumns = "LeaveCategoryId AS Id, Title, Description, IsDocumentRequired, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress";

        // ─── Add Leave Category ──────────────────────────────────────────────────────────

        public void AddLeaveCategory(LeaveCategory category)
        {
            try
            {
                using (MySqlConnection conn = this.dbConnection.CreateConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO leave_category (Title, Description, IsDocumentRequired, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress)
                             VALUES (@Title, @Description, @IsDocumentRequired, @CreatedBy, @UpdatedBy, @CreatedOnUTC, @UpdatedOnUTC, @IPAddress);
                             SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", category.Title);
                        cmd.Parameters.AddWithValue("@Description", category.Description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsDocumentRequired", category.IsDocumentRequired);
                        cmd.Parameters.AddWithValue("@CreatedBy", category.CreatedBy ?? "System");
                        cmd.Parameters.AddWithValue("@UpdatedBy", category.UpdatedBy ?? "System");
                        cmd.Parameters.AddWithValue("@CreatedOnUTC", category.CreatedOnUTC);
                        cmd.Parameters.AddWithValue("@UpdatedOnUTC", category.UpdatedOnUTC);
                        cmd.Parameters.AddWithValue("@IPAddress", category.IPAddress ?? "127.0.0.1");

                        category.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                Log.Info($"Added new leave category: {category.Title} (ID: {category.Id})");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DATABASE ERROR: " + ex.Message);
                throw;
            }
        }

        // ─── Read Leave Categories ──────────────────────────────────────────────────────

        public List<LeaveCategory> GetAllLeaveCategories()
        {
            List<LeaveCategory> categoryList = new List<LeaveCategory>();

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM leave_category";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categoryList.Add(new LeaveCategory(reader));
                    }
                }
            }

            Log.Debug($"Retrieved {categoryList.Count} leave category(s).");
            return categoryList;
        }

        public LeaveCategory GetLeaveCategoryById(int id)
        {
            if (id <= 0) return null;

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM leave_category WHERE LeaveCategoryId = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new LeaveCategory(reader);
                    }
                }
            }
            return null;
        }

        // ─── Update Leave Category ──────────────────────────────────────────────────────

        public void UpdateLeaveCategory(LeaveCategory category)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"UPDATE leave_category SET Title = @Title, Description = @Description, IsDocumentRequired = @IsDocumentRequired, UpdatedBy = @UpdatedBy,
                                UpdatedOnUTC = @UpdatedOnUTC, IPAddress = @IPAddress WHERE LeaveCategoryId = @LeaveCategoryId";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@LeaveCategoryId", category.Id);
                    cmd.Parameters.AddWithValue("@IPAddress", category.IPAddress);
                    cmd.Parameters.AddWithValue("@Title", category.Title);
                    cmd.Parameters.AddWithValue("@Description", category.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsDocumentRequired", category.IsDocumentRequired);
                    cmd.Parameters.AddWithValue("@UpdatedBy", category.UpdatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", category.UpdatedOnUTC);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ─── Delete Leave Category ──────────────────────────────────────────────────────

        public void DeleteLeaveCategory(int id)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = "DELETE FROM leave_category WHERE LeaveCategoryId = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}