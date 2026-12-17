using System.Collections.Concurrent;
using EmlakPortali.Models;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Hubs
{
    // SignalR hub'ı. Tarayıcı buraya bağlanıyor, sunucu da sayfa yenilenmeden mesaj gönderiyor.
    // Yönetici ve moderatörleri "Staff" grubuna alıyorum, panel bildirimleri sadece onlara gidiyor.
    // Üyeye özel bildirim (yeni mesaj) için Clients.User(userId) kullanıyorum.
    public class GeneralHub : Hub
    {
        public const string StaffGroup = "Staff";
        private static readonly ConcurrentDictionary<string, byte> Connections = new();   // açık bağlantılar

        public static int OnlineCount => Connections.Count;

        public override async Task OnConnectedAsync()
        {
            Connections.TryAdd(Context.ConnectionId, 0);
            if (Context.User.IsInRole(AppRole.Admin) || Context.User.IsInRole(AppRole.Moderator))
                await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroup);
            await Clients.Group(StaffGroup).SendAsync("onlineCount", OnlineCount);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            Connections.TryRemove(Context.ConnectionId, out _);
            await Clients.Group(StaffGroup).SendAsync("onlineCount", OnlineCount);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
