using GoFix.SeleniumTests.Pages;
using GoFix.SeleniumTests.Reporting;
using NUnit.Framework;
using OpenQA.Selenium;
using GoFix.SeleniumTests.Infrastructure;
namespace GoFix.SeleniumTests;
public static class Accounts {
 public static string Password { get; } = TestData.Password();
 public static string Main { get; } = TestData.UniqueEmail("cliente");
 public static string Other { get; } = TestData.UniqueEmail("secundario");
 public static string Locked { get; } = TestData.UniqueEmail("bloqueo");
 public static string TechnicianUrl { get; set; } = "";
 public static string Technician { get; } = TestData.UniqueEmail("tecnico");
}
[SetUpFixture]
public sealed class SuiteSetup {
 [OneTimeSetUp] public async Task Prepare() {
  var settings=Settings.Load(); using var driver=DriverFactory.Create(settings);
  foreach(var account in new[]{(Accounts.Main,"cliente"),(Accounts.Other,"cliente"),(Accounts.Locked,"cliente"),(Accounts.Technician,"tecnico")}) {
   var register=new RegisterPage(driver,settings); register.Open(); register.Fill("Cuenta de prueba", "+18095550100", account.Item1,Accounts.Password,account.Item2); await register.SubmitAsync();
   DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath == "/acceso" && d.Url.Contains("registro=ok"));
  }
  var login=new LoginPage(driver,settings); login.Open(); login.Fill(Accounts.Technician,Accounts.Password); await login.SubmitAsync();
  DriverFactory.Wait(driver).Until(d=>new Uri(d.Url).AbsolutePath.StartsWith("/tecnico/"));
  new TechnicianProfilePage(driver,settings).Publish();
  Accounts.TechnicianUrl = new Uri(new Uri(settings.BaseUrl), DriverFactory.Wait(driver).Until(d => d.FindElement(By.PartialLinkText("Ver mi perfil público")).GetDomAttribute("href"))!).AbsoluteUri;
 }
 [OneTimeTearDown] public void Finish() => Report.Flush();
}
