using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ScreenDrafts.Modules.Users.Features.Users.RegisterDrafter;

internal sealed record RegisterDrafterRequest
{
  public string FirstName { get; init; } = default!;
  public string LastName { get; init; } = default!;
  public string? MiddleName { get; init; }
}

public sealed record RegisterDrafterCommand : ICommand<RegisterDrafterResponse>
{
  public string FirstName { get; init; } = default!;
  public string LastName { get; init; } = default!;
  public string? MiddleName { get; init; }
}

public sealed record RegisterDrafterResponse(string UserPublicId, string Email);

internal sealed class Validator : AbstractValidator<RegisterDrafterCommand>
{
  public Validator()
  {
    RuleFor(x => x.FirstName).NotEmpty().MaximumLength(FirstName.MaxLength);
    RuleFor(x => x.LastName).NotEmpty().MaximumLength(LastName.MaxLength);
  }
}

internal sealed class RegisterDrafterCommandHandler(
  IUserRepository userRepository,
  IIdentityProviderService identityProviderService,
  IPublicIdGenerator publicIdGenerator,
  IDbConnectionFactory dbConnectionFactory
) : ICommandHandler<RegisterDrafterCommand, RegisterDrafterResponse>
{
  private readonly IUserRepository _userRepository = userRepository;
  private readonly IIdentityProviderService _identityProviderService = identityProviderService;
  private readonly IPublicIdGenerator _publicIdGenerator = publicIdGenerator;
  private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

  public async Task<Result<RegisterDrafterResponse>> Handle(
    RegisterDrafterCommand request,
    CancellationToken cancellationToken
  )
  {
    var firstName = FirstName.Create(request.FirstName.Trim());
    var lastName = LastName.Create(request.LastName.Trim());

    if (firstName.IsFailure || lastName.IsFailure)
    {
      return Result.Failure<RegisterDrafterResponse>(UserErrors.InvalidName);
    }

    var email = Email.Create(PlaceholderAddress(firstName.Value.Value!, lastName.Value.Value!));

    if (email.IsFailure)
    {
      return Result.Failure<RegisterDrafterResponse>(email.Errors[0]);
    }

    if (
      !await _userRepository.IsEmailUniqueAsync(email.Value, cancellationToken)
      || await NameExistsAsync(firstName.Value.Value!, lastName.Value.Value!, cancellationToken)
    )
    {
      return Result.Failure<RegisterDrafterResponse>(
        UserErrors.DrafterAlreadyRegistered($"{firstName.Value.Value} {lastName.Value.Value}")
      );
    }

    var publicId = _publicIdGenerator.GeneratePublicId(PublicIdPrefixes.User);

    var identity = await _identityProviderService.RegisterUserAsync(
      new UserModel(
        email.Value.Value!,
        ThrowawayPassword(),
        firstName.Value.Value!,
        lastName.Value.Value!,
        publicId
      ),
      cancellationToken
    );

    if (identity.IsFailure)
    {
      return Result.Failure<RegisterDrafterResponse>(identity.Errors[0]);
    }

    var user = User.Create(
      email: email.Value,
      firstName: firstName.Value,
      lastName: lastName.Value,
      identityId: identity.Value,
      publicId: publicId,
      middleName: request.MiddleName,
      isDrafter: true
    );

    if (user.IsFailure)
    {
      return Result.Failure<RegisterDrafterResponse>(user.Errors[0]);
    }

    _userRepository.Add(user.Value);

    return new RegisterDrafterResponse(publicId, email.Value.Value!);
  }

  private async Task<bool> NameExistsAsync(
    string firstName,
    string lastName,
    CancellationToken cancellationToken
  )
  {
    await using var connection = await _dbConnectionFactory.OpenConnectionAsync(cancellationToken);

    const string sql = """
      SELECT EXISTS(
        SELECT 1
        FROM users.users
        WHERE lower(first_name) = lower(@FirstName)
          AND lower(last_name) = lower(@LastName)
      )
      """;

    return await connection.ExecuteScalarAsync<bool>(
      new CommandDefinition(
        sql,
        new { FirstName = firstName, LastName = lastName },
        cancellationToken: cancellationToken
      )
    );
  }

  // Ryan O'Neil-Peña -> ryanoneilpena@screendrafts.fake
  private static string PlaceholderAddress(string firstName, string lastName)
  {
    var local = new string([
      .. $"{firstName}{lastName}"
        .Normalize(NormalizationForm.FormD)
        .Where(char.IsAsciiLetterOrDigit),
    ]).ToLower(CultureInfo.InvariantCulture);

    // A name with no Latin letters still needs a unique address.
    if (local.Length == 0)
    {
      local = $"drafter{RandomNumberGenerator.GetHexString(8, lowercase: true)}";
    }

    return $"{local}@{PlaceholderEmail.Domain}";
  }

  // Nobody ever sees or types this. The drafter sets their own when they claim the account.
  // The suffix satisfies any upper/lower/digit/symbol policy on the realm.
  private static string ThrowawayPassword() =>
    $"{Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))}aA1!";
}

internal sealed class Endpoint
  : ScreenDraftsEndpoint<RegisterDrafterRequest, RegisterDrafterResponse>
{
  public override void Configure()
  {
    Post(UserRoutes.RegisterDrafter);
    Description(x =>
    {
      x.WithTags(UsersOpenApi.Tags.Users)
        .WithName(UsersOpenApi.Names.Users_RegisterDrafter)
        .Produces<RegisterDrafterResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status409Conflict);
    });
    Policies(Features.Permissions.UsersManage);
  }

  public override async Task HandleAsync(RegisterDrafterRequest req, CancellationToken ct)
  {
    var command = new RegisterDrafterCommand
    {
      FirstName = req.FirstName,
      LastName = req.LastName,
      MiddleName = req.MiddleName,
    };

    var result = await Sender.Send(command, ct);

    await this.SendOkAsync(result, ct);
  }
}

internal sealed class Summary : FastEndpoints.Summary<Endpoint>
{
  public Summary()
  {
    Summary = "Register a drafter";
    Description =
      "Admin only. Creates an account with a placeholder email and makes the person a drafter.";
  }
}
