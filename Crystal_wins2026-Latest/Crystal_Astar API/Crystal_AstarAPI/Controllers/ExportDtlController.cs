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

namespace Crystal_AstarAPI.Controllers
{
    [Authorize]
    public class ExportDtlController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult ExportDtl(ExportDtl exportDtl)
        {
            string sCnStr = "User ID='commtran';Password='commtran';Data Source='asianstar'";
            //OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["conn"].ConnectionString);
            OracleConnection cnUser = new OracleConnection(sCnStr);
            cnUser.Open();
            bool bIsError = false;
            using (OracleTransaction oracleTran = cnUser.BeginTransaction())
            {
                try
                {
                    object jsonde = null;

                    if (ProcessMasterData(exportDtl, cnUser, oracleTran, out jsonde) != "0")
                    {
                        bIsError = true;
                    }

                    if (bIsError == true)
                    {
                        oracleTran.Rollback();

                        return BadRequest();
                    }
                    else
                    {
                        if (exportDtl.TrnFlag == "V" || exportDtl.TrnFlag == "VP")
                        {
                            return Ok(jsonde);
                        }
                        else
                        {
                            oracleTran.Commit();
                            return Ok();
                        }
                    }
                }
                finally
                {
                    cnUser.Close();
                }
            }
        }


        [Obsolete]
        public static string ProcessMasterData(ExportDtl exportDtl, OracleConnection connection, OracleTransaction transaction, out object jsonString)
        {
            try
            {
                string statusCode = "";

                OracleCommand cmdExportDtl = new OracleCommand()
                {
                    Connection = connection,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_test_exl",
                    Transaction = transaction
                };

                cmdExportDtl.Parameters.Add("in_exp_doc_no", OracleType.Char).Value = exportDtl.ExpNo;
                cmdExportDtl.Parameters.Add("in_batch_no", OracleType.Char).Value = exportDtl.BatchNo;
                cmdExportDtl.Parameters.Add("in_design_cd", OracleType.Char).Value = exportDtl.DesignNo;
                cmdExportDtl.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drExportDtl = cmdExportDtl.ExecuteReader();
                DataTable dtExportDtl = new DataTable();

                dtExportDtl.Load(drExportDtl);

                string json = JsonConvert.SerializeObject(dtExportDtl);

                jsonString = JsonConvert.DeserializeObject(json);

                DataTable dtResultMsg = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));

                statusCode = dtResultMsg.Rows[0].Field<string>("status").ToString();

                return statusCode;
            }
            catch
            {
                jsonString = null;
                return "-1";
            }
        }
    }
}
