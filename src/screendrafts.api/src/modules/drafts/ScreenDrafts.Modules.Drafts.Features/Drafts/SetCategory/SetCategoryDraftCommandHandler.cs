namespace ScreenDrafts.Modules.Drafts.Features.Drafts.SetCategory;

internal sealed class SetCategoryDraftCommandHandler(
  IDraftRepository draftRepository,
  ICategoryRepository categoryRepository
) : ICommandHandler<SetCategoryDraftCommand>
{
  private readonly IDraftRepository _draftRepository = draftRepository;
  private readonly ICategoryRepository _categoryRepository = categoryRepository;

  public async Task<Result> Handle(
    SetCategoryDraftCommand request,
    CancellationToken cancellationToken
  )
  {
    var draft = await _draftRepository.GetDraftByPublicId(request.DraftId, cancellationToken);

    if (draft is null)
    {
      return Result.Failure(DraftErrors.NotFound(request.DraftId));
    }

    var category = await _categoryRepository.GetByPublicIdAsync(
      request.CategoryId,
      cancellationToken
    );

    if (category is null)
    {
      return Result.Failure(CategoryErrors.NotFound(request.CategoryId));
    }

    var result = draft.AddCategory(category);

    if (result.IsFailure)
    {
      return Result.Failure(result.Errors);
    }

    _draftRepository.Update(draft);

    return Result.Success(result);
  }
}
