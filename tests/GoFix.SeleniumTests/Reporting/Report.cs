using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using NUnit.Framework;
namespace GoFix.SeleniumTests.Reporting;
public static class Report {
 private static readonly string Root = LocateRoot();
 private static readonly string Run = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
 private static readonly string Output = Path.Combine(Root, "reports", Run);
 private static readonly string Screens = Path.Combine(Root, "reports", "screenshots", Run);
 private static readonly ExtentReports Extent = Initialize();
 private static readonly AsyncLocal<ExtentTest?> Current = new();
 private static int step;
 private static string LocateRoot() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d != null && !File.Exists(Path.Combine(d.FullName, "GoFix.SeleniumTests.csproj"))) d = d.Parent; return d?.FullName ?? throw new DirectoryNotFoundException("No se encontró el proyecto Selenium."); }
 private static ExtentReports Initialize() { Directory.CreateDirectory(Output); Directory.CreateDirectory(Screens); var e = new ExtentReports(); e.AttachReporter(new ExtentSparkReporter(Path.Combine(Output, "index.html"))); return e; }
 public static void Begin() { step = 0; var t = TestContext.CurrentContext.Test; Current.Value = Extent.CreateTest(t.MethodName, t.Properties.Get("Description")?.ToString()); Current.Value.AssignCategory(t.MethodName?.StartsWith("HU05_") == true ? "HU-05" : t.MethodName?.StartsWith("HU04_") == true ? "HU-04" : t.MethodName?.StartsWith("HU03_") == true ? "HU-03" : t.MethodName?.StartsWith("HU02_") == true ? "HU-02" : "HU-01"); foreach(var category in t.Properties["Category"]) Current.Value.AssignCategory(category?.ToString() ?? "Sin categoría"); }
 public static void Step(IWebDriver driver, string description, string name) { var test = TestContext.CurrentContext.Test.MethodName ?? "prueba"; var prefix = string.Join("_", test.Split('_').Take(2)); var file = $"{prefix}_{++step:00}_{name}.png"; var screen = ((ITakesScreenshot)driver).GetScreenshot(); screen.SaveAsFile(Path.Combine(Screens,file)); Current.Value?.Info(description, MediaEntityBuilder.CreateScreenCaptureFromBase64String(screen.AsBase64EncodedString).Build()); }
 public static void Finish(IWebDriver? driver) { var result = TestContext.CurrentContext.Result; if(result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed) { try { if(driver != null) Step(driver,"Fallo de la prueba", "error"); } catch(Exception e) { Current.Value?.Warning("No se pudo capturar la pantalla: " + e.Message); } Current.Value?.Fail(result.Message + "\n" + result.StackTrace); } else if(result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed) Current.Value?.Pass("Prueba aprobada"); else Current.Value?.Skip(result.Message); }
 public static void Flush() { Extent.Flush(); TestContext.Progress.WriteLine("Reporte: " + Path.Combine(Output,"index.html")); }
}
