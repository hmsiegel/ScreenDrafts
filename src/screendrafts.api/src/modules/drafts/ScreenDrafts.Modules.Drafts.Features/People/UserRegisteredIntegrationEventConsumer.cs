namespace ScreenDrafts.Modules.Drafts.Features.People;

internal sealed class UserRegisteredIntegrationEventConsumer(
  ISender sender,
  ILogger<UserRegisteredIntegrationEventConsumer> logger,
  IPersonRepository personRepository
) : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
  private readonly ISender _sender = sender;
  private readonly IPersonRepository _personRepository = personRepository;
  private readonly ILogger<UserRegisteredIntegrationEventConsumer> _logger = logger;

  public override async Task Handle(
    UserRegisteredIntegrationEvent integrationEvent,
    CancellationToken cancellationToken = default
  )
  {
    var person = await _personRepository.GetByUserIdAsync(
      integrationEvent.UserId,
      cancellationToken
    );

    var personPublicId = person?.PublicId;

    if (personPublicId is null)
    {
      var result = await _sender.Send(
        new CreatePersonCommand
        {
          FirstName = integrationEvent.FirstName,
          LastName = integrationEvent.LastName,
          UserId = integrationEvent.UserId,
        },
        cancellationToken
      );

      if (result.IsFailure)
      {
        PeogleLoggingMessages.PersonAlreadyExists(_logger, integrationEvent.Id);
        return;
      }

      personPublicId = result.Value;
    }

    if (integrationEvent.IsDrafter)
    {
      await CreateDrafterAsync(personPublicId, cancellationToken);
    }
  }

  private async Task CreateDrafterAsync(string personPublicId, CancellationToken cancellationToken)
  {
    var result = await _sender.Send(new CreateDrafterCommand(personPublicId), cancellationToken);

    if (
      result.IsFailure
      && result.Errors[0] != DrafterErrors.AlreadyExistsForPerson(personPublicId)
    )
    {
      throw new ScreenDraftsException(
        $"Failed to create drafter for person {personPublicId}: {result.Errors[0].Description}"
      );
    }
  }
}
