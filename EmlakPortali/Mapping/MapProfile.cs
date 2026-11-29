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
            // İlan ve kullanıcıda ReverseMap yok: kayıt alanları controller içinde tek tek atanır
            CreateMap<Listing, ListingModel>();
            CreateMap<User, UserModel>();
        }
    }
}
