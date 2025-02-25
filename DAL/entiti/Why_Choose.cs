using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class Why_Choose:BaseEntiti
    {
        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string Primary_Address_Ar { get; set; }
        public string Primary_Address_EN { get; set; }

        public string imageName { get; set; }

        public string subtitle_Ar { get; set; }
        public string subtitle_EN { get; set; }

        public string Sub_description_Ar { get; set; }
        public string Sub_description_EN { get; set; }

    }
}
