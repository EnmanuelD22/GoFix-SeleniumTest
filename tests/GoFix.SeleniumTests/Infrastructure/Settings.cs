using System.Text.Json;
namespace GoFix.SeleniumTests.Infrastructure;
public sealed class Settings {
 public string BaseUrl { get; set; } = "https://localhost:3000";
 public string Browser { get; set; } = "Chrome";
 public bool Headless { get; set; } = true;
 public static Settings Load() {
  var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
  var s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path)) ?? new();
  s.BaseUrl = Environment.GetEnvironmentVariable("GOFIX_SELENIUM_BASE_URL") ?? s.BaseUrl;
  s.Browser = Environment.GetEnvironmentVariable("GOFIX_SELENIUM_BROWSER") ?? s.Browser;
  if (bool.TryParse(Environment.GetEnvironmentVariable("GOFIX_SELENIUM_HEADLESS"), out var h)) s.Headless = h;
  return s;
 }
}
