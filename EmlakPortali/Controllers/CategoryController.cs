using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Kategori ekleme, düzenleme, silme (CRUD).
    // [Authorize(Roles = "Admin")] = sadece Admin rolündekiler girebilir. Üye girmeye çalışırsa AccessDenied sayfasına gider.
    // Her işlem iki metottan oluşuyor: GET sayfayı açar, [HttpPost] olan formu işler.
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        public CategoryController(CategoryRepository categoryRepository, ListingRepository listingRepository, IMapper mapper, INotyfService notify)
        {
            _categoryRepository = categoryRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
            _notify = notify;
        }

        // Listeleme: tablodan çekip ViewModel'e çevirip sayfaya gönderiyorum
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(_mapper.Map<List<CategoryModel>>(categories));
        }

        // GET: boş formu açar (Aktif kutusu işaretli gelsin diye IsActive = true)
        public IActionResult Add()
        {
            return View(new CategoryModel { IsActive = true });
        }

        // POST: form gönderilince
        [HttpPost]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            // 1. Doğrulama hatası varsa formu hatalarla geri göster
            if (!ModelState.IsValid) return View(model);
            // 2. Aynı isimde kategori var mı
            if (_categoryRepository.Where(s => s.Name == model.Name).Any())
            {
                _notify.Error("Girilen Kategori Adı Kayıtlıdır!");
                return View(model);
            }

            // 3. ViewModel'i Entity'ye çevir, tarihleri ver, kaydet
            var category = _mapper.Map<Category>(model);
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);
            // 4. Sağ altta bildirim göster ve listeye dön
            _notify.Success("Kategori Eklendi.");
            return RedirectToAction("Index");
        }

        // GET: düzenlenecek kaydı forma doldurup açar
        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid) return View(model);
            // Kendisi hariç aynı isimde başka kategori var mı (s.Id != model.Id)
            if (_categoryRepository.Where(s => s.Name == model.Name && s.Id != model.Id).Any())
            {
                _notify.Error("Girilen Kategori Adı Kayıtlıdır!");
                return View(model);
            }

            // Kaydı veritabanından alıp sadece değişen alanları güncelliyorum (Created tarihi bozulmasın)
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null) return NotFound();
            category.Name = model.Name;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);
            _notify.Success("Kategori Güncellendi.");
            return RedirectToAction("Index");
        }

        // GET: "silinsin mi?" onay sayfası
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            // Bu kategoride ilan varsa silmiyorum, yoksa ilanlar kategorisiz kalırdı. Onun yerine pasif yapılabilir.
            if (_listingRepository.Where(x => x.CategoryId == model.Id).Any())
            {
                _notify.Error("Bu kategoride ilan bulunduğu için silinemez! Pasif yapabilirsiniz.");
                return RedirectToAction("Index");
            }
            await _categoryRepository.DeleteAsync(model.Id);
            _notify.Success("Kategori Silindi.");
            return RedirectToAction("Index");
        }
    }
}
