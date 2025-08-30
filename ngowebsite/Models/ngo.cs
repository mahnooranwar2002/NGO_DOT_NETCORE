using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class ngo
    {
        [Key]
        public int ngo_id { get; set; }
        public string ngo_name { get; set; }
        public string ngo_contact { get; set; }
        public string ngo_description { get; set; }
        public string ngo_image { get; set; }
        public string ngo_url { get; set; }
    }
}
