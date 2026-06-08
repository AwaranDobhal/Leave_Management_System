using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Core_Layer.Business_Object
{
    public class ApplyOnDuty
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Duration { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string? DocumentPath { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public string? IPAddress { get; set; }
        public DateTime CreatedOnUTC { get; set; }
        public DateTime UpdatedOnUTC { get; set; }

        public ApplyOnDuty() { }

        public ApplyOnDuty(IDataReader reader)
        {
            Id = Convert.ToInt32(reader["Id"]);
            EmployeeName = reader["EmployeeName"].ToString();
            StartDate = Convert.ToDateTime(reader["StartDate"]);
            EndDate = Convert.ToDateTime(reader["EndDate"]);
            Duration = Convert.ToDecimal(reader["Duration"]);
            Reason = reader["Reason"].ToString();
            Status = reader["Status"].ToString();
            DocumentPath = reader["DocumentPath"] != DBNull.Value ? reader["DocumentPath"].ToString() : null;
            CreatedBy = reader["CreatedBy"] != DBNull.Value ? reader["CreatedBy"].ToString() : null;
            UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? reader["UpdatedBy"].ToString() : null;
            IPAddress = reader["IPAddress"] != DBNull.Value ? reader["IPAddress"].ToString() : null;
            CreatedOnUTC = reader["CreatedOnUTC"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedOnUTC"]) : DateTime.MinValue;
            UpdatedOnUTC = reader["UpdatedOnUTC"] != DBNull.Value ? Convert.ToDateTime(reader["UpdatedOnUTC"]) : DateTime.MinValue;
        }
    }
}