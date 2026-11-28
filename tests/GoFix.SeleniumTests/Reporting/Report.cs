using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using NUnit.Framework;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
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
 // Se conservan los pasos en texto; solo se capturan pantallas decisivas y errores.
 private static readonly HashSet<string> CapturedSteps = new(StringComparer.Ordinal) { "formulario", "detalle", "validacion", "resultado", "privacidad", "eliminada", "cero", "pagina_1", "pagina_2", "precargado", "fecha", "cancelada", "limites", "espacios", "dialogo", "cliente", "tecnico", "conservar", "ajena", "vacio", "panel", "salida", "incorrecta", "bloqueo", "error" };
 public static void Step(IWebDriver driver, string description, string name) {
  if (!CapturedSteps.Contains(name)) { Current.Value?.Info(description); return; }
  var test = TestContext.CurrentContext.Test.MethodName ?? "prueba";
  var prefix = string.Join("_", test.Split('_').Take(2));
  var file = $"{prefix}_{++step:00}_{name}.jpg";
  var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
  var jpeg = CompressScreenshot(screenshot.AsByteArray);
  File.WriteAllBytes(Path.Combine(Screens,file), jpeg);
  Current.Value?.Info(description, MediaEntityBuilder.CreateScreenCaptureFromBase64String(Convert.ToBase64String(jpeg)).Build());
 }
 // System.Drawing es compatible con Windows, plataforma indicada en el README.
 #pragma warning disable CA1416
 private static byte[] CompressScreenshot(byte[] png) {
  using var input = new MemoryStream(png); using var source = Image.FromStream(input);
  int width = Math.Min(1280, source.Width); int height = Math.Max(1, (int)Math.Round((double)source.Height * width / source.Width));
  using var bitmap = new Bitmap(width,height); using (var graphics = Graphics.FromImage(bitmap)) { graphics.InterpolationMode = InterpolationMode.HighQualityBicubic; graphics.DrawImage(source,0,0,width,height); }
  using var output = new MemoryStream(); var encoder = ImageCodecInfo.GetImageEncoders().First(x=>x.FormatID == ImageFormat.Jpeg.Guid);
  using var options = new EncoderParameters(1); options.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality,70L); bitmap.Save(output,encoder,options); return output.ToArray();
 }
 #pragma warning restore CA1416
 public static void Finish(IWebDriver? driver) { var result = TestContext.CurrentContext.Result; if(result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed) { try { if(driver != null) Step(driver,"Fallo de la prueba", "error"); } catch(Exception e) { Current.Value?.Warning("No se pudo capturar la pantalla: " + e.Message); } Current.Value?.Fail(result.Message + "\n" + result.StackTrace); } else if(result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed) Current.Value?.Pass("Prueba aprobada"); else Current.Value?.Skip(result.Message); }
 public static void Flush() { Extent.Flush(); TestContext.Progress.WriteLine("Reporte: " + Path.Combine(Output,"index.html")); }
}
