using System;
using System.Collections.Generic;
using Core_Layer;
using MySql.Data.MySqlClient;
using NLog;

namespace Data_Layer
{
    public class DepartmentDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly I_DatabaseConnection dbConnection;

        public DepartmentDB(I_DatabaseConnection dbProvider)
        {
            this.dbConnection = dbProvider;
        }

        private const string SelectColumns = "DepartmentId AS Id, Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress";

        // ─── Add Departments────────────────────────────────────────────────────────────────

        public void AddDepartment(Department department)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"INSERT INTO department (Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress)
                                 VALUES (@Name, @Description, @CreatedBy, @UpdatedBy, @CreatedOnUTC, @UpdatedOnUTC, @IPAddress);
                                  SELECT LAST_INSERT_ID();";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", department.Name);
                    cmd.Parameters.AddWithValue("@Description", department.Description);
                    cmd.Parameters.AddWithValue("@CreatedBy", department.CreatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedBy", department.UpdatedBy);
                    cmd.Parameters.AddWithValue("@CreatedOnUTC", department.CreatedOnUTC);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", department.UpdatedOnUTC);
                    cmd.Parameters.AddWithValue("@IPAddress", department.IPAddress);
                    department.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    Log.Info($"Successfully inserted department. New ID: {department.Id}");         
                }
            }
        }

        // ─── Read Departments────────────────────────────────────────────────────────────────

        public List<Department> GetAllDepartments()
        {
            List<Department> departmentList = new List<Department>();

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM department";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departmentList.Add(new Department(reader));
                    }
                }
            }
            Log.Debug($"Retrieved {departmentList.Count} department(s) from the database.");
            return departmentList;
        }

        public Department GetDepartmentById(int id)
        {
            if (id <= 0) return null;

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM department WHERE DepartmentId = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new Department(reader);
                    }
                }
            }

            return null;
        }

        public Department GetDepartmentByName(string name)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = $"SELECT {SelectColumns} FROM department WHERE Name = @Name";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new Department(reader);
                    }
                }
            }

            return null;
        }

        // ─── Update Departments──────────────────────────────────────────────────────────────

        public void UpdateDepartment(Department department)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"UPDATE department SET Name = @Name, Description = @Description, UpdatedBy = @UpdatedBy,
                                UpdatedOnUTC = @UpdatedOnUTC, IPAddress = @IPAddress WHERE DepartmentId = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", department.Id);
                    cmd.Parameters.AddWithValue("@Name", department.Name);
                    cmd.Parameters.AddWithValue("@Description", department.Description);
                    cmd.Parameters.AddWithValue("@UpdatedBy", department.UpdatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", department.UpdatedOnUTC);
                    cmd.Parameters.AddWithValue("@IPAddress", department.IPAddress);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ─── Delete Departments───────────────────────────────────────────────────────────────

        public void DeleteDepartment(int id)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = "DELETE FROM department WHERE DepartmentId = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}