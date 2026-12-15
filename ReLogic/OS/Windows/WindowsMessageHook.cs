using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ReLogic.OS.Windows
{
	// Token: 0x02000002 RID: 2
	internal class WindowsMessageHook : IDisposable, IMessageFilter
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public WindowsMessageHook(IntPtr windowHandle)
		{
			this._windowHandle = windowHandle;
			Application.AddMessageFilter(this);
			this._wndProc = new WindowsMessageHook.WndProcCallback(this.WndProc);
			this._previousWndProc = (IntPtr)WindowsApi.SetWindowLong(this._windowHandle, -4, (int)Marshal.GetFunctionPointerForDelegate(this._wndProc));
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020CB File Offset: 0x000002CB
		public void AddMessageFilter(IMessageFilter filter)
		{
			this._filters.Add(filter);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D9 File Offset: 0x000002D9
		public void RemoveMessageFilter(IMessageFilter filter)
		{
			this._filters.Remove(filter);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020E8 File Offset: 0x000002E8
		private IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam)
		{
			Message message = Message.Create(hWnd, msg, wParam, lParam);
			if (this.InternalWndProc(ref message))
			{
				return message.Result;
			}
			return WindowsApi.CallWindowProc(this._previousWndProc, message.HWnd, message.Msg, message.WParam, message.LParam);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002139 File Offset: 0x00000339
		public bool PreFilterMessage(ref Message message)
		{
			return message.Msg != 258 && this.InternalWndProc(ref message);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002154 File Offset: 0x00000354
		private bool InternalWndProc(ref Message message)
		{
			foreach (IMessageFilter messageFilter in this._filters)
			{
				if (messageFilter.PreFilterMessage(ref message))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021B0 File Offset: 0x000003B0
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				Application.RemoveMessageFilter(this);
				WindowsApi.SetWindowLong(this._windowHandle, -4, (int)this._previousWndProc);
				this.disposedValue = true;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E4 File Offset: 0x000003E4
		~WindowsMessageHook()
		{
			this.Dispose(false);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002214 File Offset: 0x00000414
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000001 RID: 1
		private const int GWL_WNDPROC = -4;

		// Token: 0x04000002 RID: 2
		private IntPtr _windowHandle = IntPtr.Zero;

		// Token: 0x04000003 RID: 3
		private IntPtr _previousWndProc = IntPtr.Zero;

		// Token: 0x04000004 RID: 4
		private WindowsMessageHook.WndProcCallback _wndProc;

		// Token: 0x04000005 RID: 5
		private List<IMessageFilter> _filters = new List<IMessageFilter>();

		// Token: 0x04000006 RID: 6
		private bool disposedValue;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x0600000B RID: 11
		private delegate IntPtr WndProcCallback(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
	}
}
