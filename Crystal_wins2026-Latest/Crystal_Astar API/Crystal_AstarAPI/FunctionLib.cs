using System;
using System.Data;
using System.Data.OracleClient;

namespace Crystal_AstarAPI
{
    public class FunctionLib
    {
     
        public static string GetConnectionString(string serFlag)
        {
            string dbSource;

            switch (serFlag.Trim())
            {
                case "A":
                    dbSource = "ASTARAMD";    // Ahmedabad
                    break;
                case "C":
                    dbSource = "ASTARCHE";    // Chennai
                    break;
                case "H":
                    dbSource = "ASTARHYD";    // HYDRABAD
                    break;
                case "T":
                    dbSource = "ASTARHOS";    // HOSUR
                    break;
                case "M":
                    dbSource = "ASTARSER";   // Mumbai  TESTING 
                    break;
                default:
                    throw new Exception("Invalid server flag");
            }

            return "User ID=common;Password=common;Data Source=" + dbSource;
        }

        /// Execute a SQL query and return a DataTable
   
        public static DataTable ExecuteQuery(string sql, OracleConnection conn, params OracleParameter[] parameters)
        {
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }

     
        /// Execute a non-query (INSERT/UPDATE/DELETE)
 
        public static int ExecuteNonQuery(string sql, OracleConnection conn, params OracleParameter[] parameters)
        {
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteNonQuery();
            }
        }
    }
}