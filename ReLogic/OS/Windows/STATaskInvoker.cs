using System;
using System.Collections.Concurrent;
using System.Threading;

namespace ReLogic.OS.Windows
{
	// Token: 0x02000009 RID: 9
	internal class STATaskInvoker : IDisposable
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000025B0 File Offset: 0x000007B0
		private STATaskInvoker()
		{
			this._shouldThreadContinue = true;
			this._staThread = new Thread(new ThreadStart(this.TaskThreadStart));
			this._staThread.Name = "STA Invoker Thread";
			this._staThread.SetApartmentState(ApartmentState.STA);
			this._staThread.Start();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000262B File Offset: 0x0000082B
		public static void Invoke(Action action)
		{
			if (STATaskInvoker.Instance == null)
			{
				STATaskInvoker.Instance = new STATaskInvoker();
			}
			STATaskInvoker.Instance.InvokeAndWait(action);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002664 File Offset: 0x00000864
		public static T Invoke<T>(Func<T> action)
		{
			if (STATaskInvoker.Instance == null)
			{
				STATaskInvoker.Instance = new STATaskInvoker();
			}
			T output = default(T);
			STATaskInvoker.Instance.InvokeAndWait(delegate
			{
				output = action();
			});
			return output;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000026B8 File Offset: 0x000008B8
		private void InvokeAndWait(Action action)
		{
			lock (this._taskInvokeLock)
			{
				lock (this._taskCompletionLock)
				{
					this._staTasks.Add(action);
					Monitor.Wait(this._taskCompletionLock);
				}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002734 File Offset: 0x00000934
		private void TaskThreadStart()
		{
			while (this._shouldThreadContinue)
			{
				Action action = this._staTasks.Take();
				lock (this._taskCompletionLock)
				{
					action();
					Monitor.Pulse(this._taskCompletionLock);
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000027A3 File Offset: 0x000009A3
		private void Shutdown()
		{
			this.InvokeAndWait(delegate
			{
				this._shouldThreadContinue = false;
			});
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000027B7 File Offset: 0x000009B7
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (disposing)
				{
					this.Shutdown();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000027D1 File Offset: 0x000009D1
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x04000014 RID: 20
		private static STATaskInvoker Instance;

		// Token: 0x04000015 RID: 21
		private Thread _staThread;

		// Token: 0x04000016 RID: 22
		private volatile bool _shouldThreadContinue;

		// Token: 0x04000017 RID: 23
		private BlockingCollection<Action> _staTasks = new BlockingCollection<Action>();

		// Token: 0x04000018 RID: 24
		private object _taskInvokeLock = new object();

		// Token: 0x04000019 RID: 25
		private object _taskCompletionLock = new object();

		// Token: 0x0400001A RID: 26
		private bool disposedValue;
	}
}
