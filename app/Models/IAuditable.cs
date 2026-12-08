namespace app.Models
{
    internal interface IAuditable
    {
        public Guid Guid { get; init; }
        public DateTime CreationTime { get; init; }
        public DateTime ModificationTime { get; set; }
        public string GetShortGuid();
    }
}
