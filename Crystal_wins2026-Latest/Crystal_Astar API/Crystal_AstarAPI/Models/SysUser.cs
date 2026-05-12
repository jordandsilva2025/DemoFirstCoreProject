using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Crystal_AstarAPI.Models
{
    public class SysUser
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public int ULevel { get; set; }
        public string UserType { get; set; }
        public string Co_Cd { get; set; }
        public string trn_flag { get; set; }
        public string ser_flag { get; set; }

    }
}