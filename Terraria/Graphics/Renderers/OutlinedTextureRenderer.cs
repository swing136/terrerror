using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004C5 RID: 1221
	public class OutlinedTextureRenderer : INeedRenderTargetContent
	{
		// Token: 0x06002E22 RID: 11810 RVA: 0x005AF0A2 File Offset: 0x005AD2A2
		public OutlinedTextureRenderer(Asset<Texture2D>[] matchingArray)
		{
			this._matchingArray = matchingArray;
			this.Reset();
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x005AF0B7 File Offset: 0x005AD2B7
		public void Reset()
		{
			this._contents = new OutlinedDrawRenderTargetContent[this._matchingArray.Length];
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x005AF0CC File Offset: 0x005AD2CC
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

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public bool IsReady
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x005AF15C File Offset: 0x005AD35C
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

		// Token: 0x06002E27 RID: 11815 RVA: 0x005AF1C0 File Offset: 0x005AD3C0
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

		// Token: 0x04005EDD RID: 24285
		private OutlinedDrawRenderTargetContent[] _contents;

		// Token: 0x04005EDE RID: 24286
		private Asset<Texture2D>[] _matchingArray;
	}
}
