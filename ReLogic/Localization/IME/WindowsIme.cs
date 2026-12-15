using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ReLogic.Localization.IME.Windows;
using ReLogic.OS.Windows;

namespace ReLogic.Localization.IME
{
	// Token: 0x02000028 RID: 40
	internal class WindowsIme : PlatformIme, IMessageFilter
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000462C File Offset: 0x0000282C
		public override string CompositionString
		{
			get
			{
				IntPtr compositionString = ImeUi.GetCompositionString();
				string text = Marshal.PtrToStringUni(compositionString);
				return text.ToString();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000464C File Offset: 0x0000284C
		public override bool IsCandidateListVisible
		{
			get
			{
				return ImeUi.IsCandidateListVisible();
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00004653 File Offset: 0x00002853
		public override uint SelectedCandidate
		{
			get
			{
				return ImeUi.GetCandidateSelection();
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000465A File Offset: 0x0000285A
		public override uint CandidateCount
		{
			get
			{
				return ImeUi.GetCandidatePageSize();
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004664 File Offset: 0x00002864
		public WindowsIme(WindowsMessageHook wndProcHook, IntPtr windowHandle)
		{
			this._wndProcHook = wndProcHook;
			this._windowHandle = windowHandle;
			this._isFocused = (ImmNative.GetForegroundWindow() == this._windowHandle);
			this._wndProcHook.AddMessageFilter(this);
			ImeUi.Initialize(this._windowHandle, false);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000046B4 File Offset: 0x000028B4
		protected override void OnEnable()
		{
			if (this._isFocused)
			{
				ImeUi.Enable(true);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000046C4 File Offset: 0x000028C4
		protected override void OnDisable()
		{
			ImeUi.FinalizeString(false);
			ImeUi.Enable(false);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000046D2 File Offset: 0x000028D2
		public override string GetCandidate(uint index)
		{
			return Marshal.PtrToStringUni(ImeUi.GetCandidate(index));
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000046E0 File Offset: 0x000028E0
		public bool PreFilterMessage(ref Message message)
		{
			if (message.Msg == 8)
			{
				ImeUi.Enable(false);
				this._isFocused = false;
				return true;
			}
			if (message.Msg == 7)
			{
				if (base.IsEnabled)
				{
					ImeUi.Enable(true);
				}
				this._isFocused = true;
				return true;
			}
			if (!base.IsEnabled)
			{
				return false;
			}
			bool flag = false;
			IntPtr lparam = message.LParam;
			ImeUi.ProcessMessage(message.HWnd, message.Msg, message.WParam, ref lparam, ref flag);
			message.LParam = lparam;
			if (flag)
			{
				return true;
			}
			int msg = message.Msg;
			if (msg <= 258)
			{
				if (msg == 81)
				{
					return true;
				}
				switch (msg)
				{
				case 256:
					if (!ImeUi.ShouldIgnoreHotKey(ref message))
					{
						ImmNative.TranslateMessage(ref message);
					}
					break;
				case 258:
					if (this.OnKeyPress != null)
					{
						this.OnKeyPress((char)message.WParam.ToInt32());
					}
					break;
				}
			}
			else
			{
				if (msg == 269)
				{
					return true;
				}
				switch (msg)
				{
				case 641:
					message.LParam = IntPtr.Zero;
					break;
				case 642:
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000047F3 File Offset: 0x000029F3
		protected override void Dispose(bool disposing)
		{
			if (!this._disposedValue)
			{
				if (base.IsEnabled)
				{
					base.Disable();
				}
				this._wndProcHook.RemoveMessageFilter(this);
				ImeUi.Uninitialize();
				this._disposedValue = true;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004828 File Offset: 0x00002A28
		~WindowsIme()
		{
			this.Dispose(false);
		}

		// Token: 0x04000060 RID: 96
		private IntPtr _windowHandle;

		// Token: 0x04000061 RID: 97
		private bool _isFocused;

		// Token: 0x04000062 RID: 98
		private WindowsMessageHook _wndProcHook;

		// Token: 0x04000063 RID: 99
		private bool _disposedValue;
	}
}
