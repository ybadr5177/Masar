using Microsoft.AspNetCore.Http;

namespace dashbordMasar.ViewModel.MastarBedg
{
    public class OurStrategyViewModel
    {
        public int id { get; set; }
        public string image { get; set; }
        public IFormFile imageName { get; set; }

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string subject_Ar { get; set; }
        public string subject_EN { get; set; }
    }
}
