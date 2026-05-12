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
    public class AccessLevelController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult AccessLevel(AccessLevel accessLevel)
        {
            try
            {
               // OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                string sCnStr = FunctionLib.GetConnectionString(accessLevel.ser_flag);
                OracleConnection cnUser = new OracleConnection(sCnStr);
                cnUser.Open();
  
                string statusCode = "";

                OracleCommand cmdAccessLevel = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_accesslevel",

                };
                cmdAccessLevel.Parameters.Add("in_access_id", OracleType.VarChar).Value = accessLevel.AccessId;
                cmdAccessLevel.Parameters.Add("in_menu_no", OracleType.VarChar).Value = accessLevel.menu_no;
                cmdAccessLevel.Parameters.Add("in_can_add", OracleType.VarChar).Value = accessLevel.can_add;
                cmdAccessLevel.Parameters.Add("in_can_edit", OracleType.VarChar).Value = accessLevel.can_edit;
                cmdAccessLevel.Parameters.Add("in_can_del", OracleType.VarChar).Value = accessLevel.can_del;
                cmdAccessLevel.Parameters.Add("in_can_upload", OracleType.VarChar).Value = accessLevel.can_upload;
                cmdAccessLevel.Parameters.Add("in_can_view", OracleType.VarChar).Value = accessLevel.can_view;
                cmdAccessLevel.Parameters.Add("in_trn_flag", OracleType.VarChar).Value = accessLevel.trn_flag;
                cmdAccessLevel.Parameters.Add("out_recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drAcsLvl = cmdAccessLevel.ExecuteReader();
                DataTable dtAcsLvl = new DataTable();

                dtAcsLvl.Load(drAcsLvl);
                cnUser.Close();
                string json = JsonConvert.SerializeObject(dtAcsLvl);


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
