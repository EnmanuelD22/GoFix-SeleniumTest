using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Pages;
public sealed class TechnicianDetailPage(IWebDriver driver) {
 public void Open() { driver.Navigate().GoToUrl(Accounts.TechnicianUrl); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector(".profile-card")).Any(e=>e.Displayed)); }
 public void Request() => DriverFactory.Wait(driver).Until(d=>d.FindElements(By.LinkText("Solicitar servicio")).FirstOrDefault(e=>e.Displayed))!.Click();
}
