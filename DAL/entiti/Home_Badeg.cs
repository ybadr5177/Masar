using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class Home_Badeg:BaseEntiti
    {
        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }
        public string subject_Ar { get; set; }    
        public string subject_En { get; set; }

        public string EndText_Ar { get; set; }
        public string EndText_EN { get; set; }

        public string Video { get; set; }

    }
}
