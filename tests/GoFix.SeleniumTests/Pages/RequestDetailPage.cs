using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Pages;
public sealed class RequestDetailPage(IWebDriver driver) {
 public void Wait() => DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector(".request-detail")).Any(e=>e.Displayed));
 public void Edit() { driver.FindElement(By.LinkText("Editar solicitud")).Click(); new RequestFormPage(driver).WaitForForm(); }
 public void Cancel(string reason) { driver.FindElement(By.XPath("//button[normalize-space()='Cancelar solicitud']")).Click(); var dialog=DriverFactory.Wait(driver).Until(d=>d.FindElement(By.CssSelector("dialog[open]"))); dialog.FindElement(By.Name("motivo")).SendKeys(reason); dialog.FindElement(By.CssSelector("button[type=submit]")).Click(); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector(".request-detail__status")).Any(e=>e.Text.Contains("Cancelada"))); }
 public IWebElement OpenDelete() { driver.FindElement(By.XPath("//button[normalize-space()='Eliminar solicitud']")).Click(); return DriverFactory.Wait(driver).Until(d=>d.FindElement(By.CssSelector("dialog[open]"))); }
 public void Delete() { driver.FindElement(By.XPath("//button[normalize-space()='Eliminar solicitud']")).Click(); DriverFactory.Wait(driver).Until(d=>d.FindElement(By.CssSelector("dialog[open]"))).FindElement(By.XPath(".//button[normalize-space()='Confirmar eliminación']")).Click(); DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath=="/cliente/solicitudes"); }
}
