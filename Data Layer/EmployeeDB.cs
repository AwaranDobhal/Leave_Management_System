using System;
using System.Collections.Generic;
using Core_Layer;
using MySql.Data.MySqlClient;
using NLog;

namespace Data_Layer
{
    public class EmployeeDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly I_DatabaseConnection dbConnection;

        public EmployeeDB(I_DatabaseConnection dbProvider)
        {
            this.dbConnection = dbProvider;
        }

        //Explicit column aliases instead of e.* to avoid PK collision
        private const string SelectWithJoin = @"SELECT e.Id, e.Name, e.Email, e.Password, e.DateOfBirth, e.Phone, e.Status,
                                                e.ProfilePicture, e.DepartmentId, e.CreatedBy, e.UpdatedBy, e.CreatedOnUTC,
                                                  e.UpdatedOnUTC, e.IPAddress, d.Name AS DepartmentName, d.Description AS
                                                    DepartmentDescription FROM employee e LEFT JOIN department d ON 
                                                     e.DepartmentId = d.DepartmentId";

        

        // ─── Add Employees ──────────────────────────────────────────────────────────────────

        public void AddEmployee(Employee employee)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"INSERT INTO employee(Name, Email, Password, DateOfBirth, Phone, Status,CreatedBy, UpdatedBy,
                                CreatedOnUTC, UpdatedOnUTC,IPAddress, ProfilePicture, DepartmentId) VALUES(@Name, @Email,
                                 @Password, @DateOfBirth, @Phone, @Status, @CreatedBy, @UpdatedBy, @CreatedOnUTC, 
                                    @UpdatedOnUTC, @IPAddress, @ProfilePicture, @DepartmentId); SELECT LAST_INSERT_ID();";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", employee.Id);
                    cmd.Parameters.AddWithValue("@Name", employee.Name);
                    cmd.Parameters.AddWithValue("@Email", employee.Email);
                    cmd.Parameters.AddWithValue("@Password", employee.Password);
                    cmd.Parameters.AddWithValue("@DateOfBirth", employee.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Phone", employee.Phone);
                    cmd.Parameters.AddWithValue("@Status", employee.Status);
                    cmd.Parameters.AddWithValue("@CreatedBy", employee.CreatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedBy", employee.UpdatedBy);
                    cmd.Parameters.AddWithValue("@CreatedOnUTC", employee.CreatedOnUTC);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", employee.UpdatedOnUTC);
                    cmd.Parameters.AddWithValue("@IPAddress", employee.IPAddress);
                    cmd.Parameters.AddWithValue("@ProfilePicture", employee.ProfilePicture);
                    cmd.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                    employee.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }





        // ─── Read Employees ─────────────────────────────────────────────────────────────────

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employeeList = new List<Employee>();

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(SelectWithJoin, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        employeeList.Add(new Employee(reader));
                }
            }

            Log.Debug($"Retrieved {employeeList.Count} employee(s) from the database.");
            return employeeList;
        }

        public Employee GetEmployeeById(int id)
        {
            if (id <= 0) return null;

            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = SelectWithJoin + " WHERE e.Id = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new Employee(reader);
                    }
                }
            }

            return null;
        }

        public Employee GetEmployeeByEmail(string email)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = SelectWithJoin + " WHERE e.Email = @Email";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new Employee(reader);
                    }
                }
            }

            return null;
        }

        public Employee GetEmployeeByEmailAndPassword(string email, string password)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = SelectWithJoin + " WHERE e.Email = @Email AND e.Password = @Password";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new Employee(reader);
                    }
                }
            }

            return null;
        }






        // ─── Update Employees ────────────────────────────────────────────────────────────────

        public void UpdateEmployee(Employee employee)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = @"UPDATE employee SET Name = @Name, Email = @Email, Password = @Password, 
                                DateOfBirth = @DateOfBirth, Phone = @Phone, Status = @Status, UpdatedBy = @UpdatedBy, 
                                 UpdatedOnUTC = @UpdatedOnUTC, IPAddress = @IPAddress, ProfilePicture = @ProfilePicture, 
                                  DepartmentId = @DepartmentId WHERE Id = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", employee.Id);
                    cmd.Parameters.AddWithValue("@Name", employee.Name);
                    cmd.Parameters.AddWithValue("@Email", employee.Email);
                    cmd.Parameters.AddWithValue("@Password", employee.Password);
                    cmd.Parameters.AddWithValue("@DateOfBirth", employee.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Phone", employee.Phone);
                    cmd.Parameters.AddWithValue("@Status", employee.Status);
                    cmd.Parameters.AddWithValue("@CreatedBy", employee.CreatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedBy", employee.UpdatedBy);
                    cmd.Parameters.AddWithValue("@CreatedOnUTC", employee.CreatedOnUTC);
                    cmd.Parameters.AddWithValue("@UpdatedOnUTC", employee.UpdatedOnUTC);
                    cmd.Parameters.AddWithValue("@IPAddress", employee.IPAddress);
                    cmd.Parameters.AddWithValue("@ProfilePicture", employee.ProfilePicture);
                    cmd.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }







        // ─── Delete Employees ────────────────────────────────────────────────────────────────

        public void DeleteEmployee(int id)
        {
            using (MySqlConnection conn = this.dbConnection.CreateConnection())
            {
                conn.Open();
                string query = "DELETE FROM employee WHERE Id = @Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}