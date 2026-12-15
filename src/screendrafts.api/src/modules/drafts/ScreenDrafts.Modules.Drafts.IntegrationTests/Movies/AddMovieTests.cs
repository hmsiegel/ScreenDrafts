using ScreenDrafts.Modules.Drafts.Features.Movies.Add;

namespace ScreenDrafts.Modules.Drafts.IntegrationTests.Movies;

public sealed class AddMovieTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  [Fact]
  public async Task AddMovie_WithValidData_ShouldReturnImdbIdAsync()
  {
    // Arrange
    var command = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = Faker.Random.Words(3),
      MediaType = MediaType.Movie,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().Be(command.PublicId);
  }

  [Fact]
  public async Task AddMovie_WithEmptyTitle_ShouldReturnErrorAsync()
  {
    // Arrange
    var command = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = string.Empty,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsFailure.Should().BeTrue();
    result.Errors.Should().NotBeEmpty();
  }

  [Fact]
  public async Task AddMovie_WithEmptyImdbId_ShouldReturnErrorAsync()
  {
    // Arrange
    var command = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      ImdbId = string.Empty,
      Title = Faker.Random.Words(3),
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsFailure.Should().BeTrue();
    result.Errors.Should().NotBeEmpty();
  }

  [Fact]
  public async Task AddMovie_WithEmptyId_ShouldReturnErrorAsync()
  {
    // Arrange
    var command = new AddMovieCommand
    {
      Id = Guid.Empty,
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = Faker.Random.Words(3),
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsFailure.Should().BeTrue();
    result.Errors.Should().NotBeEmpty();
  }

  [Fact]
  public async Task AddMovie_WithDuplicatePublicId_ShouldReturnErrorAsync()
  {
    // Arrange
    var publicId = $"m_{Faker.Random.AlphaNumeric(15)}";
    var firstCommand = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = publicId,
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = Faker.Random.Words(3),
      MediaType = MediaType.Movie,
    };

    // Add movie first time
    await Sender.Send(firstCommand, TestContext.Current.CancellationToken);

    // Try to add movie again with same Public ID
    var secondCommand = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = publicId,
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = Faker.Random.Words(3),
      MediaType = MediaType.Movie,
    };

    // Act
    var result = await Sender.Send(secondCommand, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsFailure.Should().BeTrue();
    result.Errors.Should().NotBeEmpty();
    result.Errors[0].Should().Be(MovieErrors.MovieAlreadyExists(publicId));
  }

  [Fact]
  public async Task AddMovie_WithMultipleDifferentMovies_ShouldSucceedAsync()
  {
    // Arrange
    var command1 = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = "The Shawshank Redemption",
      TmdbId = Faker.Random.Number(100000, 999999),
      MediaType = MediaType.Movie,
    };

    var command2 = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = "The Godfather",
      TmdbId = Faker.Random.Number(100000, 999999),
      MediaType = MediaType.Movie,
    };

    var command3 = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = "The Dark Knight",
      TmdbId = Faker.Random.Number(100000, 999999),
      MediaType = MediaType.Movie,
    };

    // Act
    var result1 = await Sender.Send(command1, TestContext.Current.CancellationToken);
    var result2 = await Sender.Send(command2, TestContext.Current.CancellationToken);
    var result3 = await Sender.Send(command3, TestContext.Current.CancellationToken);

    // Assert
    result1.IsSuccess.Should().BeTrue();
    result1.Value.Should().Be(command1.PublicId);

    result2.IsSuccess.Should().BeTrue();
    result2.Value.Should().Be(command2.PublicId);

    result3.IsSuccess.Should().BeTrue();
    result3.Value.Should().Be(command3.PublicId);

    // All public IDs should be different
    result1.Value.Should().NotBe(result2.Value);
    result2.Value.Should().NotBe(result3.Value);
    result3.Value.Should().NotBe(result1.Value);
  }

  [Fact]
  public async Task AddMovie_WithValidImdbIdFormat_ShouldSucceedAsync()
  {
    // Arrange
    var command = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt0111161", // Shawshank Redemption's actual IMDB ID
      Title = "The Shawshank Redemption",
      MediaType = MediaType.Movie,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().Be(command.PublicId);
  }

  [Fact]
  public async Task AddMovie_WithLongTitle_ShouldSucceedAsync()
  {
    // Arrange
    var longTitle = Faker.Lorem.Sentence(50); // Generate a very long title
    var command = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = longTitle,
      MediaType = MediaType.Movie,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().Be(command.PublicId);
  }

  [Fact]
  public async Task AddMovie_WithSpecialCharactersInTitle_ShouldSucceedAsync()
  {
    // Arrange
    var command = new AddMovieCommand
    {
      Id = Guid.NewGuid(),
      PublicId = $"m_{Faker.Random.AlphaNumeric(15)}",
      ImdbId = "tt" + Faker.Random.Number(1000000, 9999999),
      Title = "Movie: The Return - Part II (2024) [Extended Edition]",
      MediaType = MediaType.Movie,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().Be(command.PublicId);
  }
}
