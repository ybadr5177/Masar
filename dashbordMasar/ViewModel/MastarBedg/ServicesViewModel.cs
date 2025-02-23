using Microsoft.AspNetCore.Http;

namespace dashbordMasar.ViewModel.MastarBedg
{
    public class ServicesViewModel
    {
        public int Id { get; set; }

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string Address_1_Ar { get; set; }
        public string Address_2_EN { get; set; }

        public string imageName { get; set; }
        public IFormFile imageNames { get; set; }

        public string Service_Address_Ar { get; set; }
        public string Service_Address_EN { get; set; }

        public string Service_content_Ar { get; set; }
        public string Service_content_EN { get; set; }
    }
}
