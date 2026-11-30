namespace EmlakPortali.ViewModels
{
    // Yönetim paneli ana sayfasındaki istatistik kartları ve son ilanlar tablosu için
    public class DashboardModel
    {
        public int TotalListings { get; set; }
        public int ActiveListings { get; set; }
        public int PendingListings => TotalListings - ActiveListings;   // onay bekleyen = toplam - yayında olan
        public int ActiveUsers { get; set; }
        public List<ListingModel> LastListings { get; set; }           // son eklenen 5 ilan
    }
}
