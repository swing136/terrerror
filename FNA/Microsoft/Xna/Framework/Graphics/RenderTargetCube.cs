using System;
using System.Threading;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000B3 RID: 179
	public class RenderTargetCube : TextureCube, IRenderTarget
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x000303F2 File Offset: 0x0002E5F2
		// (set) Token: 0x06001449 RID: 5193 RVA: 0x000303FA File Offset: 0x0002E5FA
		public DepthFormat DepthStencilFormat { get; private set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x00030403 File Offset: 0x0002E603
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x0003040B File Offset: 0x0002E60B
		public int MultiSampleCount { get; private set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x00030414 File Offset: 0x0002E614
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x0003041C File Offset: 0x0002E61C
		public RenderTargetUsage RenderTargetUsage { get; private set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x00030425 File Offset: 0x0002E625
		public bool IsContentLost
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00030428 File Offset: 0x0002E628
		int IRenderTarget.Width
		{
			get
			{
				return base.Size;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00030430 File Offset: 0x0002E630
		int IRenderTarget.Height
		{
			get
			{
				return base.Size;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x00030438 File Offset: 0x0002E638
		IntPtr IRenderTarget.DepthStencilBuffer
		{
			get
			{
				return this.glDepthStencilBuffer;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x00030440 File Offset: 0x0002E640
		IntPtr IRenderTarget.ColorBuffer
		{
			get
			{
				return this.glColorBuffer;
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001453 RID: 5203 RVA: 0x00030448 File Offset: 0x0002E648
		// (remove) Token: 0x06001454 RID: 5204 RVA: 0x00030480 File Offset: 0x0002E680
		public event EventHandler<EventArgs> ContentLost;

		// Token: 0x06001455 RID: 5205 RVA: 0x000304B5 File Offset: 0x0002E6B5
		public RenderTargetCube(GraphicsDevice graphicsDevice, int size, bool mipMap, SurfaceFormat preferredFormat, DepthFormat preferredDepthFormat) : this(graphicsDevice, size, mipMap, preferredFormat, preferredDepthFormat, 0, RenderTargetUsage.DiscardContents)
		{
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x000304C8 File Offset: 0x0002E6C8
		public RenderTargetCube(GraphicsDevice graphicsDevice, int size, bool mipMap, SurfaceFormat preferredFormat, DepthFormat preferredDepthFormat, int preferredMultiSampleCount, RenderTargetUsage usage) : base(graphicsDevice, size, mipMap, preferredFormat)
		{
			this.DepthStencilFormat = preferredDepthFormat;
			this.MultiSampleCount = FNA3D.FNA3D_GetMaxMultiSampleCount(graphicsDevice.GLDevice, base.Format, MathHelper.ClosestMSAAPower(preferredMultiSampleCount));
			this.RenderTargetUsage = usage;
			if (this.MultiSampleCount > 0)
			{
				this.glColorBuffer = FNA3D.FNA3D_GenColorRenderbuffer(graphicsDevice.GLDevice, base.Size, base.Size, base.Format, this.MultiSampleCount, this.texture);
			}
			if (this.DepthStencilFormat == DepthFormat.None)
			{
				return;
			}
			this.glDepthStencilBuffer = FNA3D.FNA3D_GenDepthStencilRenderbuffer(graphicsDevice.GLDevice, base.Size, base.Size, this.DepthStencilFormat, this.MultiSampleCount);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00030578 File Offset: 0x0002E778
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

		// Token: 0x04000986 RID: 2438
		private IntPtr glDepthStencilBuffer;

		// Token: 0x04000987 RID: 2439
		private IntPtr glColorBuffer;
	}
}
