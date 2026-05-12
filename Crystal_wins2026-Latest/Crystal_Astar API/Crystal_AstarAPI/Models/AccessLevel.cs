using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Crystal_AstarAPI.Models
{
    public class AccessLevel
    {
        public string AccessId { get; set; } = "";
        public string menu_no { get; set; } = "";
        public string can_add { get; set; } = "";
        public string can_edit { get; set; } = "";
        public string can_del { get; set; } = "";
        public string can_upload { get; set; } = "";
        public string can_view { get; set; } = "";
        public string trn_flag { get; set; } = "";
        public string ser_flag { get; set; }

    }
}