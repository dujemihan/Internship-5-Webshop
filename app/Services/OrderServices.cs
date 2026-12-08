using app.Models;
using app.UI;

namespace app.Services
{
    internal static class OrderServices
    {
        public static readonly List<Order> Orders = [];

        public static MenuAction StartOrdersMenu()
        {
            var menu = new Menu(new Dictionary<char, MenuItem>
            {
                ['1'] = new MenuItem("Prikaz svih narudžbi", _ =>
                {
                    Console.Clear();
                    MenuUtils.PrintList(Orders);
                    return MenuAction.PauseAndStay;
                }),
                ['2'] = new MenuItem("Nova narudžba", _ => AddNewOrder()),
                ['3'] = new MenuItem("Promjena statusa narudžbe", _ => throw new NotImplementedException()),
                ['4'] = new MenuItem("Povratak na prethodni izbornik", _ => MenuAction.Exit)
            }, "Izbornik narudžbi");

            return menu.Run();
        }

        private static MenuAction AddNewOrder()
        {
            Console.Clear();

            var customer = MenuUtils.ReadRequiredString("Unesite kupca", "Molimo unesite kupca!");
            MenuUtils.PrintList(ProductServices.Products);
            var items = new Dictionary<Product, int>();

            while (MenuUtils.TrySelectFromList(ProductServices.Products, out Product? product,
                "Odaberite proizvod (prazno = kraj)"))
            {
                var quantity = MenuUtils.ReadRequiredMatching<int>("Unesite količinu", q => q > 0,
                    "Molimo unesite količinu!", "Količina mora biti pozitivna!");
                if (quantity > product?.QuantityAvailable)
                {
                    Console.WriteLine($"Nema dovoljno proizvoda na stanju! Na stanju je {product?.QuantityAvailable} komada.");
                    continue;
                }
                items.Add(product!, quantity);
            }

            if (items.Count == 0)
            {
                Console.WriteLine("Nije odabran niti jedan proizvod!");
                return MenuAction.PauseAndStay;
            }

            var order = new Order
            { 
                CustomerName = customer,
                Items = items
            };

            Console.WriteLine(order);
            if (MenuUtils.IsPromptPositive("Želite li dodati narudžbu?"))
            {
                Orders.Add(order);
                foreach (var product in items)
                {
                    product.Key.QuantityAvailable -= product.Value;
                }
                Console.WriteLine("Narudžba uspješno dodana.");
            }

            return MenuAction.PauseAndStay;
        }
    }
}
