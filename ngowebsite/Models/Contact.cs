using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class Contact
    {
        [Key]
        public int con_id { get; set; }
        public string con_name { get; set; }
        public string con_number { get; set; }
        public string con_email { get; set; }
        public string cont_subject { get; set; }
        public string con_message { get; set; }
    }
}
