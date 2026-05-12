using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Crystal_AstarAPI.Models
{
    public class User
    {
        public string Username { get; set; } = "";
        public string Userid { get; set; } = "";
        public string Password { get; set; } = "";
        public string trn_flag { get; set; } = "";
        public string Email { get; set; }
        public string Devicename { get; set; }

        public string app_flag { get; set; }
        public string ulevel { get; set; }
        public string ccode { get; set; }
        public string commuser { get; set; }
        public string ser_flag { get; set; }

        public string IPAddress { get; set; }
    }
}