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
    public class HRSysUserController : ApiController
    {
        [HttpPost]
        [Obsolete]
        public IHttpActionResult HRSysUser(SysUser sysUser)
        {
            try
            {
                //  OracleConnection cnUser = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                string sCnStr = FunctionLib.GetConnectionString(sysUser.ser_flag);
                OracleConnection cnUser = new OracleConnection(sCnStr);
                cnUser.Open();
                string statusCode = "";

                OracleCommand cmdSysUser = new OracleCommand()
                {
                    Connection = cnUser,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = "sp_sysuser",

                };
                cmdSysUser.Parameters.Add("in_userid", OracleType.VarChar).Value = sysUser.UserId;
                cmdSysUser.Parameters.Add("in_username", OracleType.VarChar).Value = sysUser.UserName;
                cmdSysUser.Parameters.Add("in_password", OracleType.VarChar).Value = sysUser.Password;
                cmdSysUser.Parameters.Add("in_ulevel", OracleType.Int32).Value = sysUser.ULevel;
                cmdSysUser.Parameters.Add("in_usertype", OracleType.VarChar).Value = sysUser.UserType;
                cmdSysUser.Parameters.Add("in_co_cd", OracleType.VarChar).Value = sysUser.Co_Cd;
                cmdSysUser.Parameters.Add("in_trn_flag", OracleType.Char).Value = sysUser.trn_flag;
                cmdSysUser.Parameters.Add("out_recset", OracleType.Cursor).Direction = ParameterDirection.Output;

                OracleDataReader drSysUser = cmdSysUser.ExecuteReader();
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
