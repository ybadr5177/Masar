using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class What_We_Ofer:BaseEntiti
    {
        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string Address_1_Ar { get; set; }
        public string Address_2_EN { get; set; }

        public string imageName { get; set; }
        public string logo { get; set; }

        public string content_Ar { get; set; }
        public string content_EN { get; set; }
    }
}
