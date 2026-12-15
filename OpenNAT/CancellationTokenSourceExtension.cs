using System;
using System.Threading;

namespace Open.Nat
{
	// Token: 0x0200002B RID: 43
	public static class CancellationTokenSourceExtension
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x000056FB File Offset: 0x000038FB
		public static void CancelAfter(this CancellationTokenSource source, int millisecondsDelay)
		{
			if (millisecondsDelay < -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsDelay");
			}
			new Timer(delegate(object self)
			{
				((Timer)self).Dispose();
				try
				{
					source.Cancel();
				}
				catch (ObjectDisposedException)
				{
				}
			}).Change(millisecondsDelay, -1);
		}
	}
}
