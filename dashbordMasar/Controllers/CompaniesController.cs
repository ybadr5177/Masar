using AutoMapper;
using DAL.entiti;
using DAL.IGenericRepository;
using dashbordMasar.Helpers;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CompaniesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var data = await _unitOfWork.Repository<Companies>().GetAllAsync();
            return View(data);
        }
        public IActionResult Addnewserves()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Addnewserves(CompaniesViewModel serv)
        {

            serv.imageName = DocumentSettings.UploudFile(serv.imageNames, "image");
            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<CompaniesViewModel, Companies>(serv);
                await _unitOfWork.Repository<Companies>().AddAsync(NMAp);

            }

            return RedirectToAction("index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var deta = await _unitOfWork.Repository<Companies>().GetByIdAsync(id);
                _unitOfWork.Repository<Companies>().Delete(deta);

            }

            return RedirectToAction("Index");
        }

    }
}
