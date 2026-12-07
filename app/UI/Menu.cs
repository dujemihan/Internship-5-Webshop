using app.UI;

namespace Internship_3_OOP
{
    internal sealed record MenuContext
    {
        
    }

    internal sealed record MenuItem
    {
        public string Name { get; }
        public Func<MenuContext?, MenuAction> Action { get; }

        internal MenuItem(string name, Func<MenuAction> action)
        {
            Name = name;
            Action = _ => action();
        }

        internal MenuItem(string name, Func<MenuContext?, MenuAction> action)
        {
            Name = name;
            Action = action;
        }
    };

    internal sealed class Menu(Dictionary<char, MenuItem> items, string? header = null)
    {
        private readonly Dictionary<char, MenuItem> items = items;
        public string? Header { get; init; } = header;

        public MenuAction Run(MenuContext? context = null)
        {
            while (true)
            {
                switch (Show(context))
                {
                    case MenuAction.PauseAndStay:
                        MenuUtils.WaitForKey();
                        break;
                    case MenuAction.Stay:
                        break;
                    default:
                        return MenuAction.Stay;
                }
            }
        }

        public MenuAction Show(MenuContext? context = null)
        {
            Console.Clear();

            if (Header is not null)
                Console.WriteLine($"{Header}\n");

            foreach (var (k, v) in items)
                Console.WriteLine($"{k} - {v.Name}");

            Console.WriteLine();
            while (true)
            {
                Console.Write("Odaberite opciju: ");
                var choice = Console.ReadKey().KeyChar;
                Console.WriteLine();
                choice = char.ToLower(choice);
                if (items.TryGetValue(choice, out var item))
                {
                    try
                    {
                        return item.Action(context);
                    } catch (Exception ex)
                    {
                        Console.WriteLine($"Meni je vratio grešku: {ex.Message}");
                        return MenuAction.PauseAndStay;
                    }
                }
                else
                    Console.WriteLine("Molimo odaberite valjanu opciju!");
            }
        }


    }
}