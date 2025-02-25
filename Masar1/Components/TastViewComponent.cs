using DAL.entiti;
using DAL.IGenericRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Masar1.Components
{
    public class TastViewComponent: ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public TastViewComponent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _unitOfWork.Repository<layoutmastar>().GetByIdAsync(1);
            //    if (data == null)
            //    {
            //        return BadRequest(new ApiResponse(404));
            //    }
            return View(data);
        }
    }
}
