using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Pages;
public sealed class TechnicianProfilePage(IWebDriver driver, Settings settings) {
 public void Publish() {
  driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/') + "/tecnico/perfil");
  var wait=DriverFactory.Wait(driver); var description=wait.Until(d=>d.FindElement(By.Name("descripcion"))); description.Clear(); description.SendKeys("Profesional de pruebas con experiencia en reparación y mantenimiento de instalaciones residenciales.");
  foreach(var legend in new[]{"Especialidades", "Sectores que atiendes"}) {
   var group=wait.Until(d=>d.FindElements(By.CssSelector("fieldset.check-group")).FirstOrDefault(x=>x.Text.Contains(legend) && x.FindElements(By.CssSelector("input[type=checkbox]")).Count>0));
   if(group is null) throw new InvalidOperationException("No hay catálogos activos en la interfaz. Ejecuta scripts/sql/LoadInitialCatalogs.sql antes de las pruebas.");
   var label=group.FindElements(By.CssSelector("label.check-chip")).First(); label.Click();
  }
  driver.FindElement(By.XPath("//button[normalize-space()='Guardar perfil']")).Click();
  wait.Until(d=>d.FindElements(By.CssSelector(".tag--success")).Any(e=>e.Displayed && e.Text.Contains("Perfil publicado")));
 }
}
