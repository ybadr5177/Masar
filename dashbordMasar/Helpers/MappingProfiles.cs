using AutoMapper;
using DAL.entiti;
using dashbordMasar.ViewModel.MastarBedg;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace dashbordMasar.Helpers
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Our_Strategy, OurStrategyViewModel>().ReverseMap();
            CreateMap<Companies, CompaniesViewModel>().ReverseMap();
            CreateMap<Services, ServicesViewModel>().ReverseMap();
            CreateMap<OurTeam, OurYourTeamViewModel>().ReverseMap();
            CreateMap<Blog, BlogViewModel>().ReverseMap();
            CreateMap<About_Company, AboutCompanyViewMobel>().ReverseMap();
            CreateMap<WhyChooseViewModel, Why_Choose>().ReverseMap();



        }
    }
}
