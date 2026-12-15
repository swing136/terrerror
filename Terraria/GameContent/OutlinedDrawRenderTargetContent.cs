using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x02000551 RID: 1361
	public class OutlinedDrawRenderTargetContent : AnOutlinedDrawRenderTargetContent
	{
		// Token: 0x060030C5 RID: 12485 RVA: 0x005BD03B File Offset: 0x005BB23B
		public void SetTexture(Texture2D texture)
		{
			if (this._theTexture == texture)
			{
				return;
			}
			this._theTexture = texture;
			this._wasPrepared = false;
			this.width = texture.Width + 8;
			this.height = texture.Height + 8;
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x005BD074 File Offset: 0x005BB274
		internal override void DrawTheContent(SpriteBatch spriteBatch)
		{
			spriteBatch.Draw(this._theTexture, new Vector2(4f, 4f), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x040060AE RID: 24750
		private Texture2D _theTexture;
	}
}
