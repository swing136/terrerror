using System;
using System.ComponentModel;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000019 RID: 25
	internal class FNAWindow : GameWindow
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x0000A9DA File Offset: 0x00008BDA
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x0000A9EC File Offset: 0x00008BEC
		[DefaultValue(false)]
		public override bool AllowUserResizing
		{
			get
			{
				return FNAPlatform.GetWindowResizable(this.window);
			}
			set
			{
				FNAPlatform.SetWindowResizable(this.window, value);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x0000A9FF File Offset: 0x00008BFF
		public override Rectangle ClientBounds
		{
			get
			{
				return FNAPlatform.GetWindowBounds(this.window);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0000AA11 File Offset: 0x00008C11
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x0000AA19 File Offset: 0x00008C19
		public override DisplayOrientation CurrentOrientation { get; internal set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0000AA22 File Offset: 0x00008C22
		public override IntPtr Handle
		{
			get
			{
				return this.window;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0000AA2A File Offset: 0x00008C2A
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x0000AA3C File Offset: 0x00008C3C
		public override bool IsBorderlessEXT
		{
			get
			{
				return FNAPlatform.GetWindowBorderless(this.window);
			}
			set
			{
				FNAPlatform.SetWindowBorderless(this.window, value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x0000AA4F File Offset: 0x00008C4F
		public override string ScreenDeviceName
		{
			get
			{
				return this.deviceName;
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0000AA57 File Offset: 0x00008C57
		internal FNAWindow(IntPtr nativeWindow, string display)
		{
			this.window = nativeWindow;
			this.deviceName = display;
			this.wantsFullscreen = false;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0000AA74 File Offset: 0x00008C74
		public override void BeginScreenDeviceChange(bool willBeFullScreen)
		{
			this.wantsFullscreen = willBeFullScreen;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0000AA80 File Offset: 0x00008C80
		public override void EndScreenDeviceChange(string screenDeviceName, int clientWidth, int clientHeight)
		{
			string b = this.deviceName;
			FNAPlatform.ApplyWindowChanges(this.window, clientWidth, clientHeight, this.wantsFullscreen, screenDeviceName, ref this.deviceName);
			if (this.deviceName != b)
			{
				base.OnScreenDeviceNameChanged();
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0000AAC7 File Offset: 0x00008CC7
		internal void INTERNAL_ClientSizeChanged()
		{
			base.OnClientSizeChanged();
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0000AACF File Offset: 0x00008CCF
		internal void INTERNAL_ScreenDeviceNameChanged()
		{
			base.OnScreenDeviceNameChanged();
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0000AAD7 File Offset: 0x00008CD7
		internal void INTERNAL_OnOrientationChanged()
		{
			base.OnOrientationChanged();
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0000AADF File Offset: 0x00008CDF
		protected internal override void SetSupportedOrientations(DisplayOrientation orientations)
		{
			FNALoggerEXT.LogWarn("Setting SupportedOrientations has no effect!");
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0000AAF0 File Offset: 0x00008CF0
		protected override void SetTitle(string title)
		{
			FNAPlatform.SetWindowTitle(this.window, title);
		}

		// Token: 0x04000508 RID: 1288
		private IntPtr window;

		// Token: 0x04000509 RID: 1289
		private string deviceName;

		// Token: 0x0400050A RID: 1290
		private bool wantsFullscreen;
	}
}
