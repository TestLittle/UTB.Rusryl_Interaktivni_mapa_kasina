using System.ComponentModel.DataAnnotations;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels
{
    public class EditAccountViewModel
    {
        [Required]
        public string? UserName { get; set; }
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
        [Required]
        public string? Address { get; set; }
        [Required]
        public string? City { get; set; }
        [Required]
        public string? ZipCode { get; set; }
        [Required]
        public string? Country { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
    }
}
