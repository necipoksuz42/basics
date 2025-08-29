namespace basics.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public ICollection<Course> Courses { get; set; } =null!;
        public ICollection<KursKayit> KursKayits { get; set; } =null!;
    }
}