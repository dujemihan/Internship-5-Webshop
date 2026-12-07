using app.Models.Enums;

namespace app.Models
{
    internal class Order : Entity
    {
        public required string CustomerName { get; init; }
        public Dictionary<Product, int> Products { get; set; } = [];
        public OrderStatus Status { get; set; } = OrderStatus.Processing;

        public override string ToString()
        {
            decimal subtotal = 0.0m;
            int count = 0;

            foreach (var product in Products)
            {
                subtotal += product.Key.Price * product.Value;
                count++;
            }

            return $"{base.ToString()} {CustomerName} | {count} stavke | {subtotal:C2} | {CreationTime:D} | {Status.GetDisplayName()}";
        }
    }
}
