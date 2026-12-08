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
                QuantityAvailable = 15
            });

            ProductServices.Products.Add(new Product
            {
                Name = "Miš M185",
                Category = Models.Enums.Category.Peripherals,
                Price = 19.99m,
                QuantityAvailable = 13
            });

            OrderServices.Orders.Add(new Order
            {
                CustomerName = "Ana Anić",
                Items = new Dictionary<Product, int>
                {
                    [ProductServices.Products[0]] = 5,
                    [ProductServices.Products[1]] = 2
                }
            });
        }
    }
}
