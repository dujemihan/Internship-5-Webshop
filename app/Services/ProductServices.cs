using app.Models;
using app.Models.Enums;
using app.UI;

namespace app.Services
{
    internal static class ProductServices
    {
        public static readonly List<Product> Products = [];

        public static MenuAction StartProductsMenu()
        {
            var menu = new Menu(new Dictionary<char, MenuItem>
            {
                ['1'] = new MenuItem("Prikaz svih proizvoda", _ =>
                {
                    Console.Clear();
                    MenuUtils.PrintList(Products);
                    return MenuAction.PauseAndStay;
                }),
                ['2'] = new MenuItem("Dodavanje proizvoda", AddNewProduct),
                ['3'] = new MenuItem("Pretraživanje proizvoda", _ => throw new NotImplementedException()),
                ['4'] = new MenuItem("Povratak na prethodni izbornik", _ => MenuAction.Exit)
            }, "Izbornik proizvoda");

            return menu.Run();
        }

        public static MenuAction AddNewProduct()
        {
            Console.Clear();

            var name = MenuUtils.ReadRequiredString("Unesite naziv proizvoda", "Molimo unesite naziv!");
            var category = MenuUtils.ReadRequiredEnum<Category>("Unesite kategoriju proizvoda", "Molimo unesite kategoriju!");
            var price = MenuUtils.ReadRequired<decimal>("Unesite cijenu proizvoda", "Molimo unesite ispravnu cijenu!");
            var quantityAvailable = MenuUtils.ReadRequired<int>("Unesite količinu proizvoda na stanju", "Molimo unesite ispravnu količinu!");

            var product = new Product
            {
                Name = name,
                Category = category,
                Price = price,
                QuantityAvailable = quantityAvailable
            };

            Console.WriteLine(product);
            if (MenuUtils.IsPromptPositive("Želite li dodati ovaj proizvod?"))
            {
                Products.Add(product);
                Console.WriteLine("Proizvod uspješno dodan.");
            }

            return MenuAction.PauseAndStay;
        }
    }
}
