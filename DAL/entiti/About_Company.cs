using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class About_Company:BaseEntiti
    {
        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string description_Ar { get; set; }
        public string description_EN { get; set; }

        public string imageName_1 { get; set; }
        public string imageName_2 { get; set; }

        public string logo { get; set; }
        public string Logo_title_EN { get; set; }
        public string Logo_title_Ar { get; set; }


        public string Security_EN_1 { get; set; }
        public string Security_Ar_1 { get; set; }
        public string Security_EN_2 { get; set; }
        public string Security_Ar_2 { get; set; }
        public string Security_EN_3 { get; set; }
        public string Security_Ar_3 { get; set; }

    }
}
