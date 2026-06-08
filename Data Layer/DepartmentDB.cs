using Core_Layer;
using Microsoft.Practices.EnterpriseLibrary.Data;
using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class DepartmentDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly Database db;

        public DepartmentDB()
        {
            db = DatabaseFactory.CreateDatabase("Local");
        }

        private const string SelectColumns = "DepartmentId AS Id, Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress";

        // ==================== ADD ====================

        public void AddDepartment(Department department)
        {
            string query = "INSERT INTO department(Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress) " +
                            "VALUES(@Name, @Description, @CreatedBy, @UpdatedBy, @CreatedOnUTC, @UpdatedOnUTC, @IPAddress); " +
                            "SELECT LAST_INSERT_ID();";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Name", DbType.String, department.Name);
            db.AddInParameter(cmd, "@Description", DbType.String, department.Description);
            db.AddInParameter(cmd, "@CreatedBy", DbType.String, department.CreatedBy);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, department.UpdatedBy);
            db.AddInParameter(cmd, "@CreatedOnUTC", DbType.DateTime, department.CreatedOnUTC);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, department.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, department.IPAddress);

            department.Id = Convert.ToInt32(db.ExecuteScalar(cmd));
            Log.Info($"Successfully inserted department. New ID: {department.Id}");
        }

        // ==================== READ ====================

        public List<Department> GetAllDepartments()
        {
            List<Department> departmentList = new List<Department>();

            string query = $"SELECT {SelectColumns} FROM department";

            DbCommand cmd = db.GetSqlStringCommand(query);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                while (reader.Read())
                    departmentList.Add(new Department(reader));
            }

            Log.Debug($"Retrieved {departmentList.Count} department(s) from the database.");
            return departmentList;
        }

        public Department GetDepartmentById(int id)
        {
            if (id <= 0) return null;

            string query = $"SELECT {SelectColumns} FROM department WHERE DepartmentId = @Id";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                    return new Department(reader);
            }

            return null;
        }

        public Department GetDepartmentByName(string name)
        {
            string query = $"SELECT {SelectColumns} FROM department WHERE Name = @Name";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Name", DbType.String, name);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                    return new Department(reader);
            }

            return null;
        }

        // ==================== UPDATE ====================

        public void UpdateDepartment(Department department)
        {
            string query = "UPDATE department SET Name=@Name, Description=@Description, UpdatedBy=@UpdatedBy, UpdatedOnUTC=@UpdatedOnUTC, " +
                            "IPAddress=@IPAddress WHERE DepartmentId=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Id", DbType.Int32, department.Id);
            db.AddInParameter(cmd, "@Name", DbType.String, department.Name);
            db.AddInParameter(cmd, "@Description", DbType.String, department.Description);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, department.UpdatedBy);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, department.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, department.IPAddress);

            db.ExecuteNonQuery(cmd);
        }

        // ==================== DELETE ====================

        public void DeleteDepartment(int id)
        {
            string query = "DELETE FROM department WHERE DepartmentId=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            db.ExecuteNonQuery(cmd);
        }
    }
}