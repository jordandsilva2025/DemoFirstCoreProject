using Crystal_AstarAPI;
using Crystal_AstarAPI.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace StarHrAPI.Controllers
{
    [Authorize]
    public class HRAccessMastController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult HRAccessMast(AccessMast accessMast)
        {
            try
            {

                //OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                string sCnStr = FunctionLib.GetConnectionString(accessMast.ser_flag);
                OracleConnection cnUser = new OracleConnection(sCnStr);
                cnUser.Open();
                string statusCode = "";

                OracleCommand cmdAcessmast = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_accessmast",

                };
                cmdAcessmast.Parameters.Add("in_access_id", OracleType.Char).Value = accessMast.accessid;
                cmdAcessmast.Parameters.Add("in_access_name", OracleType.VarChar).Value = accessMast.accessname;
                cmdAcessmast.Parameters.Add("in_trn_flag", OracleType.VarChar).Value = accessMast.trn_flag;
                cmdAcessmast.Parameters.Add("out_recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drSysUser = cmdAcessmast.ExecuteReader();
                DataTable dtSysUser = new DataTable();

                dtSysUser.Load(drSysUser);
                cnUser.Close();
                string json = JsonConvert.SerializeObject(dtSysUser);


                var jsonde = JsonConvert.DeserializeObject(json);

                return Ok(jsonde == null ? "[{\"STATUS\":\"" + "-1" + "\"}]" : jsonde);
            }
            catch
            {
                return Ok("[{\"STATUS\":\"" + "-1" + "\"}]");
            }
        }

    }
}
