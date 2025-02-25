using AutoMapper;
using DAL.entiti;
using DAL.IGenericRepository;
using dashbordMasar.Helpers;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class BlogController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BlogController(IUnitOfWork unitOfWork ,IMapper mapper)
        {
           
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task< IActionResult> Index()
        {
            var Alldata = await _unitOfWork.Repository<Blog>().GetAllAsync();


            return View(Alldata);
        }

        public async Task<IActionResult> Edit(int id)
        {
            await _unitOfWork.Repository<Blog>().GetByIdAsync(id);
            return RedirectToAction("index");
        }
        [HttpPost]
        public IActionResult Edit(BlogViewModel serv)
        {
            serv.imageName = DocumentSettings.UploudFile(serv.image, "image");

            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<BlogViewModel, Blog>(serv);

                _unitOfWork.Repository<Blog>().Update(NMAp);

            }

            return View(serv);
        }
        public IActionResult Addnewserves()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Addnewserves(BlogViewModel serv)
        {

            serv.imageName = DocumentSettings.UploudFile(serv.image, "image");


            if (ModelState.IsValid)
            {
                var NMAp = _mapper.Map<BlogViewModel, Blog>(serv);

                await _unitOfWork.Repository<Blog>().AddAsync(NMAp);

            }

            return RedirectToAction("index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var deta = await _unitOfWork.Repository<Blog>().GetByIdAsync(id);
                DocumentSettings.DeleteFile("image", deta.imageName);
                _unitOfWork.Repository<Blog>().Delete(deta);

            }

            return RedirectToAction("Index");
        }
    }
}
