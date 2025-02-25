using Microsoft.AspNetCore.Http;

namespace dashbordMasar.ViewModel.MastarBedg
{
    public class BlogViewModel
    {
        public int Id { get; set; }

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }
        public string imageName { get; set; }


        public IFormFile image { get; set; }

        public string content_Ar { get; set; }
        public string content_EN { get; set; }
    }
}
