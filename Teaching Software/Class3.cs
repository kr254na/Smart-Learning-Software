using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teaching_Software
{
    public class HeyGenResponse
    {
        public Data data { get; set; }
    }

    public class Data
    {
        public string video_id { get; set; }
        public string status { get; set; }
    }

}
