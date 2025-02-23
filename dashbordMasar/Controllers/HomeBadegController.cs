using DAL.entiti;
using DAL.IGenericRepository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class HomeBadegController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeBadegController(IUnitOfWork unitOfWork)
        {
           
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            var Alldata = await _unitOfWork.Repository<Home_Badeg>().GetAllAsync();


            return View(Alldata);
        }
        public async Task<IActionResult> Edit(int id)
        {
            await _unitOfWork.Repository<Home_Badeg>().GetByIdAsync(id);
            return RedirectToAction("index");
        }
        [HttpPost]
        public IActionResult Edit(Home_Badeg serv)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Repository<Home_Badeg>().Update(serv);

            }

            return View(serv);
        }
        public IActionResult Addnewserves()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Addnewserves(Home_Badeg serv)
        {
            //serv.Address_Ar = "الخدمات";
            //serv.Address_EN = "Services";


            if (ModelState.IsValid)
            {

                await _unitOfWork.Repository<Home_Badeg>().AddAsync(serv);

            }

            return RedirectToAction("index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var deta = await _unitOfWork.Repository<Home_Badeg>().GetByIdAsync(id);
                _unitOfWork.Repository<Home_Badeg>().Delete(deta);

            }

            return RedirectToAction("Index");
        }

    }
}
