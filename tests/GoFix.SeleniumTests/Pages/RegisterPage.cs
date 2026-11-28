using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Pages;
public sealed class RegisterPage(IWebDriver driver, Settings settings) {
 public void Open() { driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/') + "/registro"); DriverFactory.Wait(driver).Until(d => d.FindElement(By.Name("correo")).Displayed); }
 public void Fill(string name, string phone, string email, string password, string role) {
  driver.FindElement(By.CssSelector($"label:has(input[name='rol'][value='{role}'])")).Click();
  foreach (var pair in new Dictionary<string,string> { ["nombre"] = name, ["telefono"] = phone, ["correo"] = email, ["contrasena"] = password }) driver.FindElement(By.Name(pair.Key)).SendKeys(pair.Value);
 }
 public async Task SubmitAsync() {
  for (var attempt=0; attempt<3; attempt++) {
   await RateLimiter.AcquireAsync(); driver.FindElement(By.CssSelector("form button[type=submit]")).Click();
   var outcome=DriverFactory.Wait(driver).Until(d => new Uri(d.Url).AbsolutePath == "/acceso" ? "ok" : d.FindElements(By.CssSelector("[role=alert]")).FirstOrDefault(e=>e.Displayed)?.Text);
   if (outcome is null || !outcome.Contains("demasiados intentos",StringComparison.OrdinalIgnoreCase)) return;
   if (attempt==2) throw new InvalidOperationException("El servidor mantuvo el límite de peticiones después de tres intentos.");
   await Task.Delay(TimeSpan.FromSeconds(61));
  }
 }
}
