using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class gallery
    {
        [Key]
        public int Id { get; set; }

        public string image { get; set; }

        public string text { get; set; }
    }
}
