using System.ComponentModel.DataAnnotations;

namespace ngowebsite.Models
{
	public class achieve
	{
		[Key]

		public int id { get; set; }

		public string description { get; set; }

		public string image { get; set; }
	}
}
