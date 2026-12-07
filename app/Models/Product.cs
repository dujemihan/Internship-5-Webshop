using app.Models.Enums;

namespace app.Models
{
    internal sealed class Product : Entity
    {
        public required Category Category { get; init; }
        public required string Name { get; init; }
        public required decimal Price { get; init; }
        public required int QuantityAvailable { get; init; }

        public override string ToString() =>
            $"{base.ToString()} {Name} | {Category.GetDisplayName()} | {Price:C2} | na stanju: {QuantityAvailable}";
    }
}
