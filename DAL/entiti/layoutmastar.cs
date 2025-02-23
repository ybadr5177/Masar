using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class layoutmastar:BaseEntiti
    {
        public string Address { get; set; }
        public string Emil { get; set; }   
        public string phoneNamber { get; set; }  
        public string tiktok { get; set; }
        public string insta { get; set; }

        public string snap { get; set; }

        public string linkedin { get; set; }

        public string imageName { get; set; }
        public string WebsitName_AR { get; set; }
        public string WebsitName_EN { get; set;}

        public string lastText_AR { get; set; }
        public string lastText_EN { get; set; }

    }
}
