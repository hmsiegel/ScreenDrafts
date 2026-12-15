using ScreenDrafts.Modules.Audit.Domain.Insights;

namespace ScreenDrafts.Modules.Audit.IntegrationTests.Insights;

public sealed class ProbePathClassifierTests
{
  [Theory]
  [InlineData("/.env")]
  [InlineData("/.env_copy")]
  [InlineData("/BE/.env")]
  [InlineData("/.aws/credentials.bak")]
  [InlineData("/config.json.save")]
  [InlineData("/config/runtime-env.js")]
  [InlineData("/terraform.tfvars.bak")]
  [InlineData("/aws_sdk_settings.php")]
  [InlineData("/aws-config.js")]
  [InlineData("/db.sql.gz")]
  [InlineData("/backups/database.sql")]
  [InlineData("/database_credentials.inc")]
  [InlineData("/gcp-credentials.json")]
  [InlineData("/config.properties")]
  [InlineData("/wp-config-sample.php")]
  [InlineData("/wp-admin/setup-config.php")]
  public void IsProbe_ScannerPaths_ReturnsTrue(string path)
  {
    ProbePathClassifier.IsProbe(path).Should().BeTrue();
  }

  [Theory]
  [InlineData("/")]
  [InlineData("/about")]
  [InlineData("/media")]
  [InlineData("/cast-crew")]
  [InlineData("/cast-crew/6479509")]
  [InlineData("/media/m_abc123")]
  [InlineData("/drafts/d_abc/results")]
  [InlineData("/robots.txt")]
  [InlineData("/sitemap.xml")]
  [InlineData("/site.webmanifest")]
  [InlineData("/.well-known/security.txt")]
  [InlineData("/drawings")]
  [InlineData("")]
  [InlineData(null)]
  public void IsProbe_SitePaths_ReturnsFalse(string? path)
  {
    ProbePathClassifier.IsProbe(path).Should().BeFalse();
  }
}
