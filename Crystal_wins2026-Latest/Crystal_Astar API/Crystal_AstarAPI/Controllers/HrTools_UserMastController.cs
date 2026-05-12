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
    public class HrTools_UserMastController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult HrTools_UserMast(HRTools_UserMast HrTools_UserMast)
        {
            try
            {
                OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                cnUser.Open();

                OracleCommand cmdHrPFReg = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_hr_tools_user_mast",
                };
                cmdHrPFReg.Parameters.Add("in_cocd", OracleType.Char).Value = HrTools_UserMast.co_cd;

                cmdHrPFReg.Parameters.Add("in_trnflag", OracleType.Char).Value = HrTools_UserMast.trn_flag;
                cmdHrPFReg.Parameters.Add("out_recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drRpt_HrPFReg = cmdHrPFReg.ExecuteReader();
                DataTable dtRpt_HrPFReg = new DataTable();

                dtRpt_HrPFReg.Load(drRpt_HrPFReg);

                cnUser.Close();
                string json = JsonConvert.SerializeObject(dtRpt_HrPFReg);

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
