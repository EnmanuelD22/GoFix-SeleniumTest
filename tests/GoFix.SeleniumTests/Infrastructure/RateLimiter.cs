namespace GoFix.SeleniumTests.Infrastructure;
/// <summary>Reserva como máximo ocho intentos por cada ventana móvil de sesenta segundos.</summary>
public static class RateLimiter {
 private static readonly SemaphoreSlim Gate = new(1, 1);
 private static readonly Queue<DateTimeOffset> Attempts = new();
 public static async Task AcquireAsync(CancellationToken cancellation = default) {
  while (true) {
   TimeSpan delay;
   await Gate.WaitAsync(cancellation);
   try {
    var now = DateTimeOffset.UtcNow;
    while (Attempts.Count > 0 && now - Attempts.Peek() >= TimeSpan.FromSeconds(60)) Attempts.Dequeue();
    if (Attempts.Count < 8) { Attempts.Enqueue(now); return; }
    delay = Attempts.Peek().AddSeconds(60) - now + TimeSpan.FromMilliseconds(50);
   } finally { Gate.Release(); }
   await Task.Delay(delay, cancellation);
  }
 }
}
