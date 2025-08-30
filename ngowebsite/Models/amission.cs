using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
	public class amission
	{
		[Key]
		public int Id { get; set; }

		public string image { get; set; }

		public string description { get; set; }
	}
}
