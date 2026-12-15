using System;
using System.Threading;
using System.Threading.Tasks;

namespace Open.Nat
{
	// Token: 0x0200002C RID: 44
	public static class TaskExtension
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00005730 File Offset: 0x00003930
		public static Task Delay(TimeSpan delay, CancellationToken token)
		{
			long num = (long)delay.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("delay");
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			Timer timer = new Timer(delegate(object self)
			{
				tcs.TrySetResult(null);
			}, null, num, -1L);
			token.Register(delegate()
			{
				timer.Dispose();
				tcs.TrySetCanceled();
			});
			return tcs.Task;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000057AA File Offset: 0x000039AA
		public static Task<Task> WhenAny(params Task[] tasks)
		{
			return Task.Factory.ContinueWhenAny<Task>(tasks, (Task t) => t);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000057D6 File Offset: 0x000039D6
		public static Task WhenAll(params Task[] tasks)
		{
			return Task.Factory.ContinueWhenAll<Task[]>(tasks, (Task[] t) => t);
		}
	}
}
