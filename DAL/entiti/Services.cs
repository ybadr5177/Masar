using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class Services :BaseEntiti
    {

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string Address_1_Ar { get; set; }   
        public string Address_2_EN { get; set; }

        public string imageName { get; set; }

        public string Service_Address_Ar { get; set; }
        public string Service_Address_EN { get; set; }

        public string Service_content_Ar { get; set; }
        public string Service_content_EN { get; set; }
    }
}
