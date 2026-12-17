using EmlakPortali.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Hubs
{
    // Controller'lardan SignalR mesajı göndermek için küçük yardımcı sınıf
    public class Notifier
    {
        private readonly IHubContext<GeneralHub> _hub;
        private readonly AppDbContext _db;

        public Notifier(IHubContext<GeneralHub> hub, AppDbContext db)
        {
            _hub = hub;
            _db = db;
        }

        // Panele bildirim + onay bekleyen ilan sayısı
        public async Task StaffAsync(string text, string url)
        {
            await _hub.Clients.Group(GeneralHub.StaffGroup).SendAsync("notify", text, url);
            await PendingCountAsync();
        }

        public async Task PendingCountAsync()
        {
            var count = await _db.Listings.CountAsync(x => !x.IsActive);
            await _hub.Clients.Group(GeneralHub.StaffGroup).SendAsync("pendingCount", count);
        }

        // Tek bir üyeye bildirim
        public Task UserAsync(string userId, string text, string url) => _hub.Clients.User(userId).SendAsync("notify", text, url);
    }
}
