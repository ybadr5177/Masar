using AutoMapper;
using DAL.entiti;
using DAL.IGenericRepository;
using dashbordMasar.Helpers;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ServicesController( IUnitOfWork unitOfWork, IMapper mapper)
        {
           
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var Alldata = await _unitOfWork.Repository<Services>().GetAllAsync();


            return View(Alldata);
        }
        public async Task< IActionResult> Edit(int id)
        {
            var s= await _unitOfWork.Repository<Services>().GetByIdAsync(id);
            return View(s);
        }
        [HttpPost]
        public IActionResult  Edit(ServicesViewModel serv)
        {
            serv.imageName = DocumentSettings.UploudFile(serv.imageNames, "image");
            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<ServicesViewModel, Services>(serv);
                _unitOfWork.Repository<Services>().Update(NMAp);

            }
            
            return View(serv);
        }
        public IActionResult Addnewserves()
        {
            return  View();
        }
        [HttpPost]
        public async Task<IActionResult> Addnewserves(ServicesViewModel serv)
        {
            serv.Address_Ar = "الخدمات";
            serv.Address_EN = "Services";
            serv.Address_1_Ar = " عرض الخدمات";
            serv.Address_2_EN = " display";
            serv.imageName = DocumentSettings.UploudFile(serv.imageNames, "image");

            if (serv != null)
            {
                var NMAp = _mapper.Map<ServicesViewModel, Services>(serv);
                await _unitOfWork.Repository<Services>().AddAsync(NMAp); 
                return RedirectToAction("Index"); 
            }
            else
            {
                ModelState.AddModelError("", "Invalid service data.");
            }
            return View(serv);
            
        }
        [HttpPost]
        public async Task< IActionResult> Delete(int id )
        {
            if (ModelState.IsValid)
            {
                var deta= await _unitOfWork.Repository<Services>().GetByIdAsync(id);
                DocumentSettings.DeleteFile("image", deta.imageName);
                _unitOfWork.Repository<Services>().Delete(deta);

            }

            return RedirectToAction("Index");
        }
    }
}
