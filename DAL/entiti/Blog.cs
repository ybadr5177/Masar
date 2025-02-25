using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class Blog:BaseEntiti
    {

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }
        public string imageName { get; set; }

        public string content_Ar { get; set; }
        public string content_EN { get; set; }
    }
}
