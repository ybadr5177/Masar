using AutoMapper;
using DAL.entiti;
using DAL.IGenericRepository;
using dashbordMasar.Helpers;
using dashbordMasar.Models;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace dashbordMasar.Controllers
{
    public class MstarController : Controller
    {
        private readonly ILogger<MstarController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MstarController(ILogger<MstarController> logger,
            IUnitOfWork unitOfWork,
            IMapper mapper
            )
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> General_Sttings(int id = 1)
        {

            var mo = await _unitOfWork.Repository<layoutmastar>().GetByIdAsync(id);
            return View(mo);
        }
        [HttpPost]
        public IActionResult General_Sttings(layoutmastar layout)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Repository<layoutmastar>().Update(layout);
                return View(layout);

            }
            /* var aps =*/
            return RedirectToAction(nameof(General_Sttings));

        }
        public async Task<IActionResult> AboutCompany(int id = 1)
        {
            var mo = await _unitOfWork.Repository<About_Company>().GetByIdAsync(id);
            var AboutData = _mapper.Map<About_Company, AboutCompanyViewMobel>(mo);


            return View(AboutData);
        }
        [HttpPost]
        public IActionResult AboutCompany(AboutCompanyViewMobel about_Company)
        {
            List<string> ArrayNameOfImage = new List<string>();
            if (about_Company.image_1 != null)
            {
                ArrayNameOfImage.Add(about_Company.imageName_1);
                about_Company.imageName_1 = DocumentSettings.UploudFile(about_Company.image_1, "image");

            }
            if (about_Company.image_2 != null)
            {
                ArrayNameOfImage.Add(about_Company.imageName_2);
                about_Company.imageName_2 = DocumentSettings.UploudFile(about_Company.image_2, "image");

            }

            if (about_Company.logoName != null)
            {
                ArrayNameOfImage.Add(about_Company.logo);
                about_Company.logo = DocumentSettings.UploudFile(about_Company.logoName, "image");
            }



            if (ModelState.IsValid)
            {
                var AboutData = _mapper.Map<AboutCompanyViewMobel, About_Company>(about_Company);
                foreach (var item in ArrayNameOfImage)
                {
                    if (item!=null)
                    DocumentSettings.DeleteFile("image", item);

                }
                _unitOfWork.Repository<About_Company>().Update(AboutData);
                return View(about_Company);

            }
            return RedirectToAction(nameof(AboutCompany));
        }

        public IActionResult PeoplesOpinions()
        {
            return View();
        }
        public IActionResult Rate()
        {
            return View();
        }
        public IActionResult WhatWeOfer()
        {
            return View();
        }
        public IActionResult WhyChoose()
        {
            return View();
        }
        [HttpPost]
        public async Task< IActionResult> WhyChoose(WhyChooseViewModel whyView)
        {
            var item = whyView.imageName;
            if (whyView.image !=null)
            whyView.imageName = DocumentSettings.UploudFile(whyView.image, "image");

            if (ModelState.IsValid)
            {
                var AboutData =  _mapper.Map<WhyChooseViewModel,Why_Choose>(whyView);

                if (whyView != null)
                    DocumentSettings.DeleteFile("image", item);


                _unitOfWork.Repository<Why_Choose>().Update(AboutData);
                return View(whyView);

            }

            return RedirectToAction(nameof(WhyChoose));
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
