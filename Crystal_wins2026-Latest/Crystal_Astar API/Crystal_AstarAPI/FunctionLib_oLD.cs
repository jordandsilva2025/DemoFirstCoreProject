using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace Crystal_AstarAPI
{
    public class FunctionLib_oLD
    {
        private static string _dbUser;
        private static string _dbPass;
        private static string _dbServer;
        private static string _dbSource;
        private static string _sConnection;

        private static string _CompanyCode;
        private static string _CompanyName;
        private static string _CompanyPlace;

        public static string DbUser
        {
            get { return _dbUser; }
        }
        public static string DbPass
        {
            get { return _dbPass; }
        }
        public static string DbServer
        {
            get { return _dbServer; }
        }
        public static string CompanyCode
        {
            get { return _CompanyCode; }
        }
        public static string CompanyName
        {
            get { return _CompanyName; }
        }
        public static string CompanyPlace
        {
            get { return _CompanyPlace; }
        }
        public static OracleDataReader ExecuteReader(string commandText, string connectionString)
        {
            //create a command and prepare it for execution
            OracleCommand cmd = new OracleCommand(commandText, new OracleConnection(connectionString));
            cmd.Connection.Open();

            //execute the command & return the results
            return cmd.ExecuteReader();
        }
        public static DataSet ExecuteDataset(string SqlText, string connectionString)
        {
            //create a command and prepare it for execution
            OracleCommand cmd = new OracleCommand();

            cmd.CommandType = CommandType.Text;
            cmd.CommandText = SqlText;

            using (OracleConnection cn = new OracleConnection(connectionString))
            {
                cn.Open();
                cmd.Connection = cn;
                //create the DataAdapter & DataSet
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                return ds;
            }
        }
        public static string GetDataSource(string sDtSrce)
        {
            switch (sDtSrce.Trim())
            {
                case "A":
                    _dbSource = "ASTARAMD";   //"ASTARA";
                    break;
                case "C":
                    _dbSource = "ASTARCHE";   //"ASTARC";
                    break;
                case "T":
                    _dbSource = "ASTARHOS";   //"ASTART";
                    break;
                case "M":
                    _dbSource = "ASTARSER";  //"ASTAR";
                    break;
                default:
                    break;
            }
            _sConnection = "Password=common;User ID=common;Data Source=" + _dbSource;


            _dbUser = "common";
            _dbPass = "common";
            _dbServer = _dbSource;
            return _dbSource;
        }
        public static bool FindCompany()
        {
            string sqlstr = "select co_cd, name, place from company where is_active = 'Y' ";
            OracleDataReader dr = ExecuteReader(sqlstr, _sConnection);
            if (dr.Read())
            {
                _CompanyCode = dr["co_cd"].ToString();
                _CompanyName = dr["name"].ToString();
                _CompanyPlace = dr["place"].ToString();
            }
            dr.Dispose();

            return true;
        }
        public static string SetDataSource()
        {
            string sqlstr = "select * from yearmast where is_active = 'Y' and co_cd = '" + _CompanyCode + "'";
            DataSet ds = FunctionLib_oLD.ExecuteDataset(sqlstr, _sConnection);
            if (ds.Tables[0] != null)
            {
                _dbUser = ds.Tables[0].Rows[0]["datauser"].ToString();
                _dbPass = ds.Tables[0].Rows[0]["userpass"].ToString();
                _dbServer = _dbSource;
            }
            else 
            {
                _dbServer = "";
            }
            return _dbSource;
        }

    }
}