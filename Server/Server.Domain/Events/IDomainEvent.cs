namespace Server.Domain.Events;

public interface IDomainEvent
{
  DateTime DateOccurred { get; }
}
