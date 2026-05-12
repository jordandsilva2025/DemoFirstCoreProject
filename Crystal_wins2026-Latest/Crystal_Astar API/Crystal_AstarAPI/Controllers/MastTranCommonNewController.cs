using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OracleClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Crystal_AstarAPI.Models;
using Newtonsoft.Json;

namespace Crystal_AstarAPI.Controllers
{
    [Authorize]
    public class MastTranCommonNewController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult MastTranCommonNew(MastTranCommon mastTranCommon)
        {
            try
            {

                string sCnStr = "User ID='" + mastTranCommon.dbuser + "';Password='" + mastTranCommon.dbpassword + "';Data Source='" + mastTranCommon.ser_name + "'";


                OracleConnection cnUser = new OracleConnection(sCnStr);

                cnUser.Open();

                //---------------------------------------------------
                if (!string.IsNullOrEmpty(mastTranCommon.json))
                {
                    // 1. Delete old JSON
                    clsLibrary.UpdateData("DELETE FROM t_json_data", cnUser);
                    cnUser.Open();
                    // 2. Insert new JSON
                    string sql = "INSERT INTO t_json_data (data) VALUES (:large_text)";
                    using (OracleCommand cmd = new OracleCommand(sql, cnUser))
                    {
                        cmd.Parameters.Add(new OracleParameter(":large_text", OracleType.Clob)).Value = mastTranCommon.json;
                        cmd.ExecuteNonQuery();
                    }
                }

                OracleCommand cmdMastTran = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = mastTranCommon.sprocedure
                };
                //cmdMastTran.Parameters.Add("cbjson", OracleType.Clob).Value = mastTranCommon.json;
                cmdMastTran.Parameters.Add("vtrn_flag", OracleType.VarChar).Value = mastTranCommon.trn_flag;
                cmdMastTran.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;



                //OracleParameter jsonParam = new OracleParameter();
                //jsonParam.ParameterName = "cbjson";
                //jsonParam.OracleType = OracleType.Clob;
                //jsonParam.Direction = ParameterDirection.Input;
                //jsonParam.Value = mastTranCommon.json ?? (object)DBNull.Value;
                //jsonParam.Size = mastTranCommon.json?.Length ?? 0;

                //cmdMastTran.Parameters.Add(jsonParam);

                //cmdMastTran.Parameters.Add("vtrn_flag", OracleType.VarChar, 50).Value = mastTranCommon.trn_flag;

                //cmdMastTran.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;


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
