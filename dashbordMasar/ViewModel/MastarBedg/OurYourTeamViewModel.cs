using Microsoft.AspNetCore.Http;

namespace dashbordMasar.ViewModel.MastarBedg
{
    public class OurYourTeamViewModel
    {
        public int Id { get; set; }
        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string Address_1_Ar { get; set; }
        public string Address_2_EN { get; set; }

        public string NameOfpepol { get; set; }

        public string Job_title { get; set; }
        public string image { get; set; }
        public IFormFile imageName { get; set; }




        public string fac { get; set; }
        public string insta { get; set; }

        public string twetr { get; set; }

        public string linkedin { get; set; }
    }
}
