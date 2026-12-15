using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000AD RID: 173
	[Serializable]
	public class PresentationParameters
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x0002F78B File Offset: 0x0002D98B
		// (set) Token: 0x06001417 RID: 5143 RVA: 0x0002F798 File Offset: 0x0002D998
		public SurfaceFormat BackBufferFormat
		{
			get
			{
				return this.parameters.backBufferFormat;
			}
			set
			{
				this.parameters.backBufferFormat = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x0002F7A6 File Offset: 0x0002D9A6
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x0002F7B3 File Offset: 0x0002D9B3
		public int BackBufferHeight
		{
			get
			{
				return this.parameters.backBufferHeight;
			}
			set
			{
				this.parameters.backBufferHeight = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x0002F7C1 File Offset: 0x0002D9C1
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x0002F7CE File Offset: 0x0002D9CE
		public int BackBufferWidth
		{
			get
			{
				return this.parameters.backBufferWidth;
			}
			set
			{
				this.parameters.backBufferWidth = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x0002F7DC File Offset: 0x0002D9DC
		public Rectangle Bounds
		{
			get
			{
				return new Rectangle(0, 0, this.BackBufferWidth, this.BackBufferHeight);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0002F7F1 File Offset: 0x0002D9F1
		// (set) Token: 0x0600141E RID: 5150 RVA: 0x0002F808 File Offset: 0x0002DA08
		public IntPtr DeviceWindowHandle
		{
			get
			{
				return FNAPlatform.UnwrapWindow(this.parameters.deviceWindowHandle);
			}
			set
			{
				this.parameters.deviceWindowHandle = FNAPlatform.WrapWindow(value);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x0002F820 File Offset: 0x0002DA20
		// (set) Token: 0x06001420 RID: 5152 RVA: 0x0002F82D File Offset: 0x0002DA2D
		public DepthFormat DepthStencilFormat
		{
			get
			{
				return this.parameters.depthStencilFormat;
			}
			set
			{
				this.parameters.depthStencilFormat = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x0002F83B File Offset: 0x0002DA3B
		// (set) Token: 0x06001422 RID: 5154 RVA: 0x0002F84B File Offset: 0x0002DA4B
		public bool IsFullScreen
		{
			get
			{
				return this.parameters.isFullScreen == 1;
			}
			set
			{
				this.parameters.isFullScreen = ((value > false) ? 1 : 0);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x0002F85D File Offset: 0x0002DA5D
		// (set) Token: 0x06001424 RID: 5156 RVA: 0x0002F86A File Offset: 0x0002DA6A
		public int MultiSampleCount
		{
			get
			{
				return this.parameters.multiSampleCount;
			}
			set
			{
				this.parameters.multiSampleCount = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x0002F878 File Offset: 0x0002DA78
		// (set) Token: 0x06001426 RID: 5158 RVA: 0x0002F885 File Offset: 0x0002DA85
		public PresentInterval PresentationInterval
		{
			get
			{
				return this.parameters.presentationInterval;
			}
			set
			{
				this.parameters.presentationInterval = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x0002F893 File Offset: 0x0002DA93
		// (set) Token: 0x06001428 RID: 5160 RVA: 0x0002F8A0 File Offset: 0x0002DAA0
		public DisplayOrientation DisplayOrientation
		{
			get
			{
				return this.parameters.displayOrientation;
			}
			set
			{
				this.parameters.displayOrientation = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x0002F8AE File Offset: 0x0002DAAE
		// (set) Token: 0x0600142A RID: 5162 RVA: 0x0002F8BB File Offset: 0x0002DABB
		public RenderTargetUsage RenderTargetUsage
		{
			get
			{
				return this.parameters.renderTargetUsage;
			}
			set
			{
				this.parameters.renderTargetUsage = value;
			}
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x0002F8CC File Offset: 0x0002DACC
		public PresentationParameters()
		{
			this.BackBufferFormat = SurfaceFormat.Color;
			this.BackBufferWidth = GraphicsDeviceManager.DefaultBackBufferWidth;
			this.BackBufferHeight = GraphicsDeviceManager.DefaultBackBufferHeight;
			this.DeviceWindowHandle = IntPtr.Zero;
			this.IsFullScreen = false;
			this.DepthStencilFormat = DepthFormat.None;
			this.MultiSampleCount = 0;
			this.PresentationInterval = PresentInterval.Default;
			this.DisplayOrientation = DisplayOrientation.Default;
			this.RenderTargetUsage = RenderTargetUsage.DiscardContents;
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0002F934 File Offset: 0x0002DB34
		public PresentationParameters Clone()
		{
			return new PresentationParameters
			{
				BackBufferFormat = this.BackBufferFormat,
				BackBufferHeight = this.BackBufferHeight,
				BackBufferWidth = this.BackBufferWidth,
				DeviceWindowHandle = this.DeviceWindowHandle,
				IsFullScreen = this.IsFullScreen,
				DepthStencilFormat = this.DepthStencilFormat,
				MultiSampleCount = this.MultiSampleCount,
				PresentationInterval = this.PresentationInterval,
				DisplayOrientation = this.DisplayOrientation,
				RenderTargetUsage = this.RenderTargetUsage
			};
		}

		// Token: 0x0400094D RID: 2381
		internal FNA3D.FNA3D_PresentationParameters parameters;
	}
}
