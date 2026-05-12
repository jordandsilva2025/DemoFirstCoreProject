using Newtonsoft.Json;
using Crystal_AstarAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OracleClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Crystal_AstarAPI.Controllers
{
    [Authorize]
    public class APIDetailController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult APIDetail(APIDetail aPIDetail)
        {
            try
            {
                //OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                string sCnStr = "User ID='" + FunctionLib_oLD.DbUser + "';Password='" + FunctionLib_oLD.DbPass + "';Data Source='" + FunctionLib_oLD.DbServer + "'";
                OracleConnection cnUser = new OracleConnection(sCnStr);
                cnUser.Open();

                OracleCommand cmdAPIDet = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_api_detail"
                };
                cmdAPIDet.Parameters.Add("vcommuser", OracleType.VarChar).Value = aPIDetail.commuser;
                cmdAPIDet.Parameters.Add("vtrn_flag", OracleType.VarChar).Value = aPIDetail.trn_flag;
                cmdAPIDet.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drAPIDet = cmdAPIDet.ExecuteReader();
                DataTable dtAPIDet = new DataTable();

                dtAPIDet.Load(drAPIDet);

                cnUser.Close();

                string json = JsonConvert.SerializeObject(dtAPIDet);

                var jsonde = JsonConvert.DeserializeObject(json);

                //return Json(jsonde);

                return Ok(jsonde == null ? "[{\"STATUS\":\"" + "-1" + "\"}]" : jsonde);
            }
            catch
            {
                return Ok("[{\"STATUS\":\"" + "-1" + "\"}]");
            }
        }
    }
}
