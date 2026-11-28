using System.Security.Cryptography;
namespace GoFix.SeleniumTests.Infrastructure;
public static class TestData {
 public static string UniqueEmail(string role) => $"{role}.{Guid.NewGuid():N}@gofix.test";
 public static string Password() => "Qa9" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
 public static string Exact(int length) => new('a', length);
}
