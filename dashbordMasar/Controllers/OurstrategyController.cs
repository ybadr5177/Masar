using AutoMapper;
using DAL.entiti;
using DAL.IGenericRepository;
using dashbordMasar.Helpers;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class OurstrategyController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OurstrategyController(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var Alldata = await _unitOfWork.Repository<Our_Strategy>().GetAllAsync();


            return View(Alldata);
        }
        public async Task<IActionResult> Edit(int id)
        {
             var data= await _unitOfWork.Repository<Our_Strategy>().GetByIdAsync(id);
             var Map= _mapper.Map<Our_Strategy, OurStrategyViewModel>(data);
            return View(Map);
        }
        [HttpPost]
        public IActionResult Edit(OurStrategyViewModel serv)
        {
            
            serv.image= DocumentSettings.UploudFile(serv.imageName, "image");
            if (ModelState.IsValid)
            {
                 var NMAp= _mapper.Map< OurStrategyViewModel , Our_Strategy> (serv);
                _unitOfWork.Repository<Our_Strategy>().Update(NMAp);

            }

            return View(serv);
        }
        public IActionResult Addnewserves()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Addnewserves(OurStrategyViewModel serv)
        {

            serv.image = DocumentSettings.UploudFile(serv.imageName, "image");
            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<OurStrategyViewModel, Our_Strategy>(serv);
                await _unitOfWork.Repository<Our_Strategy>().AddAsync(NMAp);

            }

            return RedirectToAction("index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var deta = await _unitOfWork.Repository<Our_Strategy>().GetByIdAsync(id);
                DocumentSettings.DeleteFile("image",deta.image);
                _unitOfWork.Repository<Our_Strategy>().Delete(deta);
            }

            return RedirectToAction("Index");
        }

    }
}
