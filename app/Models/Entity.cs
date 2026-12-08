namespace app.Models
{
    internal abstract class Entity : IAuditable
    {
        public Guid Guid { get; init; } = Guid.NewGuid();
        public DateTime CreationTime { get; init; } = DateTime.Now;
        public DateTime ModificationTime
        {
            get;
            set => field = DateTime.Now;
        } = DateTime.Now;

        public string GetShortGuid()
        {
            return Guid.ToString()[..8];
        }

        public override string ToString() =>
            $"[{GetShortGuid()}]";
    }
}
