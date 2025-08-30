using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class faq
    {
        [Key]
        public int faq_id { get; set; }
        public string faq_ques { get; set; }
        public string faq_ans { get; set; }
    }
}
