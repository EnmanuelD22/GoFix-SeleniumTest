using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Pages;
public sealed class RequestListPage(IWebDriver driver, Settings settings) {
 public void Open(string query="") { driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/cliente/solicitudes"+query); Wait(); }
 public void Wait() => DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("section[aria-labelledby='lista-title'][aria-busy='false'] [role=status] strong")).Any());
 public int Count => int.Parse(driver.FindElement(By.CssSelector("section[aria-labelledby='lista-title'] [role=status] strong")).Text.Split(' ')[0]);
 public IReadOnlyCollection<IWebElement> Cards => driver.FindElements(By.CssSelector(".request-list .request-card"));
 public void Filter(string state) { driver.FindElement(By.CssSelector("nav[aria-label='Filtrar por estado']")).FindElement(By.LinkText(state)).Click(); var wait=DriverFactory.Wait(driver); wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException)); wait.Until(d=>d.FindElements(By.CssSelector("nav[aria-label='Filtrar por estado'] a[aria-current='page']")).Any(e=>e.Text==state)); Wait(); }
}
