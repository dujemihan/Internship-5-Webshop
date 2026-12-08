using app.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace app.UI
{
    internal static class MenuUtils
    {
        public static void PrintList<T>(IList<T> list) where T : class
        {
            var count = list.Count;

            if (count == 0)
                throw new Exception("Lista je prazna!");

            for (int i = 0; i < count; i++)
                Console.WriteLine($"{i + 1}. {list[i]}");
        }

        public static T SelectFromList<T>(IList<T> list,
            string prompt = "Unesite odabir",
            string invalidMsg = "Molimo unesite valjan odabir!") where T : class
        {
            var count = list.Count;
            T? element;

            if (count == 0)
                throw new Exception("Nema ničeg za izabrati!");

            PrintList(list);

            if (count == 1)
            {
                element = list.ElementAt(0);
                return element;
            }

            do
            {
                element = list.ElementAtOrDefault(ReadRequired<int>(prompt, invalidMsg) - 1);
            } while (element == default);

            return element;
        }

        public static void WaitForKey()
        {
            Console.WriteLine("Pritisnite bilo koju tipku za nastavak...");
            Console.ReadKey();
        }

        public static bool IsPromptPositive(in string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (Y/N) ");
                var choice = Console.ReadKey().KeyChar;
                Console.WriteLine();
                if (choice == 'y' || choice == 'Y')
                    return true;
                else if (choice == 'n' || choice == 'N')
                    return false;
            }
        }

        public static string ReadRequiredString(string prompt, string? invalidMsg = null)
        {
            while (true)
            {
                var str = ReadOptionalString(prompt);

                if (str is null)
                {
                    if (invalidMsg is not null)
                        Console.WriteLine(invalidMsg);
                }
                else
                    return str;
            }
        }

        public static string? ReadOptionalString(string prompt, string? fallback = null)
        {
            Console.Write($"{prompt}: ");
            var str = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(str))
                return fallback;
            else
                return str;
        }

        public static T ReadRequired<T>(string prompt, string? invalidMsg = null) where T : IParsable<T>
        {
            T? ret;

            while (!T.TryParse(ReadRequiredString(prompt, invalidMsg), null, out ret))
                Console.WriteLine(invalidMsg);

            return ret;
        }

        public static T? ReadOptional<T>(string prompt, T? fallback = default) where T : IParsable<T>
        {
            return T.TryParse(ReadOptionalString(prompt), null, out var ret) ? ret : fallback;
        }

        private static bool TryParseEnumByDisplayName<T>(string name, out T result) where T : struct, Enum
        {
            foreach (var field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var attrib = field.GetCustomAttribute<DisplayAttribute>();

                if (string.Equals(attrib?.Name, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(field.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    result = (T)field.GetValue(null)!;
                    return true;
                }
            }

            result = default;
            return false;
        }

        public static T ReadRequiredEnum<T>(string prompt, string? invalidMsg = "Molimo unesite ispravnu vrijednost!")
            where T : struct, Enum
        {
            T ret;
            var enumValues = Enum.GetValues<T>();
            var enumNames = new string[enumValues.Length];

            for (int i = 0; i < enumValues.Length; i++)
                enumNames[i] = enumValues[i].GetDisplayName();

            Console.WriteLine($"Moguće vrijednosti: {string.Join(',', enumNames)}");
            while (!(TryParseEnumByDisplayName(ReadRequiredString(prompt, invalidMsg), out ret) &&
                Enum.IsDefined(ret)))
            {
                Console.WriteLine(invalidMsg);
            }

            return ret;
        }

        public static T ReadRequiredMatching<T>(string prompt, Predicate<T> condition, string? invalidMsg = null,
            string? unmatchingMsg = null) where T : IParsable<T>
        {
            T? ret;

            while (true)
            {
                ret = ReadRequired<T>(prompt, invalidMsg);
                if (!condition(ret))
                    Console.WriteLine(unmatchingMsg);
                else
                    break;
            }

            return ret;
        }
    }
}
