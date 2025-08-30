using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class payment
    {
        [Key]
        public int pay_id { get; set; }

        public string pay_user { get; set; }

        public string pay_amount { get; set; }

        public int pay_category { get; set; }

        public string crad_no { get; set; }

        public string expiry_date { get; set; }

        public string cvv { get; set; }

        public string email{ get; set; }
    }
}
