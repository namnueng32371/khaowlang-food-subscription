using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace KhawLang.Models
{
	public class Information
	{
		[Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		[Required]
        public string UserId { get; set; }
		public string? FirstName { get; set; }
		public string? LastName { get; set; }
		public string? Address1 { get; set; }
		public string? Address2 { get; set; }
		public string? City { get; set; }
		public string? Country { get; set; }
		public string? ZipCode { get; set; }
		public string? Phone { get; set; }
		public string? Desciption { get; set; }
		public string? CardNumber { get; set; }
		public DateTime? CardExpirationDate { get; set; }
		public string? CVV { get; set; }
	}
}