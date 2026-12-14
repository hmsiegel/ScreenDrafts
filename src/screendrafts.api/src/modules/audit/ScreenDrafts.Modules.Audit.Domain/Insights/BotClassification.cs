namespace ScreenDrafts.Modules.Audit.Domain.Insights;

public sealed record BotClassification(BotCategory Category, string Name)
{
  public bool IsBot => Category != BotCategory.LikelyHuman;
}
