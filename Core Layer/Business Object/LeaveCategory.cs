using System;
using MySql.Data.MySqlClient;
using Core_Layer.Business_Object;
using System.Data;

namespace Core_Layer
{
    public partial class LeaveCategory : BaseObject
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDocumentRequired { get; set; }
        public int LeaveCategoryId { get; set; }
        public string IPAddress { get; set; }

        public LeaveCategory() { }
        public LeaveCategory(IDataReader reader) : base(reader)
        {
            LeaveCategoryId = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : default;
            Title = reader["Title"] != DBNull.Value ? (string)reader["Title"] : default;
            Description = reader["Description"] != DBNull.Value ? (string)reader["Description"] : default;
            IsDocumentRequired = reader["IsDocumentRequired"] != DBNull.Value && Convert.ToBoolean(reader["IsDocumentRequired"]);
            IPAddress = reader["IPAddress"] != DBNull.Value ? reader["IPAddress"].ToString() : default;
        }
    }
}