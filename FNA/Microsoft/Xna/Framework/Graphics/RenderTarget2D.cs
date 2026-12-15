using System;
using System.Threading;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000B1 RID: 177
	public class RenderTarget2D : Texture2D, IRenderTarget
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x00030124 File Offset: 0x0002E324
		// (set) Token: 0x06001434 RID: 5172 RVA: 0x0003012C File Offset: 0x0002E32C
		public DepthFormat DepthStencilFormat { get; private set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x00030135 File Offset: 0x0002E335
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x0003013D File Offset: 0x0002E33D
		public int MultiSampleCount { get; private set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x00030146 File Offset: 0x0002E346
		// (set) Token: 0x06001438 RID: 5176 RVA: 0x0003014E File Offset: 0x0002E34E
		public RenderTargetUsage RenderTargetUsage { get; private set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x00030157 File Offset: 0x0002E357
		public bool IsContentLost
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0003015A File Offset: 0x0002E35A
		IntPtr IRenderTarget.DepthStencilBuffer
		{
			get
			{
				return this.glDepthStencilBuffer;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x00030162 File Offset: 0x0002E362
		IntPtr IRenderTarget.ColorBuffer
		{
			get
			{
				return this.glColorBuffer;
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x0600143C RID: 5180 RVA: 0x0003016C File Offset: 0x0002E36C
		// (remove) Token: 0x0600143D RID: 5181 RVA: 0x000301A4 File Offset: 0x0002E3A4
		public event EventHandler<EventArgs> ContentLost;

		// Token: 0x0600143E RID: 5182 RVA: 0x000301DC File Offset: 0x0002E3DC
		public RenderTarget2D(GraphicsDevice graphicsDevice, int width, int height) : this(graphicsDevice, width, height, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.DiscardContents)
		{
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000301F8 File Offset: 0x0002E3F8
		public RenderTarget2D(GraphicsDevice graphicsDevice, int width, int height, bool mipMap, SurfaceFormat preferredFormat, DepthFormat preferredDepthFormat) : this(graphicsDevice, width, height, mipMap, preferredFormat, preferredDepthFormat, 0, RenderTargetUsage.DiscardContents)
		{
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00030218 File Offset: 0x0002E418
		public RenderTarget2D(GraphicsDevice graphicsDevice, int width, int height, bool mipMap, SurfaceFormat preferredFormat, DepthFormat preferredDepthFormat, int preferredMultiSampleCount, RenderTargetUsage usage) : base(graphicsDevice, width, height, mipMap, preferredFormat)
		{
			this.DepthStencilFormat = preferredDepthFormat;
			this.MultiSampleCount = FNA3D.FNA3D_GetMaxMultiSampleCount(graphicsDevice.GLDevice, base.Format, MathHelper.ClosestMSAAPower(preferredMultiSampleCount));
			this.RenderTargetUsage = usage;
			if (this.MultiSampleCount > 0)
			{
				this.glColorBuffer = FNA3D.FNA3D_GenColorRenderbuffer(graphicsDevice.GLDevice, base.Width, base.Height, base.Format, this.MultiSampleCount, this.texture);
			}
			if (this.DepthStencilFormat == DepthFormat.None)
			{
				return;
			}
			this.glDepthStencilBuffer = FNA3D.FNA3D_GenDepthStencilRenderbuffer(graphicsDevice.GLDevice, base.Width, base.Height, this.DepthStencilFormat, this.MultiSampleCount);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000302CC File Offset: 0x0002E4CC
		protected override void Dispose(bool disposing)
		{
			if (!base.IsDisposed)
			{
				for (int i = 0; i < base.GraphicsDevice.renderTargetCount; i++)
				{
					if (base.GraphicsDevice.renderTargetBindings[i].RenderTarget == this)
					{
						throw new InvalidOperationException("Disposing target that is still bound");
					}
				}
				IntPtr intPtr = Interlocked.Exchange(ref this.glColorBuffer, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					FNA3D.FNA3D_AddDisposeRenderbuffer(base.GraphicsDevice.GLDevice, intPtr);
				}
				intPtr = Interlocked.Exchange(ref this.glDepthStencilBuffer, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					FNA3D.FNA3D_AddDisposeRenderbuffer(base.GraphicsDevice.GLDevice, intPtr);
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00030383 File Offset: 0x0002E583
		protected internal override void GraphicsDeviceResetting()
		{
			base.GraphicsDeviceResetting();
		}

		// Token: 0x0400097E RID: 2430
		private IntPtr glDepthStencilBuffer;

		// Token: 0x0400097F RID: 2431
		private IntPtr glColorBuffer;
	}
}
