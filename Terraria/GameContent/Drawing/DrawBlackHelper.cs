using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008E1 RID: 2273
	public struct DrawBlackHelper
	{
		// Token: 0x060046E5 RID: 18149 RVA: 0x0067EEBE File Offset: 0x0067D0BE
		public DrawBlackHelper(uint layer, Vector2 drawOffset)
		{
			this.layer = layer;
			this.drawOffset = drawOffset;
			this.y = 0;
			this.startX = 0;
			this.endX = 0;
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x0067EEE3 File Offset: 0x0067D0E3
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

		// Token: 0x060046E7 RID: 18151 RVA: 0x0067EF24 File Offset: 0x0067D124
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

		// Token: 0x040070D4 RID: 28884
		private readonly uint layer;

		// Token: 0x040070D5 RID: 28885
		private readonly Vector2 drawOffset;

		// Token: 0x040070D6 RID: 28886
		private int y;

		// Token: 0x040070D7 RID: 28887
		private int startX;

		// Token: 0x040070D8 RID: 28888
		private int endX;
	}
}
