using Data_Layer;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;

namespace Data_Layer
{
    public class I_ConnectionImplementation : I_DatabaseConnection
    {
        private readonly Database db;

        public I_ConnectionImplementation()
        {
            // Uses the DatabaseFactory initialized in Program.cs
            db = DatabaseFactory.CreateDatabase("Local");
        }

        public DbConnection CreateConnection()
        {
            // Returns a brand new connection from Enterprise Library
            return db.CreateConnection();
        }
    }
}