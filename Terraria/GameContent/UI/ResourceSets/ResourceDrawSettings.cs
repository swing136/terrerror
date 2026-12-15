using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x02000831 RID: 2097
	public struct ResourceDrawSettings
	{
		// Token: 0x060041A6 RID: 16806 RVA: 0x0063B3B0 File Offset: 0x006395B0
		public void Draw(SpriteBatch spriteBatch, ref bool isHovered)
		{
			int elementCount = this.ElementCount;
			Vector2 value = this.TopLeftAnchor;
			Point value2 = Main.MouseScreen.ToPoint();
			for (int i = 0; i < elementCount; i++)
			{
				int elementIndex = i + this.ElementIndexOffset;
				Asset<Texture2D> asset;
				Vector2 value3;
				float scale;
				Rectangle? rectangle;
				this.GetTextureMethod(elementIndex, this.ElementIndexOffset, this.ElementIndexOffset + elementCount - 1, out asset, out value3, out scale, out rectangle);
				Rectangle rectangle2 = asset.Frame(1, 1, 0, 0, 0, 0);
				if (rectangle != null)
				{
					rectangle2 = rectangle.Value;
				}
				Vector2 vector = value + value3;
				Vector2 vector2 = this.OffsetSpriteAnchor + rectangle2.Size() * this.OffsetSpriteAnchorByTexturePercentile;
				Rectangle rectangle3 = rectangle2;
				rectangle3.X += (int)(vector.X - vector2.X);
				rectangle3.Y += (int)(vector.Y - vector2.Y);
				if (rectangle3.Contains(value2))
				{
					isHovered = true;
				}
				spriteBatch.Draw(asset.Value, vector, new Rectangle?(rectangle2), Color.White, 0f, vector2, scale, SpriteEffects.None, 0f);
				value += this.OffsetPerDraw + rectangle2.Size() * this.OffsetPerDrawByTexturePercentile;
			}
		}

		// Token: 0x04006D13 RID: 27923
		public Vector2 TopLeftAnchor;

		// Token: 0x04006D14 RID: 27924
		public int ElementCount;

		// Token: 0x04006D15 RID: 27925
		public int ElementIndexOffset;

		// Token: 0x04006D16 RID: 27926
		public ResourceDrawSettings.TextureGetter GetTextureMethod;

		// Token: 0x04006D17 RID: 27927
		public Vector2 OffsetPerDraw;

		// Token: 0x04006D18 RID: 27928
		public Vector2 OffsetPerDrawByTexturePercentile;

		// Token: 0x04006D19 RID: 27929
		public Vector2 OffsetSpriteAnchor;

		// Token: 0x04006D1A RID: 27930
		public Vector2 OffsetSpriteAnchorByTexturePercentile;

		// Token: 0x02000832 RID: 2098
		// (Invoke) Token: 0x060041A8 RID: 16808
		public delegate void TextureGetter(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> texture, out Vector2 drawOffset, out float drawScale, out Rectangle? sourceRect);
	}
}
