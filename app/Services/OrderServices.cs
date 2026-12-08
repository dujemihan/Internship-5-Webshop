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
                ['2'] = new MenuItem("Nova narudžba", _ => throw new NotImplementedException()),
                ['3'] = new MenuItem("Promjena statusa narudžbe", _ => throw new NotImplementedException()),
                ['4'] = new MenuItem("Povratak na prethodni izbornik", _ => MenuAction.Exit)
            }, "Izbornik narudžbi");

            return menu.Run();
        }
    }
}
