using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;
using Microsoft.IdentityModel.Tokens;

namespace Crystal_AstarAPI
{
    public class TokenManager
    {
        public static Object GetToken(string email)
        {
            string key = "MYCOMPANY_SECRETKEY_FOR_AUTHENTICATIONANDAUTHORIZATION";
            var issuer = "http://mysite.com";

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //Create a List of Claims, Keep claims name short    
            var permClaims = new List<Claim>();
            permClaims.Add(new Claim(JwtRegisteredClaimNames.Sub, email));
            permClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            permClaims.Add(new Claim(ClaimTypes.Email, email));
            permClaims.Add(new Claim(ClaimTypes.Name, email));

            var token = new JwtSecurityToken(issuer,
                            issuer,
                            permClaims,
                            expires: DateTime.Now.AddHours(2),
                            signingCredentials: credentials);

            var jwt_token = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt_token;
        }

        public static double GetExpireTime(string tokenString)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadToken(tokenString) as JwtSecurityToken;
            var tokenExpiryDate = ConvertToUnixTimestamp(token.ValidTo);

            return tokenExpiryDate;
        }

        public static double ConvertToUnixTimestamp(DateTime date)
        {
            DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan diff = date.ToUniversalTime() - origin;
            return Math.Floor(diff.TotalSeconds);
        }
    }
}