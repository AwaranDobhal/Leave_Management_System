using Core_Layer;
using Microsoft.Practices.EnterpriseLibrary.Data;
using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class DesignationDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly Database db;

        public DesignationDB()
        {
            db = DatabaseFactory.CreateDatabase("Local");
        }

        private const string SelectColumns = "DesignationId AS Id, Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress";

        // ==================== ADD ====================

        public void AddDesignation(Designation designation)
        {
            string query = "INSERT INTO designation(Name, Description, CreatedBy, UpdatedBy, CreatedOnUTC, UpdatedOnUTC, IPAddress) " +
                            "VALUES(@Name, @Description, @CreatedBy, @UpdatedBy, @CreatedOnUTC, @UpdatedOnUTC, @IPAddress); " +
                            "SELECT LAST_INSERT_ID();";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Name", DbType.String, designation.Name);
            db.AddInParameter(cmd, "@Description", DbType.String, designation.Description);
            db.AddInParameter(cmd, "@CreatedBy", DbType.String, designation.CreatedBy);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, designation.UpdatedBy);
            db.AddInParameter(cmd, "@CreatedOnUTC", DbType.DateTime, designation.CreatedOnUTC);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, designation.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, designation.IPAddress);

            designation.Id = Convert.ToInt32(db.ExecuteScalar(cmd));
        }

        // ==================== READ ====================

        public List<Designation> GetAllDesignations()
        {
            List<Designation> designationList = new List<Designation>();

            string query = $"SELECT {SelectColumns} FROM designation";

            DbCommand cmd = db.GetSqlStringCommand(query);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                while (reader.Read())
                    designationList.Add(new Designation(reader));
            }

            return designationList;
        }

        public Designation GetDesignationByName(string name)
        {
            string query = $"SELECT {SelectColumns} FROM designation WHERE Name = @Name";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Name", DbType.String, name);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                    return new Designation(reader);
            }

            return null;
        }

        public Designation GetDesignationById(int id)
        {
            string query = $"SELECT {SelectColumns} FROM designation WHERE DesignationId = @Id";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                    return new Designation(reader);
            }

            return null;
        }

        // ==================== UPDATE ====================

        public void UpdateDesignation(Designation designation)
        {
            string query = "UPDATE designation SET Name=@Name, Description=@Description, UpdatedBy=@UpdatedBy, UpdatedOnUTC=@UpdatedOnUTC, " +
                             "IPAddress=@IPAddress WHERE DesignationId=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@Id", DbType.Int32, designation.Id);
            db.AddInParameter(cmd, "@Name", DbType.String, designation.Name);
            db.AddInParameter(cmd, "@Description", DbType.String, designation.Description);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, designation.UpdatedBy);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, designation.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, designation.IPAddress ?? (object)DBNull.Value);

            db.ExecuteNonQuery(cmd);
        }

        // ==================== DELETE ====================

        public void DeleteDesignation(int id)
        {
            string query = "DELETE FROM designation WHERE DesignationId=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            db.ExecuteNonQuery(cmd);
        }

        // ==================== CHECK ====================

        public bool IsDesignationExists(string designationName)
        {
            string query = "SELECT COUNT(*) FROM designation WHERE Name = @Name";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Name", DbType.String, designationName);

            return Convert.ToInt32(db.ExecuteScalar(cmd)) > 0;
        }
    }
}