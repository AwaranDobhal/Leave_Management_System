//2.The Provider: I_ConnectionImplementation.cs
//This is the Concrete Implementation of the interface.

//Role: It knows exactly how to connect to the database.

//Working: When this class is instantiated, it injects IConfiguration to read the "Local" connection string securely 
//from your app settings (like appsettings.json). When its CreateConnection() method is called, it uses that 
//specific string to generate and hand over a brand new MySQL connection.



using Data_Layer;
using MySqlX.XDevAPI;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data_Layer
{
    public class I_ConnectionImplementation : I_DatabaseConnection
    {
        private readonly string connStr;

        public I_ConnectionImplementation(IConfiguration configuration)
        {
            this.connStr = configuration.GetConnectionString("Local");
        }

        public MySqlConnection CreateConnection()
        {
            // Returns a brand new connection using the stored string
            return new MySqlConnection(this.connStr);
        }
    }
}
