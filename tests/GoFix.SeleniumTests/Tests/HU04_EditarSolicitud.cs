using GoFix.SeleniumTests.Infrastructure;
using GoFix.SeleniumTests.Pages;
using GoFix.SeleniumTests.Reporting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
namespace GoFix.SeleniumTests.Tests;
[TestFixture, NonParallelizable, Category("HU-04")]
public sealed class HU04_EditarSolicitud {
 private Settings settings=null!; private IWebDriver driver=null!;
 private readonly string[] urls=new string[4]; private readonly string[] titles={"Solicitud editar feliz", "Solicitud editar negativa", "Solicitud cancelar", "Solicitud editar limites"};
 private const string OriginalDescription="Descripción inicial válida para la visita y su revisión.";
 private const string OriginalAddress="Calle inicial número 123";
 private static async Task Login(IWebDriver d,Settings s,string email) { var l=new LoginPage(d,s); l.Open(); l.Fill(email,Accounts.Password); await l.SubmitAsync(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath!="/acceso"); }
 private static string Create(IWebDriver d,string title) { var tech=new TechnicianDetailPage(d); tech.Open(); tech.Request(); var f=new RequestFormPage(d); f.WaitForForm(); f.Fill(title,OriginalDescription,OriginalAddress,DateTime.Now.AddDays(4)); f.Submit(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath.StartsWith("/solicitudes/")); new RequestDetailPage(d).Wait(); return d.Url; }
 [OneTimeSetUp] public async Task Prepare() {
  settings=Settings.Load(); using var d=DriverFactory.Create(settings);
  await Login(d,settings,Accounts.Technician); d.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/tecnico/perfil");
  var group=DriverFactory.Wait(d).Until(x=>x.FindElements(By.CssSelector("fieldset.check-group")).FirstOrDefault(e=>e.Text.Contains("Sectores que atiendes") && e.FindElements(By.CssSelector("input[type=checkbox]")).Count>=2));
  if(group is null) throw new InvalidOperationException("Se requieren dos sectores activos del catálogo para probar cambio de sector.");
  var uncheckedOption=group.FindElements(By.CssSelector("label.check-chip")).First(e=>!e.FindElement(By.CssSelector("input[type=checkbox]")).Selected); uncheckedOption.Click(); d.FindElement(By.XPath("//button[normalize-space()='Guardar perfil']")).Click();
  DriverFactory.Wait(d).Until(x=>x.FindElements(By.CssSelector(".tag--success")).Any(e=>e.Displayed && e.Text.Contains("Perfil publicado"))); d.Manage().Cookies.DeleteAllCookies();
  await Login(d,settings,Accounts.Main); for(int i=0;i<4;i++) urls[i]=Create(d,titles[i]);
 }
 [SetUp] public void Start() { Report.Begin(); driver=DriverFactory.Create(settings); }
 [TearDown] public void Stop(){try{Report.Finish(driver);}finally{driver?.Quit();}}
 private void Step(string t,string n)=>Report.Step(driver,t,n);
 private void Detail(int n){driver.Navigate().GoToUrl(urls[n]);new RequestDetailPage(driver).Wait();}
 private RequestFormPage Edit(int n){Detail(n);new RequestDetailPage(driver).Edit();return new RequestFormPage(driver);}
 private void Saved(int n){DriverFactory.Wait(driver).Until(d=>d.Url==urls[n]);new RequestDetailPage(driver).Wait();}
 [Test,Category("CP-01"),Description("Editar datos y conservar estado pendiente")]
 public async Task HU04_CP01_EditarSolicitudPendiente() {
  await Login(driver,settings,Accounts.Main); var f=Edit(0); Assert.That(driver.FindElement(By.Name("titulo")).GetDomProperty("value"),Is.EqualTo(titles[0])); Assert.That(driver.FindElement(By.Name("descripcion")).GetDomProperty("value"),Is.EqualTo(OriginalDescription)); Assert.That(driver.FindElement(By.Name("direccion")).GetDomProperty("value"),Is.EqualTo(OriginalAddress)); Assert.That(driver.FindElement(By.Name("fechaPreferida")).GetDomProperty("value"),Is.Not.Empty);
  var select=new SelectElement(driver.FindElement(By.Name("sectorId"))); var old=select.SelectedOption.GetDomAttribute("value"); var next=select.Options.First(o=>!string.IsNullOrEmpty(o.GetDomAttribute("value")) && o.GetDomAttribute("value")!=old); var sector=next.Text; select.SelectByValue(next.GetDomAttribute("value")); Step("Datos precargados y cambio de sector","precargado");
  var title="Solicitud editada "+Guid.NewGuid().ToString("N")[..8]; var desc="Descripción nueva de la visita para comprobar la edición."; var address="Avenida nueva número 456"; var fecha=DateTime.Now.AddDays(8); f.Set("titulo",title);f.Set("descripcion",desc);f.Set("direccion",address);f.SetDate(fecha); Step("Datos válidos editados","datos"); f.Submit(); Saved(0);
  DriverFactory.Wait(driver).Until(d=>d.FindElements(By.XPath("//dt[normalize-space()='Sector']/following-sibling::dd")).Any(e=>e.Text==sector)); var body=driver.FindElement(By.CssSelector(".request-detail")).Text; Assert.That(driver.PageSource,Does.Contain(title)); Assert.That(body,Does.Contain(desc).And.Contain(address).And.Contain(sector).And.Contain("Pendiente")); Assert.That(driver.FindElement(By.XPath("//dt[normalize-space()='Fecha preferida']/following-sibling::dd/time")).GetDomAttribute("datetime"),Does.Contain(fecha.ToString("yyyy-MM-dd"))); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector(".request-detail")).Any(e=>e.Text.Contains("Edición"))); Step("Detalle e historial actualizados","detalle");
  var list=new RequestListPage(driver,settings); list.Open(); Assert.That(driver.PageSource,Does.Contain(title)); Step("Título actualizado en listado","listado");
 }
 [Test,Category("CP-02"),Description("Validación, cobertura y cancelación")]
 public async Task HU04_CP02_ValidacionesYCancelacion() {
  await Login(driver,settings,Accounts.Main); var f=Edit(1); f.Set("titulo",""); f.Submit(); Assert.That(f.Valid("titulo"),Is.False); Assert.That(driver.FindElement(By.Name("descripcion")).GetDomProperty("value"),Is.EqualTo(OriginalDescription)); Step("Título obligatorio y datos conservados","titulo");
  f.Set("titulo",titles[1]); f.SetDate(DateTime.Now.AddDays(-2)); f.Submit(); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).Any(e=>e.Displayed)); Assert.That(driver.Url,Does.EndWith("/editar")); Step("Fecha pasada rechazada","fecha");
  Assert.That(driver.FindElements(By.Name("especialidadId")),Is.Empty); Assert.That(driver.FindElements(By.Name("tecnicoId")),Is.Empty); Assert.That(new SelectElement(driver.FindElement(By.Name("sectorId"))).Options.Count(o=>!string.IsNullOrEmpty(o.GetDomAttribute("value"))),Is.EqualTo(2)); Step("Técnico y especialidad fijos; sectores cubiertos","cobertura");
  Detail(1); Assert.That(driver.PageSource,Does.Contain(titles[1]).And.Contain(OriginalDescription)); Detail(2); new RequestDetailPage(driver).Cancel("Cancelación de prueba para validar el estado final."); Assert.That(driver.FindElements(By.LinkText("Editar solicitud")),Is.Empty); driver.Navigate().GoToUrl(urls[2]+"/editar"); DriverFactory.Wait(driver).Until(d=>d.PageSource.Contains("Solo puedes editar solicitudes pendientes")); Assert.That(driver.FindElements(By.Name("titulo")),Is.Empty); Step("Solicitud cancelada no editable","cancelada");
 }
 [Test,Category("CP-03"),Description("Límites de edición y guardado sin cambios")]
 public async Task HU04_CP03_LimitesYSinCambios() {
  await Login(driver,settings,Accounts.Main); var f=Edit(3); f.Submit(); Saved(3); Assert.That(driver.PageSource,Does.Contain("Pendiente").And.Contain(titles[3])); f=Edit(3);
  foreach(var x in new[]{(name:"titulo",min:10,max:120),(name:"descripcion",min:20,max:2000),(name:"direccion",min:10,max:300)}) { f.Set(x.name,new string('a',x.min-1)); Assert.That(f.Valid(x.name),Is.False,x.name); f.Set(x.name,new string('a',x.min)); Assert.That(f.Valid(x.name),Is.True,x.name); Assert.That(driver.FindElement(By.Name(x.name)).GetDomAttribute("maxlength"),Is.EqualTo(x.max.ToString())); f.Set(x.name,new string('a',x.max)); Assert.That(f.Valid(x.name),Is.True,x.name); f.Set(x.name,x.name=="titulo"?titles[3]:x.name=="descripcion"?OriginalDescription:OriginalAddress); }
  Step("Longitudes mínimas y máximas","limites"); f.Set("titulo",new string(' ',10)); f.Submit(); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).Any(e=>e.Displayed)); Assert.That(driver.Url,Does.EndWith("/editar")); Step("El servidor rechaza título de espacios","espacios");
 }
}
