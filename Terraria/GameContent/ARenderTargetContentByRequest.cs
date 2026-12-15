using System;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x0200054E RID: 1358
	public abstract class ARenderTargetContentByRequest : INeedRenderTargetContent
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x005BCBEF File Offset: 0x005BADEF
		public bool IsReady
		{
			get
			{
				return this._wasPrepared;
			}
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x005BCBF7 File Offset: 0x005BADF7
		public void Request()
		{
			this._wasRequested = true;
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x005BCC00 File Offset: 0x005BAE00
		public RenderTarget2D GetTarget()
		{
			return this._target;
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x005BCC08 File Offset: 0x005BAE08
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

		// Token: 0x060030B7 RID: 12471
		protected abstract void HandleUseRequest(GraphicsDevice device, SpriteBatch spriteBatch);

		// Token: 0x060030B8 RID: 12472 RVA: 0x005BCC2C File Offset: 0x005BAE2C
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

		// Token: 0x060030B9 RID: 12473 RVA: 0x005BCCC6 File Offset: 0x005BAEC6
		private void target_Disposing(object sender, EventArgs e)
		{
			this._wasPrepared = false;
			this._target = null;
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x005BCCD6 File Offset: 0x005BAED6
		private void target_ContentLost(object sender, EventArgs e)
		{
			this._wasPrepared = false;
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x005BCCDF File Offset: 0x005BAEDF
		public void Reset()
		{
			this._wasPrepared = false;
			this._wasRequested = false;
			this._target = null;
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x005BCCF8 File Offset: 0x005BAEF8
		protected void PrepareARenderTarget_WithoutListeningToEvents(ref RenderTarget2D target, GraphicsDevice device, int neededWidth, int neededHeight, RenderTargetUsage usage)
		{
			if (target == null || target.IsDisposed || target.Width != neededWidth || target.Height != neededHeight)
			{
				target = new RenderTarget2D(device, neededWidth, neededHeight, false, device.PresentationParameters.BackBufferFormat, DepthFormat.None, 0, usage);
			}
		}

		// Token: 0x040060A3 RID: 24739
		protected RenderTarget2D _target;

		// Token: 0x040060A4 RID: 24740
		protected bool _wasPrepared;

		// Token: 0x040060A5 RID: 24741
		private bool _wasRequested;
	}
}
