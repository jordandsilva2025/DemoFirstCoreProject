using Crystal_AstarAPI.Models;
using Microsoft.VisualBasic.ApplicationServices;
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

namespace Crystal_AstarAPI.Controllers
{
    [Authorize]
    public class CommonController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult Common(MastTranCommon mastTranCommon)
        {
            try
            {

                // string sCnStr = "User ID='" + mastTranCommon.dbuser + "';Password='" + mastTranCommon.dbpassword + "';Data Source='" + mastTranCommon.ser_name + "'";
                string sCnStr = FunctionLib.GetConnectionString(mastTranCommon.ser_flag); //Call For Common Controller every time 
                //string sCnStr = "User ID='" + FunctionLib.DbUser + "';Password='" + FunctionLib.DbPass + "';Data Source='" + FunctionLib.DbServer + "'";

                //string macccd = mastTranCommon.acc_cd;
                OracleConnection cnUser = new OracleConnection(sCnStr);
                cnUser.Open();
                OracleCommand cmdMastTran = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = mastTranCommon.sprocedure
                };
                cmdMastTran.Parameters.Add("cbjson", OracleType.Clob).Value = mastTranCommon.json;
                cmdMastTran.Parameters.Add("vtrn_flag", OracleType.VarChar).Value = mastTranCommon.trn_flag;
                cmdMastTran.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drMastTran = cmdMastTran.ExecuteReader();
                DataTable dtMstTran = new DataTable();

                dtMstTran.Load(drMastTran);

                cnUser.Close();

                string json = JsonConvert.SerializeObject(dtMstTran);

                var jsonde = JsonConvert.DeserializeObject(json);

                //return Json(jsonde);

                //return Ok(jsonde == null ? "[{\"STATUS\":\"" + "-1" + "\"}]" : jsonde);
                return Ok(jsonde == null ? "[{\"STATUS\":\"-1\",\"ERR_MSG\":\"\"}]" : jsonde);
            }
            catch (Exception ex)
            {
                //return Ok("[{\"STATUS\":\"" + "-1" + "\"}]");
                                
                string json = "[{\"STATUS\":\"-1\",\"ERR_MSG\":" + JsonConvert.SerializeObject(ex.Message) + "}]";
  
                var jsonde = JsonConvert.DeserializeObject(json);
               
                return Ok(jsonde);

            }
        }
    }
}
