using GoFix.SeleniumTests.Infrastructure;
using GoFix.SeleniumTests.Pages;
using GoFix.SeleniumTests.Reporting;
using NUnit.Framework;
using OpenQA.Selenium;
namespace GoFix.SeleniumTests.Tests;
[TestFixture, NonParallelizable, Category("HU-01")]
public sealed class LoginTests {
 private IWebDriver driver = null!; private Settings settings = null!; private LoginPage login = null!;
 [SetUp] public void Start() { Report.Begin(); settings=Settings.Load(); driver=DriverFactory.Create(settings); login=new LoginPage(driver,settings); }
 [TearDown] public void Stop() { try { Report.Finish(driver); } finally { driver?.Quit(); } }
 private void Step(string text,string file) => Report.Step(driver,text,file);
 private void WaitPath(string path) => DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath == path);
 private string WaitError() => DriverFactory.Wait(driver).Until(d=>d.FindElements(By.CssSelector("[role=alert]")).FirstOrDefault(x=>x.Displayed)?.Text) ?? throw new InvalidOperationException("No apareció el error esperado");
 private async Task<string> Attempt(string email,string password) { login.Open(); login.Fill(email,password); await login.SubmitAsync(); return WaitError(); }
 [Test, Category("CP-01"), Description("Cliente inicia y cierra sesión")]
 public async Task HU01_CP01_AccesoYSalida() {
  login.Open(); Step("Dado que el cliente abre acceso","formulario"); login.Fill(Accounts.Main,Accounts.Password); Step("Cuando introduce credenciales","datos"); await login.SubmitAsync(); WaitPath("/cliente/panel"); Step("Entonces se abre su panel","panel");
  driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/cliente/solicitudes"); WaitPath("/cliente/solicitudes"); Assert.That(driver.FindElements(By.XPath("//*[contains(text(),'Mis solicitudes')]")).Any(e=>e.Displayed),Is.True);
  DriverFactory.Wait(driver).Until(d=>d.FindElements(By.XPath("//button[contains(normalize-space(),'Cerrar sesión')]")).FirstOrDefault(e=>e.Displayed))!.Click(); WaitPath("/acceso");
  driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/cliente/solicitudes"); WaitPath("/acceso"); Step("La ruta protegida exige acceso tras salir","salida");
 }
 [Test, Category("CP-02"), Description("Rechaza credenciales inválidas y protege rutas")]
 public async Task HU01_CP02_CredencialesInvalidasYProteccion() {
  login.Open(); Step("Dado el formulario vacío","formulario"); login.SubmitEmptyForValidation(); Assert.That((bool)((IJavaScriptExecutor)driver).ExecuteScript("return document.querySelector('form').checkValidity()"),Is.False);
  var invalid=await Attempt(Accounts.Main,"ClaveIncorrecta999"); Step("Contraseña incorrecta","incorrecta"); var unknown=await Attempt(TestData.UniqueEmail("ausente"),"ClaveIncorrecta999"); Step("Correo desconocido","desconocido");
  Assert.That(invalid.Split("Referencia")[0].Trim(),Is.EqualTo(unknown.Split("Referencia")[0].Trim())); Assert.That(invalid,Does.Contain("No se pudo iniciar sesión"));
  driver.Navigate().GoToUrl(settings.BaseUrl.TrimEnd('/')+"/cliente/solicitudes"); WaitPath("/acceso");
 }
 [Test, Category("CP-03"), Description("Límites de campos y bloqueo temporal")]
 public async Task HU01_CP03_LongitudesYBloqueo() {
  login.Open(); Step("Dado el formulario de acceso","formulario");
  var email=driver.FindElement(By.Name("correo")); var pass=driver.FindElement(By.Name("contrasena"));
  Assert.Multiple(()=>{Assert.That(email.GetDomAttribute("maxlength"),Is.EqualTo("254"));Assert.That(pass.GetDomAttribute("maxlength"),Is.EqualTo("128"));});
  email.SendKeys(new string('a',243)+"@example.com"); pass.SendKeys(new string('a',129)); Assert.That(email.GetDomProperty("value").Length,Is.LessThanOrEqualTo(254)); Assert.That(pass.GetDomProperty("value").Length,Is.LessThanOrEqualTo(128)); Step("Límites de entrada","limites");
  for(var i=0;i<5;i++) { var error=await Attempt(Accounts.Locked,"ClaveIncorrecta999"); Assert.That(error,Does.Contain("No se pudo iniciar sesión")); }
  var locked=await Attempt(Accounts.Locked,Accounts.Password); Assert.That(locked,Does.Contain("15 minutos")); Assert.That(new Uri(driver.Url).AbsolutePath,Is.EqualTo("/acceso")); Step("La cuenta rechaza incluso la contraseña correcta","bloqueo");
 }
}

