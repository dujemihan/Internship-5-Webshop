using app.Models;
using app.Services;

namespace app
{
    internal static class Seed
    {
        public static void SeedLists()
        {
            ProductServices.Products.Add(new Product
            {
                Name = "Tipkovnica K120",
                Category = Models.Enums.Category.Peripherals,
                Price = 24.99m,
                QuantityAvailable = 20
            });
        }
    }
}
