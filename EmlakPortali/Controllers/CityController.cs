using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // İller sayfası tamamen AJAX ile çalışır: sayfa yenilenmeden listele / ekle / düzenle / sil
    [Authorize(Roles = "Admin")]
    public class CityController : Controller
    {
        private readonly CityRepository _cityRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;

        public CityController(CityRepository cityRepository, ListingRepository listingRepository, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List()
        {
            var cities = (await _cityRepository.GetAllAsync()).OrderBy(x => x.Name);
            return Json(_mapper.Map<List<CityModel>>(cities));
        }

        public async Task<IActionResult> GetById(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) return NotFound();
            return Json(_mapper.Map<CityModel>(city));
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdate(CityModel model)
        {
            if (!ModelState.IsValid)
                return Json(new ResultModel { Status = false, Message = "İl Adı Giriniz!" });
            if (_cityRepository.Where(x => x.Name == model.Name && x.Id != model.Id).Any())
                return Json(new ResultModel { Status = false, Message = model.Name + " zaten kayıtlıdır!" });

            if (model.Id == 0)
            {
                var city = _mapper.Map<City>(model);
                city.Created = DateTime.Now;
                city.Updated = DateTime.Now;
                await _cityRepository.AddAsync(city);
                return Json(new ResultModel { Status = true, Message = "İl Eklendi." });
            }

            var existing = await _cityRepository.GetByIdAsync(model.Id);
            if (existing == null)
                return Json(new ResultModel { Status = false, Message = "İl bulunamadı!" });
            existing.Name = model.Name;
            existing.IsActive = model.IsActive;
            existing.Updated = DateTime.Now;
            await _cityRepository.UpdateAsync(existing);
            return Json(new ResultModel { Status = true, Message = "İl Güncellendi." });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (_listingRepository.Where(x => x.CityId == id).Any())
                return Json(new ResultModel { Status = false, Message = "Bu ilde ilan bulunduğu için silinemez! Pasif yapabilirsiniz." });

            await _cityRepository.DeleteAsync(id);
            return Json(new ResultModel { Status = true, Message = "İl Silindi." });
        }
    }
}
