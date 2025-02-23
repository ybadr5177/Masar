using AutoMapper;
using DAL.entiti;
using DAL.IGenericRepository;
using dashbordMasar.Helpers;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class OurYourTeamController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OurYourTeamController(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var Alldata = await _unitOfWork.Repository<OurTeam>().GetAllAsync();


            return View(Alldata);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var data= await _unitOfWork.Repository<OurTeam>().GetByIdAsync(id);
            var Map = _mapper.Map<OurTeam, OurYourTeamViewModel>(data);

            return View(Map);
        }
        [HttpPost]
        public IActionResult Edit(OurYourTeamViewModel serv)
        {

            if (serv.imageName != null)
            serv.image = DocumentSettings.UploudFile(serv.imageName, "image");

            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<OurYourTeamViewModel, OurTeam>(serv);
                _unitOfWork.Repository<OurTeam>().Update(NMAp);

            }

            return View(serv);
        }
        public IActionResult Addnewserves()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Addnewserves(OurYourTeamViewModel serv)
        {
            serv.image = DocumentSettings.UploudFile(serv.imageName, "image");

            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<OurYourTeamViewModel, OurTeam>(serv);

                await _unitOfWork.Repository<OurTeam>().AddAsync(NMAp);

            }

            return RedirectToAction("index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var deta = await _unitOfWork.Repository<OurTeam>().GetByIdAsync(id);
                DocumentSettings.DeleteFile("image", deta.image);
                _unitOfWork.Repository<OurTeam>().Delete(deta);

            }

            return RedirectToAction("Index");
        }

    }
}
