using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // İller sayfası AJAX ile çalışıyor: listeleme, ekleme, düzenleme, silme sayfa yenilenmeden yapılıyor.
    // Diğer controller'lardan farkı: View() yerine Json() döndürüyorum.
    // JavaScript kodu Views/City/Index.cshtml içinde.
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

        // Sadece boş sayfayı açar, tablo sayfa açılınca AJAX ile (List metodundan) dolduruluyor
        public IActionResult Index()
        {
            return View();
        }

        // AJAX: GET /City/List -> illeri JSON olarak döner
        public async Task<IActionResult> List()
        {
            var cities = (await _cityRepository.GetAllAsync()).OrderBy(x => x.Name);
            return Json(_mapper.Map<List<CityModel>>(cities));
        }

        // AJAX: GET /City/GetById/5 -> "Düzenle"ye basınca formu doldurmak için tek ili döner
        public async Task<IActionResult> GetById(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) return NotFound();
            return Json(_mapper.Map<CityModel>(city));
        }

        // AJAX: POST /City/AddUpdate -> Id 0 ise yeni il ekler, değilse günceller.
        // Cevap olarak ResultModel dönüyor: { status, message }
        [HttpPost]
        public async Task<IActionResult> AddUpdate(CityModel model)
        {
            if (!ModelState.IsValid)
                return Json(new ResultModel { Status = false, Message = "İl Adı Giriniz!" });
            if (_cityRepository.Where(x => x.Name == model.Name && x.Id != model.Id).Any())
                return Json(new ResultModel { Status = false, Message = model.Name + " zaten kayıtlıdır!" });

            // Ekleme
            if (model.Id == 0)
            {
                var city = _mapper.Map<City>(model);
                city.Created = DateTime.Now;
                city.Updated = DateTime.Now;
                await _cityRepository.AddAsync(city);
                return Json(new ResultModel { Status = true, Message = "İl Eklendi." });
            }

            // Güncelleme
            var existing = await _cityRepository.GetByIdAsync(model.Id);
            if (existing == null)
                return Json(new ResultModel { Status = false, Message = "İl bulunamadı!" });
            existing.Name = model.Name;
            existing.IsActive = model.IsActive;
            existing.Updated = DateTime.Now;
            await _cityRepository.UpdateAsync(existing);
            return Json(new ResultModel { Status = true, Message = "İl Güncellendi." });
        }

        // AJAX: POST /City/Delete/5 -> ilde ilan varsa silinmez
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
