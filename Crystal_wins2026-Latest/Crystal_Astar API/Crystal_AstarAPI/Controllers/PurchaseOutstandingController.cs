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
    public class PurchaseOutstandingController : ApiController
    {

        [HttpPost]
        [Obsolete]
        public IHttpActionResult PurchaseOS(PurchaseOutstanding Purchaseos)
        {
            try
            {
                //OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                string sCnStr = "User ID='" + FunctionLib_oLD.DbUser + "';Password='" + FunctionLib_oLD.DbPass + "';Data Source='" + FunctionLib_oLD.DbServer + "'";
                OracleConnection cnUser = new OracleConnection(sCnStr);
                cnUser.Open();

                OracleCommand cmdPurchaseOS = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_r_purchaseos",
                };

                //cmdPurchaseOS.Parameters.Add("cbjson", OracleType.Clob).Value = Purchaseos.json;
                //cmdPurchaseOS.Parameters.Add("vco_cd", OracleType.VarChar).Value = Purchaseos.co_cd;
                //cmdPurchaseOS.Parameters.Add("vtrn_flag", OracleType.VarChar).Value = Purchaseos.trn_flag;
                //cmdPurchaseOS.Parameters.Add("recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                cmdPurchaseOS.Parameters.Add("in_cocd", OracleType.Char).Value = Purchaseos.co_cd;
                cmdPurchaseOS.Parameters.Add("in_yearcd", OracleType.Char).Value = Purchaseos.year;
                cmdPurchaseOS.Parameters.Add("in_date", OracleType.VarChar).Value = Purchaseos.Dtpicker;
                cmdPurchaseOS.Parameters.Add("in_acgrp", OracleType.Char).Value = Purchaseos.acgroup;
                cmdPurchaseOS.Parameters.Add("in_ptygrp", OracleType.Char).Value = Purchaseos.PtyGroup;
                cmdPurchaseOS.Parameters.Add("in_prty", OracleType.Char).Value = Purchaseos.party;
                cmdPurchaseOS.Parameters.Add("in_rptype", OracleType.VarChar).Value = Purchaseos.rptype;
                cmdPurchaseOS.Parameters.Add("in_Btntype", OracleType.VarChar).Value = Purchaseos.btntype;
                cmdPurchaseOS.Parameters.Add("in_trnflag", OracleType.VarChar).Value = Purchaseos.trn_flag;

                cmdPurchaseOS.Parameters.Add("out_recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drRpt_PurchaseOS = cmdPurchaseOS.ExecuteReader();
                DataTable dtRpt_Purchaseos = new DataTable();

                dtRpt_Purchaseos.Load(drRpt_PurchaseOS);

                cnUser.Close();
                string json = JsonConvert.SerializeObject(dtRpt_Purchaseos);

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
