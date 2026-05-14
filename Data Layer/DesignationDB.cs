using System;
using System.Collections.Generic;
using Core_Layer;
using MySql.Data.MySqlClient;
using NLog;

namespace Data_Layer
{
    public class DesignationDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly I_DatabaseConnection dbConnection;

        public DesignationDB(I_DatabaseConnection dbProvider)
        {
            this.dbConnection = dbProvider;
        }

        private const string SelectColumns = "DesignationId AS Id, Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress";

        public void AddDesignation(Designation designation)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"INSERT INTO designation (Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress)
                                 VALUES (@Name, @Description, @CreatedBy, @UpdatedBy, @CreatedOnUTC, @UpdatedOnUTC, @IPAddress);
                                 SELECT LAST_INSERT_ID();";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", designation.Name);
                    cmd.Parameters.AddWithValue("@Description", designation.Description);
                    cmd.Parameters.AddWithValue("@CreatedBy", designation.CreatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedBy", designation.UpdatedBy);
                    cmd.Parameters.AddWithValue("@CreatedOnUTC", designation.CreatedOnUTC);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", designation.UpdatedOnUTC);
                    cmd.Parameters.AddWithValue("@IPAddress", designation.IPAddress);

                    designation.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateDesignation(Designation designation)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"UPDATE designation SET Name = @Name, Description = @Description, UpdatedBy = @UpdatedBy, 
                                UpdatedOnUTC = @UpdatedOnUTC, IPAddress = @IPAddress WHERE DesignationId = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", designation.Id);
                    cmd.Parameters.AddWithValue("@Name", designation.Name);
                    cmd.Parameters.AddWithValue("@Description", designation.Description);
                    cmd.Parameters.AddWithValue("@UpdatedBy", designation.UpdatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", designation.UpdatedOnUTC);
                    cmd.Parameters.AddWithValue("@IPAddress", designation.IPAddress ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Designation> GetAllDesignations()
        {
            List<Designation> designationList = new List<Designation>();
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM designation";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        designationList.Add(new Designation(reader));
                    }
                }
            }
            return designationList;
        }

        public Designation GetDesignationByName(string name)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM designation WHERE Name = @Name";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) return new Designation(reader);
                    }
                }
            }
            return null;
        }

        public Designation GetDesignationById(int id)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM designation WHERE DesignationId = @Id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) return new Designation(reader);
                    }
                }
            }
            return null;
        }

        public void DeleteDesignation(int id)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = "DELETE FROM designation WHERE DesignationId = @Id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}