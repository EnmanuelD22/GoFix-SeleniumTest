using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Pages;
public sealed class LoginPage(IWebDriver driver, Settings settings) {
 public void Open() { driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/') + "/acceso"); DriverFactory.Wait(driver).Until(d => d.FindElement(By.Name("correo")).Displayed); }
 public void Fill(string email, string password) { var e = driver.FindElement(By.Name("correo")); e.Clear(); e.SendKeys(email); var p = driver.FindElement(By.Name("contrasena")); p.Clear(); p.SendKeys(password); }
 public void SubmitEmptyForValidation() => driver.FindElement(By.CssSelector("form button[type=submit]")).Click();
 public async Task SubmitAsync() {
  for (var attempt=0; attempt<3; attempt++) {
   await RateLimiter.AcquireAsync(); driver.FindElement(By.CssSelector("form button[type=submit]")).Click();
   var outcome = DriverFactory.Wait(driver).Until(d => {
    if (new Uri(d.Url).AbsolutePath != "/acceso") return "ok";
    var alert=d.FindElements(By.CssSelector("[role=alert]")).FirstOrDefault(e=>e.Displayed);
    return alert?.Text;
   });
   if (outcome is null || !outcome.Contains("demasiados intentos",StringComparison.OrdinalIgnoreCase)) return;
   if (attempt==2) throw new InvalidOperationException("El servidor mantuvo el límite de peticiones después de tres intentos.");
   await Task.Delay(TimeSpan.FromSeconds(61));
  }
 }
}
