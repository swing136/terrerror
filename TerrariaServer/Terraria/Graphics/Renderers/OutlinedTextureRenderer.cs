using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004B2 RID: 1202
	public class OutlinedTextureRenderer : INeedRenderTargetContent
	{
		// Token: 0x06002CA8 RID: 11432 RVA: 0x005A25AE File Offset: 0x005A07AE
		public OutlinedTextureRenderer(Asset<Texture2D>[] matchingArray)
		{
			this._matchingArray = matchingArray;
			this.Reset();
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x005A25C3 File Offset: 0x005A07C3
		public void Reset()
		{
			this._contents = new OutlinedDrawRenderTargetContent[this._matchingArray.Length];
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x005A25D8 File Offset: 0x005A07D8
		public void DrawWithOutlines(int textureIndex, Vector2 position, Color color, float rotation, float scale, SpriteEffects effects)
		{
			if (this._contents[textureIndex] == null)
			{
				this._contents[textureIndex] = new OutlinedDrawRenderTargetContent();
				this._contents[textureIndex].SetTexture(this._matchingArray[textureIndex].Value);
			}
			OutlinedDrawRenderTargetContent outlinedDrawRenderTargetContent = this._contents[textureIndex];
			if (outlinedDrawRenderTargetContent.IsReady)
			{
				RenderTarget2D target = outlinedDrawRenderTargetContent.GetTarget();
				Main.spriteBatch.Draw(target, position, null, color, rotation, target.Size() / 2f, scale, effects, 0f);
				return;
			}
			outlinedDrawRenderTargetContent.Request();
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06002CAB RID: 11435 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public bool IsReady
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x005A2668 File Offset: 0x005A0868
		public bool RequestAndTryGet(int textureIndex, out RenderTarget2D renderTarget)
		{
			renderTarget = null;
			if (this._contents[textureIndex] == null)
			{
				this._contents[textureIndex] = new OutlinedDrawRenderTargetContent();
				this._contents[textureIndex].SetTexture(this._matchingArray[textureIndex].Value);
			}
			OutlinedDrawRenderTargetContent outlinedDrawRenderTargetContent = this._contents[textureIndex];
			if (!outlinedDrawRenderTargetContent.IsReady)
			{
				outlinedDrawRenderTargetContent.Request();
				return false;
			}
			renderTarget = outlinedDrawRenderTargetContent.GetTarget();
			return true;
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x005A26CC File Offset: 0x005A08CC
		public void PrepareRenderTarget(GraphicsDevice device, SpriteBatch spriteBatch)
		{
			for (int i = 0; i < this._contents.Length; i++)
			{
				if (this._contents[i] != null && !this._contents[i].IsReady)
				{
					this._contents[i].PrepareRenderTarget(device, spriteBatch);
				}
			}
		}

		// Token: 0x04005DD8 RID: 24024
		private OutlinedDrawRenderTargetContent[] _contents;

		// Token: 0x04005DD9 RID: 24025
		private Asset<Texture2D>[] _matchingArray;
	}
}
