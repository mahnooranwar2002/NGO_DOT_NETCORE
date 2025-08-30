using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class niche
    {
        [Key]
        public int niche_id { get; set; }

        public String niche_name { get; set; }

        //foreign key

        public List<donate> Donate { get; set; }
    }
}
