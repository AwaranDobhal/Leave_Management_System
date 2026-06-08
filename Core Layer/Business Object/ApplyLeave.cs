using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Core_Layer.Business_Object
{
    public class ApplyLeave : BaseObject
    {
        public int ApplyLeaveId { get; set; }
        public string EmployeeName { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string DocumentPath { get; set; }
        public string IPAddress { get; set; }

        public ApplyLeave() { }

        public ApplyLeave(IDataReader reader) : base(reader)
        {
            ApplyLeaveId = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : default;
            EmployeeName = reader["EmployeeName"] != DBNull.Value ? (string)reader["EmployeeName"] : default;
            LeaveType = reader["LeaveType"] != DBNull.Value ? (string)reader["LeaveType"] : default;
            StartDate = reader["StartDate"] != DBNull.Value ? Convert.ToDateTime(reader["StartDate"]) : default;
            EndDate = reader["EndDate"] != DBNull.Value ? Convert.ToDateTime(reader["EndDate"]) : default;
            Duration = reader["Duration"] != DBNull.Value ? Convert.ToInt32(reader["Duration"]) : default;
            Reason = reader["Reason"] != DBNull.Value ? (string)reader["Reason"] : default;
            Status = reader["Status"] != DBNull.Value ? (string)reader["Status"] : default;
            DocumentPath = reader["DocumentPath"] != DBNull.Value ? (string)reader["DocumentPath"] : default;
            IPAddress = reader["IPAddress"] != DBNull.Value ? reader["IPAddress"].ToString() : default;

        }
    }
}