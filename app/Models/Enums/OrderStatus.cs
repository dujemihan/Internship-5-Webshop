using System.ComponentModel.DataAnnotations;

namespace app.Models.Enums
{
    internal enum OrderStatus
    {
        [Display(Name = "U obradi")]
        Processing,
        [Display(Name = "Poslano")]
        Shipped,
        [Display(Name = "Dostavljeno")]
        Delivered,
        [Display(Name = "Otkazano")]
        Cancelled
    }
}
