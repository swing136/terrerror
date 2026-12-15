using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008CE RID: 2254
	public struct LensFlareElement
	{
		// Token: 0x060045DD RID: 17885 RVA: 0x00657CC4 File Offset: 0x00655EC4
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

		// Token: 0x04006FFB RID: 28667
		public Asset<Texture2D> Texture;

		// Token: 0x04006FFC RID: 28668
		public int RepeatTimes;

		// Token: 0x04006FFD RID: 28669
		public float ScaleStart;

		// Token: 0x04006FFE RID: 28670
		public float ScaleOverIndex;

		// Token: 0x04006FFF RID: 28671
		public float DistanceStart;

		// Token: 0x04007000 RID: 28672
		public float DistanceAlongIndex;

		// Token: 0x04007001 RID: 28673
		public Color Color;

		// Token: 0x04007002 RID: 28674
		public float IntensityOverIndex;

		// Token: 0x04007003 RID: 28675
		public float Rotation;
	}
}
