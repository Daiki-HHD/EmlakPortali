namespace EmlakPortali.ViewModels
{
    // AJAX isteklerine dönen cevap. Örnek: { status: true, message: "İl Eklendi." }
    // JavaScript tarafında status'a bakıp mesajı yeşil veya kırmızı gösteriyorum.
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }
    }
}
