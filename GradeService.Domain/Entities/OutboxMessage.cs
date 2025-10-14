namespace GradeService.Domain.Entities;

public class OutboxMessage : BaseEntity<int>
{
    public string MessageType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; }
    public OutboxMessageStatus Status { get; set; }
    public int RetryCount { get; set; }
    public string? ErrorMessage { get; set; }
}

public enum OutboxMessageStatus
{
    Pending,
    Processing,
    Processed,
    Failed,
}
