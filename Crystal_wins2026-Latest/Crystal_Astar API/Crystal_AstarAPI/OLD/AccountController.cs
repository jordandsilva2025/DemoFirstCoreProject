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

namespace Crystal_AstarAPI.Controllers
{
    public class AccountController : ApiController
    {
        [HttpPost]
        [AllowAnonymous]
        [Obsolete]
        public IHttpActionResult Login(User user)
        {
            FunctionLib_oLD.GetDataSource(user.ser_flag);
            FunctionLib_oLD.FindCompany();
            FunctionLib_oLD.SetDataSource();

            var strQuery = "select userid from sysuser where userid = '" + user.Userid + "'";

            //OracleConnection cnLogin = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
            string sCnStr = "User ID='" + FunctionLib_oLD.DbUser + "';Password='" + FunctionLib_oLD.DbPass + "';Data Source='" + FunctionLib_oLD.DbServer + "'";
            OracleConnection cnLogin = new OracleConnection(sCnStr);

            string strResult = clsLibrary.get_first_value(strQuery, cnLogin);

            if (strResult == "")
            {
                return StatusCode(HttpStatusCode.NotFound);
            }
            else
            {//ulevel,

                var sCheckQry = "select username, userid, can_edit, can_del, can_see, can_see_emp, sys_user, can_print from sysuser where userid = '" + user.Userid + "' and PASSWORD = '" + clsLibrary.Encrypt(user.Password) + "'";
                //OracleConnection dbConnCheck = new OracleConnection(ConfigurationManager.ConnectionStrings["all"].ConnectionString);
                OracleConnection dbConnCheck = new OracleConnection(sCnStr);
                dbConnCheck.Open();
                OracleCommand chkCommand = new OracleCommand(sCheckQry, dbConnCheck);
                OracleDataReader chkDataReader = chkCommand.ExecuteReader();
                DataTable chkResult = new DataTable();
                chkResult.Load(chkDataReader);
                dbConnCheck.Close();

                if (chkResult.Rows.Count == 0)
                {
                    return Unauthorized();
                }
                else
                {
                    clsLibrary.UpdateData("insert into user_log (userid, log_date)  values ('" + user.Userid + "', sysdate)", dbConnCheck);

                    //var token = TokenManager.GetToken(user.Userid);
                    var token = TokenManager.GetToken(user.Userid);

                    return Ok(new
                    {
                        access_token = token,
                        user_Id = user.Userid,
                        user_name = chkResult.Rows[0]["username"],
                        //ulevel = chkResult.Rows[0]["ulevel"],
                        //usertype = chkResult.Rows[0]["usertype"],
                        can_edit = chkResult.Rows[0]["can_edit"],
                        can_del = chkResult.Rows[0]["can_del"],
                        can_see = chkResult.Rows[0]["can_see"],
                        can_see_emp = chkResult.Rows[0]["can_see_emp"],
                        sys_user = chkResult.Rows[0]["sys_user"],
                        can_print = chkResult.Rows[0]["can_print"],
                        //loan_status = chkResult.Rows[0]["loan_status"],
                        expiration_Time = TokenManager.GetExpireTime(token.ToString()),
                    });
                }
            }
        }
    }
}
