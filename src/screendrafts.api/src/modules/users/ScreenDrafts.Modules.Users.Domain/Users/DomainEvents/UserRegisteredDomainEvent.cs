namespace ScreenDrafts.Modules.Users.Domain.Users.DomainEvents;

public sealed class UserRegisteredDomainEvent(Guid UserId, bool isDrafter) : DomainEvent
{
  public Guid UserId { get; } = UserId;
  public bool IsDrafter { get; } = isDrafter;
}
