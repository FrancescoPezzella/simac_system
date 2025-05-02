using System.ComponentModel.DataAnnotations;
using BusinessLogicLayer.Validations;

namespace BusinessLogicLayer.Models.DTOs
{
    public class PhoneNumberDTO
    {
        [StringLength(25, ErrorMessage = "Phone number cannot exceed 25 numbers.")]
        [PhoneNumberFormat]
        public string? PhoneNumber { get; set; }
    }
}
