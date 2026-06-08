using System;
using MySql.Data.MySqlClient;
using Core_Layer.Business_Object;
using System.Data;

namespace Core_Layer
{
    public partial class Designation : BaseObject
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Designation() { }

        public Designation(IDataReader reader) : base(reader)
        {
            Name = reader["Name"] != DBNull.Value ? (string)reader["Name"] : default;
            Description = reader["Description"] != DBNull.Value ? (string)reader["Description"] : default;
        }
    }
}