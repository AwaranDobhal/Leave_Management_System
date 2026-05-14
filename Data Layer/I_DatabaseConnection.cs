//1.The Contract: I_DatabaseConnection.cs
//This is an Interface. It acts as a strict contract that simply states: string v = "Any class that implements me must have a method"
//    +" called CreateConnection() that returns a MySqlConnection.";

//Role: It hides the implementation details from the rest of the application. The application doesn't need to know 
//    how the connection is made, only that it can get one.
 

using Data_Layer;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data_Layer
{
    public interface I_DatabaseConnection
    {
        MySqlConnection CreateConnection();
    }
}
