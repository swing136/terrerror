using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008F8 RID: 2296
	public struct LensFlareElement
	{
		// Token: 0x060046C9 RID: 18121 RVA: 0x00676354 File Offset: 0x00674554
		public void Draw(SpriteBatch spriteBatch, Vector2 sunPosition, Vector2 screenCenterPosition, float intensity)
		{
			if (intensity == 0f)
			{
				return;
			}
			Player localPlayer = Main.LocalPlayer;
			int availableAdvancedShadowsCount = localPlayer.availableAdvancedShadowsCount;
			Vector2 v = localPlayer.GetAdvancedShadow(0).Position - localPlayer.GetAdvancedShadow(Math.Min(4, availableAdvancedShadowsCount - 1)).Position;
			float num = Vector2.Dot(v.SafeNormalize(Vector2.UnitX), (sunPosition - screenCenterPosition).SafeNormalize(-Vector2.UnitY)) * v.Length();
			for (int i = 0; i < this.RepeatTimes; i++)
			{
				float scale = this.ScaleStart + this.ScaleOverIndex * (float)i;
				Color color = this.Color * (1f + this.IntensityOverIndex * (float)i) * intensity;
				float num2 = this.DistanceStart + this.DistanceAlongIndex * (float)i;
				num2 += num * -0.0002f;
				num2 %= 1f;
				Vector2 position = Vector2.Lerp(sunPosition, screenCenterPosition, num2 * 2f);
				float num3 = (screenCenterPosition - sunPosition).ToRotation() + this.Rotation;
				if (this.Rotation == 0f)
				{
					num3 += Main.screenPosition.Y * 0.001f;
				}
				spriteBatch.Draw(this.Texture.Value, position, null, color, num3, this.Texture.Size() / 2f, scale, SpriteEffects.None, 0f);
			}
		}

		// Token: 0x0400713E RID: 28990
		public Asset<Texture2D> Texture;

		// Token: 0x0400713F RID: 28991
		public int RepeatTimes;

		// Token: 0x04007140 RID: 28992
		public float ScaleStart;

		// Token: 0x04007141 RID: 28993
		public float ScaleOverIndex;

		// Token: 0x04007142 RID: 28994
		public float DistanceStart;

		// Token: 0x04007143 RID: 28995
		public float DistanceAlongIndex;

		// Token: 0x04007144 RID: 28996
		public Color Color;

		// Token: 0x04007145 RID: 28997
		public float IntensityOverIndex;

		// Token: 0x04007146 RID: 28998
		public float Rotation;
	}
}
