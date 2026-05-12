using Crystal_AstarAPI.Models;
using System;
using System.Data;
using System.Data.OracleClient;
using System.Net;
using System.Web;
using System.Web.Http;

namespace Crystal_AstarAPI.Controllers
{
    [AllowAnonymous]
    public class AccountController : ApiController
    {
        [HttpPost]
        public IHttpActionResult Login(User user)
        {
            try
            {
               string connStr = FunctionLib.GetConnectionString(user.ser_flag); //ADDED Ashwani New 
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();

                
                    string checkUserSql = @"
                        SELECT userid    FROM sysuser    WHERE TRIM(UPPER(userid)) = TRIM(UPPER(:userid))";

                    OracleCommand cmdCheckUser = new OracleCommand(checkUserSql, conn);
                    cmdCheckUser.Parameters.Add("userid", OracleType.VarChar).Value = user.Userid;

                    var userExists = cmdCheckUser.ExecuteScalar()?.ToString();
                    if (string.IsNullOrEmpty(userExists))
                        return StatusCode(HttpStatusCode.NotFound);

                 
                    string encryptedPassword = clsLibrary.Encrypt(user.Password).Trim();
                    string checkLoginSql = @"
                        SELECT username, userid, can_edit, can_del, can_see, can_see_emp, sys_user, can_print  FROM sysuser  WHERE TRIM(UPPER(userid)) = TRIM(UPPER(:userid))  AND TRIM(password) = :password";

                    OracleCommand cmdLogin = new OracleCommand(checkLoginSql, conn);
                    cmdLogin.Parameters.Add("userid", OracleType.VarChar).Value = user.Userid;
                    cmdLogin.Parameters.Add("password", OracleType.VarChar).Value = encryptedPassword;

                    OracleDataReader reader = cmdLogin.ExecuteReader();
                    DataTable dtLogin = new DataTable();
                    dtLogin.Load(reader);

                    if (dtLogin.Rows.Count == 0)
                        return Unauthorized();
                
                    try
                    {
                        string logSql = "INSERT INTO user_log (userid, ipaddress, log_date) VALUES (:userid,:ipaddress, SYSDATE)";
                        using (OracleCommand cmdLog = new OracleCommand(logSql, conn))
                        {
                            cmdLog.Parameters.Add("userid", OracleType.VarChar).Value = user.Userid;
                            cmdLog.Parameters.Add("ipaddress", OracleType.VarChar).Value = string.IsNullOrEmpty(user.IPAddress) ? "Unknown" : user.IPAddress;
                            cmdLog.ExecuteNonQuery();
                        }
                    }
                    catch (OracleException ex)
                    {
                      
                        if (!ex.Message.Contains("user_log"))
                            throw; // rethrow other errors
                    }

               
                    var token = TokenManager.GetToken(user.Userid);

                    return Ok(new
                    {
                        access_token = token,
                        user_Id = user.Userid,
                        user_name = dtLogin.Rows[0]["username"],
                        can_edit = dtLogin.Rows[0]["can_edit"],
                        can_del = dtLogin.Rows[0]["can_del"],
                        can_see = dtLogin.Rows[0]["can_see"],
                        can_see_emp = dtLogin.Rows[0]["can_see_emp"],
                        sys_user = dtLogin.Rows[0]["sys_user"],
                        can_print = dtLogin.Rows[0]["can_print"],
                        expiration_Time = TokenManager.GetExpireTime(token.ToString())
                    });
                }
            }
            catch (Exception ex)
            {
             
                return InternalServerError(ex);
            }
        }
    }
}