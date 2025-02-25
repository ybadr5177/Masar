using Microsoft.AspNetCore.Http;

namespace dashbordMasar.ViewModel.MastarBedg
{
    public class CompaniesViewModel
    {
        public int Id { get; set; }

        public IFormFile imageNames { get; set; }
        public string imageName { get; set; }
    }
}
