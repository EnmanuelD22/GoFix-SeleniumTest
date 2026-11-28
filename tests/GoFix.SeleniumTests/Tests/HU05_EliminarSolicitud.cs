using GoFix.SeleniumTests.Infrastructure;
using GoFix.SeleniumTests.Pages;
using GoFix.SeleniumTests.Reporting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
namespace GoFix.SeleniumTests.Tests;
[TestFixture, NonParallelizable, Category("HU-05")]
public sealed class HU05_EliminarSolicitud {
 private Settings settings=null!; private IWebDriver driver=null!; private readonly string only=TestData.UniqueEmail("ultima");
 private readonly string[] urls=new string[5]; private readonly string[] names={"Eliminar feliz", "Conservar solicitud", "Cancelar solicitud prueba", "Solicitud privada eliminar", "Última solicitud prueba"};
 private static async Task Login(IWebDriver d,Settings s,string email) { var l=new LoginPage(d,s); l.Open(); l.Fill(email,Accounts.Password); await l.SubmitAsync(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath!="/acceso"); }
 private static string Create(IWebDriver d,string title) { var t=new TechnicianDetailPage(d); t.Open(); t.Request(); var f=new RequestFormPage(d); f.WaitForForm(); f.Fill(title,"Descripción válida para las pruebas de eliminación.","Calle de pruebas número 123",DateTime.Now.AddDays(4)); f.Submit(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath.StartsWith("/solicitudes/")); new RequestDetailPage(d).Wait(); return d.Url; }
 [OneTimeSetUp] public async Task Prepare() { settings=Settings.Load(); using var d=DriverFactory.Create(settings);
  var r=new RegisterPage(d,settings); r.Open(); r.Fill("Cliente última solicitud","+18095550100",only,Accounts.Password,"cliente"); await r.SubmitAsync(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath=="/acceso" && x.Url.Contains("registro=ok"));
  await Login(d,settings,only); urls[4]=Create(d,names[4]); d.Manage().Cookies.DeleteAllCookies();
  await Login(d,settings,Accounts.Main); for(var i=0;i<3;i++) urls[i]=Create(d,names[i]); d.Manage().Cookies.DeleteAllCookies();
  await Login(d,settings,Accounts.Other); urls[3]=Create(d,names[3]);
 }
 [SetUp] public void Start(){Report.Begin();driver=DriverFactory.Create(settings);}
 [TearDown] public void Stop(){try{Report.Finish(driver);}finally{driver?.Quit();}}
 private void Step(string t,string n)=>Report.Step(driver,t,n);
 private void Detail(int n){driver.Navigate().GoToUrl(urls[n]);new RequestDetailPage(driver).Wait();}
 private void WaitList(string role) { var path=role=="tecnico"?"/tecnico/solicitudes":"/cliente/solicitudes"; driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+path); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("section[aria-labelledby='lista-title'][aria-busy='false'] [role=status] strong")).Any()); }
 [Test,Category("CP-01"),Description("Eliminar solicitud pendiente propia")]
 public async Task HU05_CP01_EliminarPendiente() { await Login(driver,settings,Accounts.Main); Detail(0); var dialog=new RequestDetailPage(driver).OpenDelete(); Assert.That(dialog.Text,Does.Contain("¿Eliminar esta solicitud?").And.Contain("Confirmar eliminación").And.Contain("Conservar solicitud")); Step("Diálogo de confirmación","dialogo"); dialog.FindElement(By.XPath(".//button[normalize-space()='Confirmar eliminación']")).Click(); DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath=="/cliente/solicitudes"); WaitList("cliente"); Assert.That(driver.PageSource,Does.Not.Contain(names[0])); Step("Solicitud retirada del cliente","cliente"); driver.Manage().Cookies.DeleteAllCookies(); await Login(driver,settings,Accounts.Technician); WaitList("tecnico"); Assert.That(driver.PageSource,Does.Not.Contain(names[0])); Step("Solicitud retirada del técnico","tecnico"); }
 [Test,Category("CP-02"),Description("Conservar, cancelar y proteger solicitudes")]
 public async Task HU05_CP02_ConservarYProteger() { await Login(driver,settings,Accounts.Main); Detail(1); var dialog=new RequestDetailPage(driver).OpenDelete(); dialog.FindElement(By.XPath(".//button[normalize-space()='Conservar solicitud']")).Click(); WaitList("cliente"); Assert.That(driver.PageSource,Does.Contain(names[1])); Step("Conservar mantiene la solicitud","conservar"); Detail(2); new RequestDetailPage(driver).Cancel("Cancelación solicitada para prueba de protección."); Assert.That(driver.FindElements(By.XPath("//button[normalize-space()='Eliminar solicitud']")),Is.Empty); WaitList("cliente"); Assert.That(driver.PageSource,Does.Contain(names[2])); Step("Cancelada permanece sin opción eliminar","cancelada"); driver.Navigate().GoToUrl(urls[3]); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).Any(e=>e.Displayed)); Assert.That(driver.PageSource,Does.Not.Contain(names[3])); Assert.That(driver.FindElements(By.XPath("//button[normalize-space()='Eliminar solicitud']")),Is.Empty); Step("Solicitud ajena protegida","ajena"); driver.Manage().Cookies.DeleteAllCookies(); driver.Navigate().GoToUrl(urls[1]); DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath=="/acceso"); Step("Sin sesión exige acceso","sin_sesion"); }
 [Test,Category("CP-03"),Description("Doble confirmación y eliminación de la última solicitud")]
 public async Task HU05_CP03_DobleConfirmacionYUltima() { await Login(driver,settings,only); Detail(4); var dialog=new RequestDetailPage(driver).OpenDelete(); var button=dialog.FindElement(By.XPath(".//button[normalize-space()='Confirmar eliminación']")); Step("Confirmación de última solicitud","dialogo"); new Actions(driver).DoubleClick(button).Perform(); DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath=="/cliente/solicitudes"); WaitList("cliente"); Assert.That(driver.PageSource,Does.Contain("Todavía no tienes solicitudes")); Assert.That(driver.FindElements(By.CssSelector("[role=alert]")).Where(x=>x.Displayed),Is.Empty); Step("Una eliminación y listado vacío","vacio"); Assert.Ignore("La UI exige fecha futura al crear y al modificar; no permite preparar una solicitud con fecha preferida vencida sin esperar al vencimiento."); }
}
