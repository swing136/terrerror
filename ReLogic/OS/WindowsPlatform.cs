using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Xna.Framework;
using ReLogic.Localization.IME;
using ReLogic.OS.Windows;

namespace ReLogic.OS
{
	// Token: 0x02000026 RID: 38
	internal class WindowsPlatform : Platform
	{
		// Token: 0x060000CE RID: 206 RVA: 0x000043D6 File Offset: 0x000025D6
		public WindowsPlatform() : base(PlatformType.Windows)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000043E0 File Offset: 0x000025E0
		private ApartmentState GetApartmentStateSafely()
		{
			ApartmentState result;
			try
			{
				result = Thread.CurrentThread.GetApartmentState();
			}
			catch
			{
				result = ApartmentState.MTA;
			}
			return result;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004417 File Offset: 0x00002617
		protected override string GetClipboard()
		{
			return this.InvokeInStaThread<string>(() => System.Windows.Forms.Clipboard.GetText());
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004454 File Offset: 0x00002654
		protected override void SetClipboard(string text)
		{
			if (text != null && text != "")
			{
				this.InvokeInStaThread(delegate()
				{
					System.Windows.Forms.Clipboard.SetText(text);
				});
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000044C4 File Offset: 0x000026C4
		private T InvokeInStaThread<T>(Func<T> callback)
		{
			WindowsPlatform.<>c__DisplayClass6<T> CS$<>8__locals1 = new WindowsPlatform.<>c__DisplayClass6<T>();
			CS$<>8__locals1.callback = callback;
			if (this.GetApartmentStateSafely() == ApartmentState.STA)
			{
				return CS$<>8__locals1.callback();
			}
			T result = default(T);
			Thread thread = new Thread(delegate()
			{
				result = CS$<>8__locals1.callback();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			thread.Join();
			return result;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000454C File Offset: 0x0000274C
		private void InvokeInStaThread(Action callback)
		{
			if (this.GetApartmentStateSafely() == ApartmentState.STA)
			{
				callback();
				return;
			}
			Thread thread = new Thread(delegate()
			{
				callback();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			thread.Join();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000045A6 File Offset: 0x000027A6
		public override string GetStoragePath()
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "My Games");
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000045B8 File Offset: 0x000027B8
		public override void SetWindowUnicodeTitle(GameWindow window, string title)
		{
			WindowsPlatform.WndProcCallback d = new WindowsPlatform.WndProcCallback(NativeMethods.DefWindowProc);
			IntPtr value = NativeMethods.SetWindowLong(window.Handle, -4, (int)Marshal.GetFunctionPointerForDelegate(d));
			base.SetWindowUnicodeTitle(window, title);
			NativeMethods.SetWindowLong(window.Handle, -4, (int)value);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004607 File Offset: 0x00002807
		protected override PlatformIme CreateIme(IntPtr windowHandle)
		{
			if (this._wndProcHook == null)
			{
				this._wndProcHook = new WindowsMessageHook(windowHandle);
			}
			return new WindowsIme(this._wndProcHook, windowHandle);
		}

		// Token: 0x0400005E RID: 94
		private WindowsMessageHook _wndProcHook;

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000D9 RID: 217
		private delegate IntPtr WndProcCallback(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
	}
}
