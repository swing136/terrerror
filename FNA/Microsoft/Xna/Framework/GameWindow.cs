using System;
using System.ComponentModel;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000023 RID: 35
	public abstract class GameWindow
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000BDA RID: 3034
		// (set) Token: 0x06000BDB RID: 3035
		[DefaultValue(false)]
		public abstract bool AllowUserResizing { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000BDC RID: 3036
		public abstract Rectangle ClientBounds { get; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000BDD RID: 3037
		// (set) Token: 0x06000BDE RID: 3038
		public abstract DisplayOrientation CurrentOrientation { get; internal set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000BDF RID: 3039
		public abstract IntPtr Handle { get; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000BE0 RID: 3040
		public abstract string ScreenDeviceName { get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00013845 File Offset: 0x00011A45
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x0001384D File Offset: 0x00011A4D
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (this._title != value)
				{
					this.SetTitle(value);
					this._title = value;
				}
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0001386B File Offset: 0x00011A6B
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x0001386E File Offset: 0x00011A6E
		public virtual bool IsBorderlessEXT
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000BE6 RID: 3046 RVA: 0x00013880 File Offset: 0x00011A80
		// (remove) Token: 0x06000BE7 RID: 3047 RVA: 0x000138B8 File Offset: 0x00011AB8
		public event EventHandler<EventArgs> ClientSizeChanged;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000BE8 RID: 3048 RVA: 0x000138F0 File Offset: 0x00011AF0
		// (remove) Token: 0x06000BE9 RID: 3049 RVA: 0x00013928 File Offset: 0x00011B28
		public event EventHandler<EventArgs> OrientationChanged;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000BEA RID: 3050 RVA: 0x00013960 File Offset: 0x00011B60
		// (remove) Token: 0x06000BEB RID: 3051 RVA: 0x00013998 File Offset: 0x00011B98
		public event EventHandler<EventArgs> ScreenDeviceNameChanged;

		// Token: 0x06000BEC RID: 3052
		public abstract void BeginScreenDeviceChange(bool willBeFullScreen);

		// Token: 0x06000BED RID: 3053
		public abstract void EndScreenDeviceChange(string screenDeviceName, int clientWidth, int clientHeight);

		// Token: 0x06000BEE RID: 3054 RVA: 0x000139CD File Offset: 0x00011BCD
		public void EndScreenDeviceChange(string screenDeviceName)
		{
			this.EndScreenDeviceChange(screenDeviceName, this.ClientBounds.Width, this.ClientBounds.Height);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000139EC File Offset: 0x00011BEC
		protected void OnActivated()
		{
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000139EE File Offset: 0x00011BEE
		protected void OnClientSizeChanged()
		{
			if (this.ClientSizeChanged != null)
			{
				this.ClientSizeChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00013A09 File Offset: 0x00011C09
		protected void OnDeactivated()
		{
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00013A0B File Offset: 0x00011C0B
		protected void OnOrientationChanged()
		{
			if (this.OrientationChanged != null)
			{
				this.OrientationChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00013A26 File Offset: 0x00011C26
		protected void OnPaint()
		{
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00013A28 File Offset: 0x00011C28
		protected void OnScreenDeviceNameChanged()
		{
			if (this.ScreenDeviceNameChanged != null)
			{
				this.ScreenDeviceNameChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000BF5 RID: 3061
		protected internal abstract void SetSupportedOrientations(DisplayOrientation orientations);

		// Token: 0x06000BF6 RID: 3062
		protected abstract void SetTitle(string title);

		// Token: 0x04000569 RID: 1385
		private string _title;
	}
}
