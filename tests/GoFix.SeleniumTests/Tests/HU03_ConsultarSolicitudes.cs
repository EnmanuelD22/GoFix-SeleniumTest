using GoFix.SeleniumTests.Infrastructure;
using GoFix.SeleniumTests.Pages;
using GoFix.SeleniumTests.Reporting;
using NUnit.Framework;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Tests;
[TestFixture, NonParallelizable, Category("HU-03")]
public sealed class HU03_ConsultarSolicitudes {
 private readonly string zero=TestData.UniqueEmail("cero"), one=TestData.UniqueEmail("una"), many=TestData.UniqueEmail("muchas");
 private const string Description="Descripción de prueba para consultar una solicitud de servicio.";
 private const string Address="Calle de pruebas número 123";
 private string otherUrl="", otherTitle="", oneTitle="";
 private IWebDriver driver=null!; private Settings settings=null!;
 private static void LoginWait(IWebDriver d)=>DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath!="/acceso");
 private static async Task Login(IWebDriver d,Settings s,string email) { var l=new LoginPage(d,s); l.Open(); l.Fill(email,Accounts.Password); await l.SubmitAsync(); LoginWait(d); }
 private static string Create(IWebDriver d,string title) { new TechnicianDetailPage(d).Open(); new TechnicianDetailPage(d).Request(); var f=new RequestFormPage(d); f.WaitForForm(); f.Fill(title,Description,Address,DateTime.Now.AddDays(4)); f.Submit(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath.StartsWith("/solicitudes/")); new RequestDetailPage(d).Wait(); return d.Url; }
 [OneTimeSetUp] public async Task Prepare() {
  settings=Settings.Load(); using var d=DriverFactory.Create(settings);
  foreach(var email in new[]{zero,one,many}) { var r=new RegisterPage(d,settings); r.Open(); r.Fill("Cliente de listado", "+18095550100",email,Accounts.Password,"cliente"); await r.SubmitAsync(); DriverFactory.Wait(d).Until(x=>new Uri(x.Url).AbsolutePath=="/acceso" && x.Url.Contains("registro=ok")); }
  await Login(d,settings,one); oneTitle="Solicitud única "+Guid.NewGuid().ToString("N")[..8]; Create(d,oneTitle); d.Manage().Cookies.DeleteAllCookies();
  await Login(d,settings,Accounts.Other); otherTitle="Solicitud privada "+Guid.NewGuid().ToString("N")[..8]; otherUrl=Create(d,otherTitle); d.Manage().Cookies.DeleteAllCookies();
  await Login(d,settings,many); for(int i=0;i<21;i++) Create(d,$"Solicitud listado {i:00} {Guid.NewGuid().ToString("N")[..6]}");
 }
 [SetUp] public void Start(){Report.Begin();driver=DriverFactory.Create(settings);}
 [TearDown] public void Stop(){try{Report.Finish(driver);}finally{driver?.Quit();}}
 private void Step(string t,string n)=>Report.Step(driver,t,n);
 [Test,Category("CP-01"),Description("Consultar listado propio y detalle pendiente")]
 public async Task HU03_CP01_ListadoYDetalle() {
  await Login(driver,settings,one); var list=new RequestListPage(driver,settings); list.Open(); Assert.That(list.Count,Is.EqualTo(1)); Assert.That(driver.PageSource,Does.Contain(oneTitle).And.Not.Contain(otherTitle)); Step("Dado el listado propio","lista"); list.Filter("Pendiente"); Assert.That(list.Cards,Has.Count.EqualTo(1)); Assert.That(list.Cards.All(c=>c.Text.Contains("Pendiente")),Is.True); Step("Filtrar solicitudes pendientes","filtro");
  driver.FindElement(By.LinkText(oneTitle)).Click(); new RequestDetailPage(driver).Wait(); var body=driver.FindElement(By.CssSelector(".request-detail")).Text; Assert.That(driver.PageSource,Does.Contain(oneTitle)); Assert.That(body,Does.Contain(Description).And.Contain(Address).And.Contain("Sector").And.Contain("Fecha preferida").And.Contain("Pendiente").And.Contain("Historial")); var sector=DriverFactory.Wait(driver).Until(d=>d.FindElements(By.XPath("//dt[normalize-space()='Sector']/following-sibling::dd")).FirstOrDefault(e=>e.Text != "—" && e.Text.Length>0)); Assert.That(sector,Is.Not.Null); var date=driver.FindElement(By.XPath("//dt[normalize-space()='Fecha preferida']/following-sibling::dd/time")); Assert.That(date.GetDomAttribute("datetime"),Is.Not.Empty); Assert.That(driver.FindElements(By.LinkText("Editar solicitud")).Any(),Is.True); Assert.That(driver.FindElements(By.XPath("//button[normalize-space()='Eliminar solicitud']")).Any(),Is.True); Step("Detalle con historial y acciones","detalle");
 }
 [Test,Category("CP-02"),Description("Privacidad, estado vacío y solicitud eliminada")]
 public async Task HU03_CP02_PrivacidadYEliminada() {
  driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/cliente/solicitudes"); DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath=="/acceso"); Step("Sin sesión requiere acceso","sin_sesion"); await Login(driver,settings,one);
  driver.Navigate().GoToUrl(otherUrl); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).Any(e=>e.Displayed)); Assert.That(driver.PageSource,Does.Not.Contain(otherTitle)); Assert.That(driver.FindElement(By.CssSelector("[role=alert]")).Text,Does.Contain("no está disponible")); Step("Solicitud ajena no encontrada","privacidad");
  var list=new RequestListPage(driver,settings); list.Open(); list.Filter("Completada"); Assert.That(list.Count,Is.Zero); Assert.That(driver.PageSource,Does.Contain("No hay solicitudes con este estado")); Assert.That(driver.FindElements(By.CssSelector("[role=alert]")).Where(e=>e.Displayed),Is.Empty); Step("Filtro sin resultados","vacio");
  var deleted=Create(driver,"Solicitud eliminada "+Guid.NewGuid().ToString("N")[..8]); new RequestDetailPage(driver).Delete(); driver.Navigate().GoToUrl(deleted); DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).Any(e=>e.Displayed)); Assert.That(driver.FindElements(By.CssSelector(".request-detail")),Is.Empty); Step("Detalle eliminado no disponible","eliminada");
 }
 [Test,Category("CP-03"),Description("Paginación para cero, una y más de veinte solicitudes")]
 public async Task HU03_CP03_LimitesYPaginacion() {
  await Login(driver,settings,zero); var list=new RequestListPage(driver,settings); list.Open(); Assert.That(list.Count,Is.Zero); Assert.That(driver.PageSource,Does.Contain("Todavía no tienes solicitudes")); Step("Cliente sin solicitudes","cero"); driver.Manage().Cookies.DeleteAllCookies();
  await Login(driver,settings,one); list.Open(); Assert.That(list.Count,Is.EqualTo(1)); Assert.That(list.Cards,Has.Count.EqualTo(1)); Step("Cliente con una solicitud","una"); driver.Manage().Cookies.DeleteAllCookies();
  await Login(driver,settings,many); list.Open(); Assert.That(list.Count,Is.EqualTo(21)); Assert.That(list.Cards,Has.Count.EqualTo(20)); var first=list.Cards.Select(x=>x.Text).ToArray(); Step("Primera página de veinte","pagina_1"); driver.FindElement(By.LinkText("Siguiente")).Click(); DriverFactory.Wait(driver).Until(d=>d.Url.Contains("page=2")); list.Wait(); Assert.That(list.Cards,Has.Count.EqualTo(1)); Assert.That(first,Does.Not.Contain(list.Cards.First().Text)); Assert.That(driver.FindElements(By.LinkText("Anterior")).Any(),Is.True); Step("Segunda página","pagina_2");
 }
}
