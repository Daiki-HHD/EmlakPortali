using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Mapping
{
    // AutoMapper ayarları. Entity ile ViewModel arasında alanları tek tek elle kopyalamak yerine
    // _mapper.Map<CategoryModel>(category) yazınca aynı isimli alanları kendisi kopyalıyor.
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // ReverseMap = iki yönlü (Entity -> Model ve Model -> Entity)
            CreateMap<Category, CategoryModel>().ReverseMap();
            CreateMap<City, CityModel>().ReverseMap();

            // İlan ve kullanıcıda bilerek tek yönlü bıraktım (sadece Entity -> Model).
            // Formdan geleni direkt tabloya kopyalasaydım biri formda UserId veya Role değiştirip
            // başkası adına ilan verebilir ya da kendini Admin yapabilirdi.
            // Bu yüzden kaydederken alanları controller içinde tek tek atıyorum.
            CreateMap<Listing, ListingModel>();
            CreateMap<AppUser, UserModel>();
        }
    }
}
