namespace Ordering.Data
{
    public class InboxMessage
    {
        public Guid MessageId { get; set; }
        public string Consumer { get; set; } = default!;
        public DateTime ProcessedOn { get; set; }
    }
}
