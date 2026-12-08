using app.Models.Enums;

namespace app.Models
{
    internal class Order : Entity
    {
        public required string CustomerName { get; init; }
        public Dictionary<Product, int> Items { get; set; } = [];
        public OrderStatus Status { get; set; } = OrderStatus.Processing;

        public override string ToString()
        {
            decimal subtotal = 0.0m;
            int count = 0;

            foreach (var item in Items)
            {
                subtotal += item.Key.Price * item.Value;
                count++;
            }

            return $"{base.ToString()} {CustomerName} | {count} stavke | {subtotal:C2} | {CreationTime:d} | {Status.GetDisplayName()}";
        }
    }
}
