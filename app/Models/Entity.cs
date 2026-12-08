namespace app.Models
{
    internal abstract class Entity : IAuditable
    {
        public Guid Guid { get; } = Guid.NewGuid();
        public DateTime CreationTime { get; } = DateTime.Now;
        public DateTime ModificationTime { get; private set; } = DateTime.Now;

        public string GetShortGuid()
        {
            return Guid.ToString()[..8];
        }

        public void MarkModified() => ModificationTime = DateTime.Now;

        public override string ToString() =>
            $"[{GetShortGuid()}]";
    }
}
