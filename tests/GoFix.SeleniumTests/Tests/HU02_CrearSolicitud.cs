using GoFix.SeleniumTests.Infrastructure;
using GoFix.SeleniumTests.Pages;
using GoFix.SeleniumTests.Reporting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
namespace GoFix.SeleniumTests.Tests;
[TestFixture, NonParallelizable, Category("HU-02")]
public sealed class HU02_CrearSolicitud {
 private IWebDriver driver=null!; private Settings settings=null!; private RequestFormPage form=null!;
 [SetUp] public void Start() { Report.Begin(); settings=Settings.Load(); driver=DriverFactory.Create(settings); form=new(driver); }
 [TearDown] public void Stop() { try { Report.Finish(driver); } finally { driver?.Quit(); } }
 private void Step(string text,string name)=>Report.Step(driver,text,name);
 private async Task Login(string email) { var page=new LoginPage(driver,settings); page.Open(); page.Fill(email,Accounts.Password); await page.SubmitAsync(); DriverFactory.Wait(driver).Until(d=>!new Uri(d.Url).AbsolutePath.Equals("/acceso")); }
 private void OpenForm() { new TechnicianDetailPage(driver).Open(); new TechnicianDetailPage(driver).Request(); form.WaitForForm(); }
 private void WaitDetail() { DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath.StartsWith("/solicitudes/")); new RequestDetailPage(driver).Wait(); }
 private void GoList() { driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/cliente/solicitudes"); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("section[aria-labelledby='lista-title'][aria-busy='false']")).Any()); }
 private int Count() { GoList(); var text=driver.FindElement(By.CssSelector("section[aria-labelledby='lista-title'] [role=status] strong")).Text; return int.Parse(text.Split(' ')[0]); }
 private void Fill(string title,string description,string address) => form.Fill(title,description,address,DateTime.Now.AddDays(3));
 private static string Title()=>"Prueba solicitud " + Guid.NewGuid().ToString("N")[..10];
 [Test, Category("CP-01"), Description("Crear una solicitud desde la ficha del técnico")]
 public async Task HU02_CP01_CrearSolicitudPendiente() {
  await Login(Accounts.Main); var title=Title(); OpenForm(); Step("Dado el formulario de la ficha técnica","formulario"); Fill(title,"Descripción de una reparación doméstica para pruebas.","Calle de pruebas 123"); Step("Cuando se completan los datos","datos"); form.Submit(); WaitDetail();
  Assert.That(driver.PageSource,Does.Contain(title)); Assert.That(driver.PageSource,Does.Contain("Pendiente")); Step("Entonces se muestra el detalle pendiente","detalle"); GoList(); Assert.That(driver.PageSource,Does.Contain(title)); Step("La solicitud figura en el listado","lista");
 }
 [Test, Category("CP-02"), Description("Validación y acceso a la creación")]
 public async Task HU02_CP02_ValidacionYPermisos() {
  new TechnicianDetailPage(driver).Open(); new TechnicianDetailPage(driver).Request(); DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath=="/acceso"); Step("Sin sesión se solicita acceso","sin_sesion");
  await Login(Accounts.Technician); new TechnicianDetailPage(driver).Open(); Assert.That(driver.FindElements(By.LinkText("Solicitar servicio")),Is.Empty); Step("El técnico no puede solicitarse servicio","tecnico");
  driver.Manage().Cookies.DeleteAllCookies(); await Login(Accounts.Other); var before=Count(); OpenForm(); form.Submit(); Assert.That(form.Valid("titulo"),Is.False); Step("El formulario vacío se rechaza","vacio");
  Fill(Title(),"Descripción suficiente para probar fecha y validación.","Calle de pruebas 123"); form.Fill("Solicitud prueba fecha","Descripción suficiente para probar fecha y validación.","Calle de pruebas 123",DateTime.Now.AddDays(-1)); Assert.That(form.Valid("fechaPreferida"),Is.False);
  var sectors=new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElement(By.Name("sectorId"))); Assert.That(sectors.Options.Count(x=>!string.IsNullOrEmpty(x.GetDomAttribute("value"))),Is.EqualTo(1),"La lista solo contiene la cobertura configurada del técnico"); Step("Fecha pasada inválida y cobertura restringida","validacion"); Assert.That(Count(),Is.EqualTo(before));
 }
 [Test, Category("CP-03"), Description("Límites de campos y doble envío")]
 public async Task HU02_CP03_LimitesYEnvioDuplicado() {
  await Login(Accounts.Other); var before=Count();
  foreach(var test in new[]{(name:"titulo",min:10,max:120),(name:"descripcion",min:20,max:2000),(name:"direccion",min:10,max:300)}) {
   OpenForm(); Fill(Title(),"Descripción suficiente para comprobar el formulario.","Calle de pruebas 123"); form.Set(test.name,new string('a',test.min-1)); Assert.That(form.Valid(test.name),Is.False,test.name+" mínimo");
   form.Set(test.name,new string('a',test.max+1)); Assert.That(driver.FindElement(By.Name(test.name)).GetDomProperty("value").Length,Is.EqualTo(test.max),test.name+" máximo");
   foreach(var len in new[]{test.min,test.max}) { OpenForm(); Fill(Title(),"Descripción suficiente para comprobar el formulario.","Calle de pruebas 123"); form.Set(test.name,new string('a',len)); Assert.That(form.Valid(test.name),Is.True); form.Submit(); WaitDetail(); Assert.That(driver.PageSource,Does.Contain("Pendiente")); }
  }
  OpenForm(); Fill(new string(' ',10),"Descripción suficiente para comprobar el formulario.","Calle de pruebas 123"); form.Submit(); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).Any(x=>x.Displayed)); Assert.That(new Uri(driver.Url).AbsolutePath,Does.Contain("/nueva")); Step("Campos límite y título vacío tras recorte","limites");
  OpenForm(); var title=Title(); Fill(title,"Descripción suficiente para confirmar una sola solicitud.","Calle de pruebas 123"); var button=driver.FindElement(By.CssSelector("form.requests-form button[type=submit]")); new Actions(driver).DoubleClick(button).Perform(); WaitDetail(); Step("Doble pulsación","doble_envio"); GoList(); Assert.That(Count(),Is.EqualTo(before+7)); Assert.That(driver.FindElements(By.LinkText(title)).Count,Is.EqualTo(1)); Step("Una sola solicitud creada por doble pulsación","resultado");
 }
}
