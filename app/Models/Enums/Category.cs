using System.ComponentModel.DataAnnotations;

namespace app.Models.Enums
{
    internal enum Category
    {
        [Display(Name = "Elektronika")]
        Electronics,
        [Display(Name = "Periferije")]
        Peripherals,
        [Display(Name = "Softver")]
        Software,
        [Display(Name = "Ostalo")]
        Other
    }
}