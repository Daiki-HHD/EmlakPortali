using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>().ReverseMap();
            CreateMap<City, CityModel>().ReverseMap();

            CreateMap<Listing, ListingModel>();
            CreateMap<AppUser, UserModel>();
        }
    }
}
