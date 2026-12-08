using app.UI;
using app.Services;
using System.Text;

namespace app
{
    internal static class Program
    {
        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Seed.SeedLists();

            var menu = new Menu(new Dictionary<char, MenuItem>
            {
                ['1'] = new MenuItem("Proizvodi", _ => ProductServices.StartProductsMenu()),
                ['2'] = new MenuItem("Narudžbe", _ => OrderServices.StartOrdersMenu()),
                ['3'] = new MenuItem("Izlaz", _ => MenuAction.Exit)
            }, "Glavni izbornik");

            menu.Run();
        }
    }
}
