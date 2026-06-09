using Core_Layer;
using Core_Layer.Business_Object;
using Microsoft.Practices.EnterpriseLibrary.Data;
using NLog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class LeaveCategoryDB
    {
        public static Logger Log = LogManager.GetLogger("Data Layer");
        private readonly Database db;

        public LeaveCategoryDB()
        {
            db = DatabaseFactory.CreateDatabase("Local");
        }

        private const string SelectColumns = "LeaveCategoryId AS Id, Title, Description, IsDocumentRequired, CreatedBy, UpdatedBy, CreatedOnUTC," +
                                              "UpdatedOnUTC, IPAddress";

        // ==================== ADD ====================

        public void AddLeaveCategory(LeaveCategory category)
        {
            try
            {
                string query = "INSERT INTO leave_category(Title, Description, IsDocumentRequired, CreatedBy, UpdatedBy, CreatedOnUTC," +
                                "UpdatedOnUTC, IPAddress) VALUES(@Title, @Description, @IsDocumentRequired, @CreatedBy, @UpdatedBy, " +
                                "@CreatedOnUTC, @UpdatedOnUTC, @IPAddress); SELECT LAST_INSERT_ID();";

                DbCommand cmd = db.GetSqlStringCommand(query);

                db.AddInParameter(cmd, "@Title", DbType.String, category.Title);
                db.AddInParameter(cmd, "@Description", DbType.String, category.Description ?? (object)DBNull.Value);
                db.AddInParameter(cmd, "@IsDocumentRequired", DbType.Boolean, category.IsDocumentRequired);
                db.AddInParameter(cmd, "@CreatedBy", DbType.String, category.CreatedBy ?? "System");
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, category.UpdatedBy ?? "System");
                db.AddInParameter(cmd, "@CreatedOnUTC", DbType.DateTime, category.CreatedOnUTC);
                db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, category.UpdatedOnUTC);
                db.AddInParameter(cmd, "@IPAddress", DbType.String, category.IPAddress ?? "127.0.0.1");

                category.Id = Convert.ToInt32(db.ExecuteScalar(cmd));
                Log.Info($"Added new leave category: {category.Title} (ID: {category.Id})");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DATABASE ERROR: " + ex.Message);
                throw;
            }
        }

        // ==================== READ ====================

        public List<LeaveCategory> GetAllLeaveCategories()
        {
            List<LeaveCategory> categoryList = new List<LeaveCategory>();

            string query = $"SELECT {SelectColumns} FROM leave_category";

            DbCommand cmd = db.GetSqlStringCommand(query);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                while (reader.Read())
                    categoryList.Add(new LeaveCategory(reader));
            }

            Log.Debug($"Retrieved {categoryList.Count} leave category(s).");
            return categoryList;
        }

        public LeaveCategory GetLeaveCategoryById(int id)
        {
            if (id <= 0) return null;

            string query = $"SELECT {SelectColumns} FROM leave_category WHERE LeaveCategoryId = @Id";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                    return new LeaveCategory(reader);
            }

            return null;
        }

        // ==================== UPDATE ====================

        public void UpdateLeaveCategory(LeaveCategory category)
        {
            string query = "UPDATE leave_category SET Title=@Title, Description=@Description, IsDocumentRequired=@IsDocumentRequired, " +
                            "UpdatedBy=@UpdatedBy, UpdatedOnUTC=@UpdatedOnUTC, IPAddress=@IPAddress WHERE LeaveCategoryId=@LeaveCategoryId";

            DbCommand cmd = db.GetSqlStringCommand(query);

            db.AddInParameter(cmd, "@LeaveCategoryId", DbType.Int32, category.Id);
            db.AddInParameter(cmd, "@Title", DbType.String, category.Title);
            db.AddInParameter(cmd, "@Description", DbType.String, category.Description ?? (object)DBNull.Value);
            db.AddInParameter(cmd, "@IsDocumentRequired", DbType.Boolean, category.IsDocumentRequired);
            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, category.UpdatedBy);
            db.AddInParameter(cmd, "@UpdatedOnUTC", DbType.DateTime, category.UpdatedOnUTC);
            db.AddInParameter(cmd, "@IPAddress", DbType.String, category.IPAddress);

            db.ExecuteNonQuery(cmd);
        }

        // ==================== DELETE ====================

        public void DeleteLeaveCategory(int id)
        {
            string query = "DELETE FROM leave_category WHERE LeaveCategoryId=@Id";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);

            db.ExecuteNonQuery(cmd);
        }

        // ==================== CHECK ====================

        public LeaveCategory GetLeaveCategoryByName(string categoryName)
        {
            string query = "SELECT * FROM leave_category WHERE Title = @Title";

            DbCommand cmd = db.GetSqlStringCommand(query);
            db.AddInParameter(cmd, "@Title", DbType.String, categoryName);

            using (IDataReader reader = db.ExecuteReader(cmd))
            {
                if (reader.Read())
                {
                    return new LeaveCategory
                    {
                        Id = Convert.ToInt32(reader["LeaveCategoryId"]),
                        Title = reader["Title"].ToString(),
                    };
                }
            }
            return null;
        }
    }
}