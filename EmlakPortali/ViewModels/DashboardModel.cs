namespace EmlakPortali.ViewModels
{
    public class DashboardModel
    {
        public int TotalListings { get; set; }
        public int ActiveListings { get; set; }
        public int PendingListings => TotalListings - ActiveListings;
        public int ActiveUsers { get; set; }
        public List<ListingModel> LastListings { get; set; }
    }
}
