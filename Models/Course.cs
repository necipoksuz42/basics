using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace basics.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }

        public string[]? Tags { get; set; }
        public bool IsActive { get; set; }
        public bool IsHome { get; set; }

        public ICollection<Users> Users { get; set; } = null!;
        public ICollection<KursKayit> KursKayits { get; set; } = null!;

    }
}