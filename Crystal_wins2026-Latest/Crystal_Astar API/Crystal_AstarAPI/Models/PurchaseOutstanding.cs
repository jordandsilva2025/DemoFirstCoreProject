using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Crystal_AstarAPI.Models
{
    public class PurchaseOutstanding
    {
        public string co_cd { get; set; } = "";
        public string year { get; set; } = "";
        public string Dtpicker { get; set; } = "";
        public string acgroup { get; set; } = "";
        public string PtyGroup { get; set; } = "";
        public string party { get; set; } = "";
        public string btntype { get; set; } = "";
        public string rptype { get; set; } = "";
        public string trn_flag { get; set; } = "";

        public string json { get; set; }
        public string sprocedure { get; set; }
    }
}