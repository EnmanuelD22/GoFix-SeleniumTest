using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
namespace GoFix.SeleniumTests.Infrastructure;
public static class DriverFactory {
 public static IWebDriver Create(Settings settings) {
  if (settings.Browser.Equals("Edge", StringComparison.OrdinalIgnoreCase)) {
   var options = new EdgeOptions { AcceptInsecureCertificates = true };
   options.AddArgument("--window-size=1440,900"); if (settings.Headless) options.AddArgument("--headless=new");
   return new EdgeDriver(options);
  }
  if (!settings.Browser.Equals("Chrome", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Navegador admitido: Chrome o Edge");
  var chrome = new ChromeOptions { AcceptInsecureCertificates = true };
  chrome.AddArgument("--window-size=1440,900"); if (settings.Headless) chrome.AddArgument("--headless=new");
  return new ChromeDriver(chrome);
 }
 public static WebDriverWait Wait(IWebDriver driver) => new(driver, TimeSpan.FromSeconds(20));
}
