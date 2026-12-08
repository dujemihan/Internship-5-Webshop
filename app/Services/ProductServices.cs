using app.Models;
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
                ['1'] = new MenuItem("Prikaz svih proizvoda", _ => throw new NotImplementedException()),
                ['2'] = new MenuItem("Dodavanje proizvoda", _ => throw new NotImplementedException()),
                ['3'] = new MenuItem("Pretraživanje proizvoda", _ => throw new NotImplementedException()),
                ['4'] = new MenuItem("Povratak na prethodni izbornik", _ => MenuAction.Exit)
            }, "Izbornik proizvoda");

            return menu.Run();
        }
    }
}
