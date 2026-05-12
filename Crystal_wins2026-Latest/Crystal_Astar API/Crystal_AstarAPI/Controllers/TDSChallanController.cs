using Crystal_AstarAPI;
using Crystal_AstarAPI.Models;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.Net.Http;
using System.Web.Http;

namespace Crystal_AstarAPI.Controllers
{
    [Authorize]
    public class TDSChallanController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult TDSChallan(MastTranCommon MastTranCommon)
                {
            try
            {
                
                string sCnStr = "User ID='" + MastTranCommon.dbuser + "';Password='" + MastTranCommon.dbpassword + "';Data Source='" + MastTranCommon.ser_name + "'";
                using (OracleConnection cnUser = new OracleConnection(sCnStr))
                {
                    cnUser.Open();

                    //---------------------------------------------------
                    // INSERT JSON INTO t_json_data
                    //---------------------------------------------------
                    if (!string.IsNullOrEmpty(MastTranCommon.json))
                    {
                        // 1. Delete old JSON
                        clsLibrary.UpdateData("DELETE FROM t_json_data", cnUser);
                        cnUser.Open();
                        // 2. Insert new JSON
                        string sql = "INSERT INTO t_json_data (data) VALUES (:large_text)";
                        using (OracleCommand cmd = new OracleCommand(sql, cnUser))
                        {
                            cmd.Parameters.Add(new OracleParameter(":large_text", OracleType.Clob)).Value = MastTranCommon.json;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    //---------------------------------------------------
                    // EXECUTE STORED PROCEDURE
                    //---------------------------------------------------
                    OracleCommand cmdInvReq = new OracleCommand()
                    {
                        Connection = cnUser,
                        CommandType = CommandType.StoredProcedure,
                        CommandText = "sp_t_tds_challan"
                    };

                    cmdInvReq.Parameters.Add("vtrn_flag", OracleType.VarChar).Value = MastTranCommon.trn_flag;
                    cmdInvReq.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                    OracleDataReader drInvReq = cmdInvReq.ExecuteReader();
                    DataTable dtInvReq = new DataTable();
                    dtInvReq.Load(drInvReq);

                    //---------------------------------------------------
                    // RETURN RESULT
                    //---------------------------------------------------
                    string json = JsonConvert.SerializeObject(dtInvReq);
                    var jsonde = JsonConvert.DeserializeObject(json);

                    // Always return only ONE result
                    return Ok(jsonde == null ? "[{\"STATUS\":\"-1\"}]" : jsonde);
                }
            }
            catch (Exception ex)
            {
                // Return clean error
                return Ok("[{\"STATUS\":\"-1\",\"ERROR\":\"" + ex.Message.Replace("\"", "'") + "\"}]");
            }
        }
    }
}
