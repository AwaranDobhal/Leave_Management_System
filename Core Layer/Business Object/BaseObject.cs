using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core_Layer.Business_Object
{
    public class BaseObject
    {
        public int Id { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string IPAddress { get; set; }
        public DateTime CreatedOnUTC { get; set; }
        public DateTime UpdatedOnUTC { get; set; }

        public BaseObject() { }
        public BaseObject(MySqlDataReader reader) 
        {
            Id = DBNull.Value != reader["Id"] ? (int)reader["Id"] : default(int);
            CreatedBy = DBNull.Value != reader["CreatedBy"] ? (string)reader["CreatedBy"] : default(string);
            UpdatedBy = DBNull.Value != reader["UpdatedBy"] ? (string)reader["UpdatedBy"] : default(string);
            CreatedOnUTC = DBNull.Value != reader["CreatedOnUTC"] ? (DateTime)reader["CreatedOnUTC"] : default(DateTime);
            UpdatedOnUTC = DBNull.Value != reader["UpdatedOnUTC"] ? (DateTime)reader["UpdatedOnUTC"] : default(DateTime);

        }
    }
}
