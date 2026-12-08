namespace app.Models
{
    internal interface IAuditable
    {
        public Guid Guid { get; }
        public DateTime CreationTime { get; }
        public DateTime ModificationTime { get; }
        public string GetShortGuid();
        public void MarkModified();
    }
}
