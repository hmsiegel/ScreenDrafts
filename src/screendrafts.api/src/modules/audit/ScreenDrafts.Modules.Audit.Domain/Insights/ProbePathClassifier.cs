namespace ScreenDrafts.Modules.Audit.Domain.Insights;

/// <summary>
/// Spots requests for files a scanner hopes a careless site left behind: dotfiles, config and
/// backup files, database dumps, credential files and CMS admin paths. None exist on this site.
/// </summary>
public static class ProbePathClassifier
{
  private static readonly HashSet<string> _extensions = new(StringComparer.OrdinalIgnoreCase)
  {
    "env",
    "bak",
    "save",
    "old",
    "orig",
    "swp",
    "sql",
    "gz",
    "tgz",
    "zip",
    "rar",
    "7z",
    "tar",
    "inc",
    "properties",
    "tfvars",
    "tfstate",
    "ini",
    "conf",
    "cfg",
    "yml",
    "yaml",
    "toml",
    "pem",
    "key",
    "php",
    "asp",
    "aspx",
    "jsp",
    "cgi",
    "log",
  };

  private static readonly HashSet<string> _words = new(StringComparer.OrdinalIgnoreCase)
  {
    "aws",
    "gcp",
    "azure",
    "credential",
    "credentials",
    "secret",
    "secrets",
    "backup",
    "backups",
    "terraform",
    "config",
    "configs",
    "phpmyadmin",
    "wp",
    "wordpress",
    "cgi-bin",
    "htaccess",
  };

  private static readonly char[] _wordSeparators = ['-', '_', '.'];

  public static bool IsProbe(string? path)
  {
    if (string.IsNullOrWhiteSpace(path))
    {
      return false;
    }

    var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    foreach (var segment in segments)
    {
      if (segment[0] == '.' && !segment.Equals(".well-known", StringComparison.OrdinalIgnoreCase))
      {
        return true;
      }

      if (
        segment.Split(_wordSeparators, StringSplitOptions.RemoveEmptyEntries).Any(_words.Contains)
      )
      {
        return true;
      }
    }

    if (segments.Length == 0)
    {
      return false;
    }

    var last = segments[^1];
    var dot = last.AsSpan().LastIndexOf('.');

    return dot > 0 && _extensions.Contains(last[(dot + 1)..]);
  }
}
