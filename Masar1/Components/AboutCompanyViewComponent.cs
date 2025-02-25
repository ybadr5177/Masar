using DAL.entiti;
using DAL.IGenericRepository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Masar1.Components
{
    public class AboutCompanyViewComponent: ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public AboutCompanyViewComponent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _unitOfWork.Repository<About_Company>().GetByIdAsync(1);
            return View(data);
        }
    }
}
