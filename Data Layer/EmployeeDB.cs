using Core_Layer;
using Microsoft.Extensions.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using MySql.Data.MySqlClient;
using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class EmployeeDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");

        private readonly Database db;

        public EmployeeDB()
        {
            db = DatabaseFactory.CreateDatabase("Local");
        }

        private const string SelectWithJoin = "SELECT e.Id, e.Name, e.Email, e.Password, e.DateOfBirth, e.Phone, e.Status, e.ProfilePicture," +
                                                "e.DepartmentId, e.CreatedBy, e.UpdatedBy, e.CreatedOnUTC, e.UpdatedOnUTC, e.IPAddress, " +
                                                "d.Name AS DepartmentName, d.Description AS DepartmentDescription FROM employee e LEFT JOIN " +
                                                "department d ON e.DepartmentId = d.DepartmentId";

        // ==================== ADD ====================

        public void AddEmployee(Employee employee)
        {
            string query = "INSERT INTO employee(Name, Email, Password, DateOfBirth, Phone, Status, CreatedBy, UpdatedBy, CreatedOnUTC, " +
                            "UpdatedOnUTC, IPAddress, ProfilePicture, DepartmentId) VALUES(@Name, @Email, @Password, @DateOfBirth, @Phone, " +
                            "@Status, @CreatedBy, @UpdatedBy, @CreatedOnUTC, @UpdatedOnUTC, @IPAddress, @ProfilePicture, @DepartmentId); " +
                            "SELECT LAST_INSERT_ID();";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Name", DbType.String, employee.Name);
            db.AddInParameter(cmd, "@Email", DbType.String, employee.Email);
            db.AddInParameter(cmd, "@Password", DbType.String, employee.Password);
            db.AddInParameter(cmd, "@DateOfBirth", DbType.DateTime, employee.DateOfBirth);
            db.AddInParameter(cmd, "@Phone", DbType.String, employee.Phone);
            db.AddInParameter(cmd, "@Status", DbType.String, employee.Status);
            db.AddInParameter(cmd, "@CreatedBy", DbType.String, employee.CreatedBy);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, employee.UpdatedBy);
            db.AddInParameter(cmd, "@CreatedOnUTC", DbType.DateTime, employee.CreatedOnUTC);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, employee.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, employee.IPAddress);
            db.AddInParameter(cmd, "@ProfilePicture", DbType.String, employee.ProfilePicture);
            db.AddInParameter(cmd, "@DepartmentId", DbType.Int32, employee.DepartmentId);

            employee.Id = Convert.ToInt32(db.ExecuteScalar(cmd));
        }

        // ==================== READ ====================

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employeeList = new List<Employee>();

            DbCommand cmd = db.GetSqlStringCommand(SelectWithJoin);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                while (reader.Read())
                {
                    employeeList.Add(new Employee(reader));
                }
            }

            Log.Debug($"Retrieved {employeeList.Count} employee(s) from the database.");

            return employeeList;
        }

        public Employee GetEmployeeById(int id)
        {
            if (id <= 0)
                return null;

            string query = SelectWithJoin + " WHERE e.Id = @Id";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                {
                    return new Employee(reader);
                }
            }

            return null;
        }

        public Employee GetEmployeeByEmail(string email)
        {
            string query = SelectWithJoin + " WHERE e.Email = @Email";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Email", DbType.String, email);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                {
                    return new Employee(reader);
                }
            }

            return null;
        }

        public Employee GetEmployeeByEmailAndPassword(string email, string password)
        {
            string query = SelectWithJoin + " WHERE e.Email = @Email AND e.Password = @Password";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Email", DbType.String, email);
            db.AddInParameter(cmd, "@Password", DbType.String, password);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                {
                    return new Employee(reader);
                }
            }

            return null;
        }

        // ==================== UPDATE ====================

        public void UpdateEmployee(Employee employee)
        {
            string query = "UPDATE employee SET Name=@Name, Email=@Email, Password=@Password, DateOfBirth=@DateOfBirth, Phone=@Phone, " +
                            "Status=@Status, UpdatedBy=@UpdatedBy, UpdatedOnUTC=@UpdatedOnUTC, IPAddress=@IPAddress, " +
                            "ProfilePicture=@ProfilePicture, DepartmentId=@DepartmentId WHERE Id=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Id", DbType.Int32, employee.Id);
            db.AddInParameter(cmd, "@Name", DbType.String, employee.Name);
            db.AddInParameter(cmd, "@Email", DbType.String, employee.Email);
            db.AddInParameter(cmd, "@Password", DbType.String, employee.Password);
            db.AddInParameter(cmd, "@DateOfBirth", DbType.DateTime, employee.DateOfBirth);
            db.AddInParameter(cmd, "@Phone", DbType.String, employee.Phone);
            db.AddInParameter(cmd, "@Status", DbType.String, employee.Status);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, employee.UpdatedBy);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, employee.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, employee.IPAddress);
            db.AddInParameter(cmd, "@ProfilePicture", DbType.String, employee.ProfilePicture);
            db.AddInParameter(cmd, "@DepartmentId", DbType.Int32, employee.DepartmentId);

            db.ExecuteNonQuery(cmd);
        }

        // ==================== DELETE ====================

        public void DeleteEmployee(int id)
        {
            string query = "DELETE FROM employee WHERE Id=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            db.ExecuteNonQuery(cmd);
        }
    }
}