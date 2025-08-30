using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class donate
    {
        [Key]
        public int donate_id { get; set; }

        public string donate_user { get; set; }

        public string donate_amount { get; set; }

        public string crad_no { get; set; }

        public string expiry_date { get; set; }

        public string cvv { get; set; }

        public string email { get; set; }

        /*        
        */
        // foreign key

        public int nic_id { get; set; }
        public niche Niche { get; set; }
    }
}

