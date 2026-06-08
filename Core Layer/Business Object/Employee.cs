using System;
using MySql.Data.MySqlClient;
using Core_Layer.Business_Object;
using System.Data;

namespace Core_Layer
{
    public partial class Employee : BaseObject
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
        public string ProfilePicture { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentDescription { get; set; }
        public Employee() { }
        public Employee(IDataReader reader) : base(reader)
        {
            Name = reader["Name"] != DBNull.Value ? (string)reader["Name"] : default;
            Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : default;
            Phone = reader["Phone"] != DBNull.Value ? (string)reader["Phone"] : default;
            Status = reader["Status"] != DBNull.Value ? (string)reader["Status"] : default;
            ProfilePicture = reader["ProfilePicture"] != DBNull.Value ? (string)reader["ProfilePicture"] : default;
            DateOfBirth = reader["DateOfBirth"] != DBNull.Value ? (DateTime)reader["DateOfBirth"] : default;
            Password = reader["Password"] != DBNull.Value ? (string)reader["Password"] : default;
            DepartmentId = reader["DepartmentId"] != DBNull.Value ? Convert.ToInt32(reader["DepartmentId"]) : default;
            DepartmentName = reader["DepartmentName"] != DBNull.Value ? (string)reader["DepartmentName"] : default;
            DepartmentDescription = reader["DepartmentDescription"] != DBNull.Value ? (string)reader["DepartmentDescription"] : default;
        }
    }
}



