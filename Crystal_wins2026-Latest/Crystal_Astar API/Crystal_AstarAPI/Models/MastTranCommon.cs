using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Crystal_AstarAPI.Models
{
    public class MastTranCommon
    {
        public string trn_flag { get; set; } = "";
        public string json { get; set; }
        public string sprocedure { get; set; }
        public string commuser { get; set; }
        public string commpass { get; set; }
        public string tranuser { get; set; }
        public string tranpass { get; set; }
        public string ser_name { get; set; }
        public string dbuser { get; set; }
        public string dbpassword { get; set; }

        public string ser_flag { get; set; }

        // public string acc_cd { get; set; }
    }
}