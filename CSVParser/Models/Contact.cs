using System.ComponentModel.DataAnnotations;

namespace CSVParser.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        public bool Married { get; set; }

        [Phone]
        [StringLength(50)]
        public string? Phone { get; set; }

        [Range(0, 1_000_000_000)]
        [DataType(DataType.Currency)]
        public decimal? Salary { get; set; }
    }
}
