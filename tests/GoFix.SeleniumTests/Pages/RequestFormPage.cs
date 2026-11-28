using GoFix.SeleniumTests.Infrastructure;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
namespace GoFix.SeleniumTests.Pages;
public sealed class RequestFormPage(IWebDriver driver) {
 public void WaitForForm() => DriverFactory.Wait(driver).Until(d=>d.FindElement(By.Name("titulo")).Displayed);
 public void Set(string name,string value) { var e=driver.FindElement(By.Name(name)); e.Clear(); e.SendKeys(value); }
 public void Fill(string title,string description,string address,DateTime date) {
  foreach (var name in new[]{"especialidadId","sectorId"}) { var select=new SelectElement(driver.FindElement(By.Name(name))); var option=select.Options.First(x=>!string.IsNullOrEmpty(x.GetDomAttribute("value"))); select.SelectByValue(option.GetDomAttribute("value")); }
  Set("titulo",title); Set("descripcion",description); Set("direccion",address);
  ((IJavaScriptExecutor)driver).ExecuteScript("const e=arguments[0]; const s=Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value').set; s.call(e,arguments[1]); e.dispatchEvent(new Event('input',{bubbles:true})); e.dispatchEvent(new Event('change',{bubbles:true}));",driver.FindElement(By.Name("fechaPreferida")),date.ToString("yyyy-MM-ddTHH:mm"));
 }
 public void SetDate(DateTime date) => ((IJavaScriptExecutor)driver).ExecuteScript("const e=arguments[0];const s=Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value').set;s.call(e,arguments[1]);e.dispatchEvent(new Event('input',{bubbles:true}));e.dispatchEvent(new Event('change',{bubbles:true}));",driver.FindElement(By.Name("fechaPreferida")),date.ToString("yyyy-MM-ddTHH:mm"));
 public void Submit() => driver.FindElement(By.CssSelector("form.requests-form button[type=submit]")).Click();
 public bool Valid(string name) => (bool)((IJavaScriptExecutor)driver).ExecuteScript("return arguments[0].checkValidity()",driver.FindElement(By.Name(name)));
}
