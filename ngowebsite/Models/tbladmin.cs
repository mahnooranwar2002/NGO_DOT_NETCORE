using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
    public class tbladmin
    {

        [Key]
        public int adm_id { get; set; }
        public string adm_name { get; set; }
        public string adm_email { get; set; }
        public string adm_password { get; set; }
    }
}
