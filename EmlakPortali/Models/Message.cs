namespace EmlakPortali.Models
{
    // İlan hakkında üyeler arasında gönderilen mesaj
    public class Message
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public Listing Listing { get; set; }
        public string SenderId { get; set; }
        public AppUser Sender { get; set; }
        public string ReceiverId { get; set; }
        public AppUser Receiver { get; set; }
        public string Text { get; set; }
        public bool IsRead { get; set; }
        public DateTime Created { get; set; }
    }
}
