using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OracleClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Newtonsoft.Json;
using Crystal_AstarAPI.Models;

namespace Crystal_AstarAPI.Controllers
{
    [Authorize]
    public class UserTranController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult UserTran(User user)
        {
            //OracleConnection cnAll = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);

            string sCnStr = FunctionLib.GetConnectionString(user.ser_flag); //Added By Ashwani 
           // string sCnStr = "User ID='" + FunctionLib.DbUser + "';Password='" + FunctionLib.DbPass + "';Data Source='" + FunctionLib.DbServer + "'";
            OracleConnection cnAll = new OracleConnection(sCnStr);
            cnAll.Open();

            using (OracleTransaction oracleTran = cnAll.BeginTransaction())
            {
                try
                {
                    object jsonde = null;
                    

                    if (ProcessData(user, cnAll, oracleTran, out jsonde) != "0")
                    {
                        oracleTran.Rollback();
                        return BadRequest();
                    }
                    else
                    {
                        if (user.trn_flag == "C" || user.trn_flag == "Y" || user.trn_flag == "R")
                        {
                            return Ok(jsonde);
                        }
                        else
                        {
                            oracleTran.Commit();
                            return Ok(jsonde);
                        }
                    }
                }
                finally
                {
                    cnAll.Close();
                }
            }

        }

        [Obsolete]
        public static string ProcessData(User user, OracleConnection connection, OracleTransaction transaction, out object jsonString)
        {
            try
            {
                OracleCommand cmdUser = new OracleCommand()
                {
                    Connection = connection,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_mast_user",
                    Transaction = transaction
                };
                cmdUser.Parameters.Add("vuserid", OracleType.VarChar).Value = user.app_flag == "D" ? user?.Userid ?? "" : user?.Email ?? "";
                cmdUser.Parameters.Add("vpwd", OracleType.VarChar).Value = user.app_flag == "D" ? user.Password?.Trim() ?? "" : clsLibrary.Encrypt(user.Password).Trim();// clsLibrary.Encrypt(user.Password).Trim();
                cmdUser.Parameters.Add("vulevel", OracleType.VarChar).Value = user?.ulevel ?? "";
                cmdUser.Parameters.Add("cco_cd", OracleType.VarChar).Value = user?.ccode ?? "";
                cmdUser.Parameters.Add("vcommuser", OracleType.VarChar).Value = user?.commuser ?? "";
                cmdUser.Parameters.Add("capp_flag", OracleType.Char).Value = user?.app_flag ?? "";
                cmdUser.Parameters.Add("ctrn_flag", OracleType.Char).Value = user?.trn_flag ?? "";
                cmdUser.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drUser = cmdUser.ExecuteReader();
                DataTable dtUser = new DataTable();

                dtUser.Load(drUser);

                string json = JsonConvert.SerializeObject(dtUser);

                jsonString = JsonConvert.DeserializeObject(json);

                DataTable dtResultMsg = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));

                return dtResultMsg.Rows[0].Field<string>("status").ToString();
            }
            catch
            {
                jsonString = null;
                return "-1";
            }
        }
    }
}
