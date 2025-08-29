

namespace basics.Models
{
    public class KursKayit
    {

        public int KursKayitId { get; set; }

        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime KayitTarihi { get; set; }
        

        public Users User { get; set; }=null!;
        public Course Course { get; set; }=null!;
    }
}