using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x020004F2 RID: 1266
	public abstract class ARenderTargetContentByRequest : INeedRenderTargetContent
	{
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x005B3457 File Offset: 0x005B1657
		public bool IsReady
		{
			get
			{
				return this._wasPrepared;
			}
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x005B345F File Offset: 0x005B165F
		public void Request()
		{
			this._wasRequested = true;
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x005B3468 File Offset: 0x005B1668
		public RenderTarget2D GetTarget()
		{
			return this._target;
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x005B3470 File Offset: 0x005B1670
		public void PrepareRenderTarget(GraphicsDevice device, SpriteBatch spriteBatch)
		{
			this._wasPrepared = false;
			if (!this._wasRequested)
			{
				return;
			}
			this._wasRequested = false;
			this.HandleUseRequest(device, spriteBatch);
		}

		// Token: 0x06002F0C RID: 12044
		protected abstract void HandleUseRequest(GraphicsDevice device, SpriteBatch spriteBatch);

		// Token: 0x06002F0D RID: 12045 RVA: 0x005B3494 File Offset: 0x005B1694
		protected void PrepareARenderTarget_AndListenToEvents(ref RenderTarget2D target, GraphicsDevice device, int neededWidth, int neededHeight, RenderTargetUsage usage)
		{
			if (target == null || target.IsDisposed || target.Width != neededWidth || target.Height != neededHeight)
			{
				if (target != null)
				{
					target.ContentLost -= this.target_ContentLost;
					target.Disposing -= this.target_Disposing;
				}
				target = new RenderTarget2D(device, neededWidth, neededHeight, false, device.PresentationParameters.BackBufferFormat, DepthFormat.None, 0, usage);
				target.ContentLost += this.target_ContentLost;
				target.Disposing += this.target_Disposing;
			}
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x005B352E File Offset: 0x005B172E
		private void target_Disposing(object sender, EventArgs e)
		{
			this._wasPrepared = false;
			this._target = null;
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x005B353E File Offset: 0x005B173E
		private void target_ContentLost(object sender, EventArgs e)
		{
			this._wasPrepared = false;
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x005B3547 File Offset: 0x005B1747
		public void Reset()
		{
			this._wasPrepared = false;
			this._wasRequested = false;
			this._target = null;
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x005B3560 File Offset: 0x005B1760
		protected void PrepareARenderTarget_WithoutListeningToEvents(ref RenderTarget2D target, GraphicsDevice device, int neededWidth, int neededHeight, RenderTargetUsage usage)
		{
			if (target == null || target.IsDisposed || target.Width != neededWidth || target.Height != neededHeight)
			{
				target = new RenderTarget2D(device, neededWidth, neededHeight, false, device.PresentationParameters.BackBufferFormat, DepthFormat.None, 0, usage);
			}
		}

		// Token: 0x04005F7E RID: 24446
		protected RenderTarget2D _target;

		// Token: 0x04005F7F RID: 24447
		protected bool _wasPrepared;

		// Token: 0x04005F80 RID: 24448
		private bool _wasRequested;
	}
}
