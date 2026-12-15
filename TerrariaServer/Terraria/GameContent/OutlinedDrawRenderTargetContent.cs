using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent
{
	// Token: 0x020004F5 RID: 1269
	public class OutlinedDrawRenderTargetContent : AnOutlinedDrawRenderTargetContent
	{
		// Token: 0x06002F1A RID: 12058 RVA: 0x005B38A3 File Offset: 0x005B1AA3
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

		// Token: 0x06002F1B RID: 12059 RVA: 0x005B38DC File Offset: 0x005B1ADC
		internal override void DrawTheContent(SpriteBatch spriteBatch)
		{
			spriteBatch.Draw(this._theTexture, new Vector2(4f, 4f), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x04005F89 RID: 24457
		private Texture2D _theTexture;
	}
}
