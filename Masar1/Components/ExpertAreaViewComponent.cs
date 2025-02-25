using DAL.entiti;
using DAL.IGenericRepository;

using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Masar1.Components
{
    public class ExpertAreaViewComponent: ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExpertAreaViewComponent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _unitOfWork.Repository<Our_Strategy>().GetAllAsync();
            //if (data == null)
            //{
            //    return BadRequest(new ApiResponse(404));
            //}
            return View(data);
        }

      
    }
}
