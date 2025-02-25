using DAL.entiti;
using DAL.IGenericRepository;

using Masar1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Masar1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(ILogger<HomeController> logger 
            ,IUnitOfWork   unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            
        }

        public async Task< IActionResult> Index()
        {
            var data = await _unitOfWork.Repository<Services>().GetByIdAsync(1);
            return View(data);
        }

        public IActionResult Aboutus()
        {
            return View();
        }
        public  async Task< IActionResult> Services()
        {
            var data=await _unitOfWork.Repository<Services>().GetByIdAsync(1);
            return View(data);
        }

        public IActionResult Service_Details()
        {
            return View();
        }
        public IActionResult Blog_Grid()
        {
            return View();
        }
        public IActionResult Blog_Details()
        {
            return View();
        }
        public IActionResult Contact_us()
        {
            return View();
        }
        public IActionResult Team_Details()
        {
            return View();
        }
        //[HttpGet]
        //public async Task<IActionResult> MasterButtoms()
        //{
        //    var data = await _unitOfWork.Repository<layoutmastar>().GetByIdAsync(1);
        //    if (data == null)
        //    {
        //        return BadRequest(new ApiResponse(404));
        //    }

        //    return PartialView("_mastarButtonsPartialView", data);


        //}

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
