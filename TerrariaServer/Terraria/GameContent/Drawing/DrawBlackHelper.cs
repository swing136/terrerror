using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x0200090B RID: 2315
	public struct DrawBlackHelper
	{
		// Token: 0x060047D1 RID: 18385 RVA: 0x0069D54E File Offset: 0x0069B74E
		public DrawBlackHelper(uint layer, Vector2 drawOffset)
		{
			this.layer = layer;
			this.drawOffset = drawOffset;
			this.y = 0;
			this.startX = 0;
			this.endX = 0;
		}

		// Token: 0x060047D2 RID: 18386 RVA: 0x0069D573 File Offset: 0x0069B773
		public void DrawBlack(int x, int y)
		{
			if (y == this.y && x == this.endX)
			{
				this.endX++;
				return;
			}
			this.EndStrip();
			this.y = y;
			this.startX = x;
			this.endX = x + 1;
		}

		// Token: 0x060047D3 RID: 18387 RVA: 0x0069D5B4 File Offset: 0x0069B7B4
		public void EndStrip()
		{
			if (this.startX == this.endX)
			{
				return;
			}
			if (Main.shimmerAlpha == 1f)
			{
				return;
			}
			Vector2 vector = new Vector2((float)(this.startX << 4), (float)(this.y << 4)) - Main.screenPosition + this.drawOffset;
			Main.tileBatch.SetLayer(this.layer, 0);
			Main.tileBatch.Draw(TextureAssets.BlackTile.Value, new Vector4(vector.X, vector.Y, (float)(this.endX - this.startX << 4), 16f), Color.Black);
		}

		// Token: 0x04007217 RID: 29207
		private readonly uint layer;

		// Token: 0x04007218 RID: 29208
		private readonly Vector2 drawOffset;

		// Token: 0x04007219 RID: 29209
		private int y;

		// Token: 0x0400721A RID: 29210
		private int startX;

		// Token: 0x0400721B RID: 29211
		private int endX;
	}
}
