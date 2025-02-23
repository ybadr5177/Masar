using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class Blog_Details : BaseEntiti
    {
        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string description_Ar { get; set; }
        public string description_EN { get; set; }

        public string Address_Ar_1 { get; set; }
        public string Address_EN_1 { get; set; }
        public string imageName { get; set; }
        public string Video { get; set; }
    }
}
