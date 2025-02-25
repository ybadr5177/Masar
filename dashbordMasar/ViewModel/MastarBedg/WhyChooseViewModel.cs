using Microsoft.AspNetCore.Http;

namespace dashbordMasar.ViewModel.MastarBedg
{
    public class WhyChooseViewModel
    {
        public int Id { get; set; }

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string Primary_Address_Ar { get; set; }
        public string Primary_Address_EN { get; set; }

        public string imageName { get; set; }
        public IFormFile image { get; set; }


        public string subtitle_Ar { get; set; }
        public string subtitle_EN { get; set; }

        public string Sub_description_Ar { get; set; }
        public string Sub_description_EN { get; set; }
    }
}
