using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008F0 RID: 2288
	public class EmptyHorizonRenderer : IHorizonRenderer
	{
		// Token: 0x06004676 RID: 18038 RVA: 0x006739E4 File Offset: 0x00671BE4
		public void DrawHorizon()
		{
			if (!Main.ShouldDrawSurfaceBackground())
			{
				return;
			}
			foreach (BackgroundGradientDrawer backgroundGradientDrawer in SunGradients.BackgroundDrawers)
			{
				backgroundGradientDrawer.Draw();
			}
		}

		// Token: 0x06004677 RID: 18039 RVA: 0x0001997E File Offset: 0x00017B7E
		public void DrawLensFlare()
		{
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ModifyHorizonLight(ref Color color)
		{
		}

		// Token: 0x06004679 RID: 18041 RVA: 0x0001997E File Offset: 0x00017B7E
		public void DrawSun(Vector2 sunPosition)
		{
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x0001997E File Offset: 0x00017B7E
		public void DrawSurfaceLayer(int layerIndex)
		{
		}

		// Token: 0x0600467B RID: 18043 RVA: 0x0001997E File Offset: 0x00017B7E
		public void CloudsStart()
		{
		}

		// Token: 0x0600467C RID: 18044 RVA: 0x00673A3C File Offset: 0x00671C3C
		public void DrawCloud(float globalCloudAlpha, Cloud theCloud, int cloudPass, float cY)
		{
			Asset<Texture2D> asset = TextureAssets.Cloud[theCloud.type];
			Color value = theCloud.cloudColor(Main.ColorOfTheSkies);
			if (cloudPass == 1)
			{
				float num = theCloud.scale * 0.8f;
				float num2 = (theCloud.scale + 1f) / 2f * 0.9f;
				value.R = (byte)((float)value.R * num);
				value.G = (byte)((float)value.G * num2);
			}
			if (Main.atmo < 1f)
			{
				value *= Main.atmo;
			}
			Main.spriteBatch.Draw(asset.Value, new Vector2(theCloud.position.X, cY) + asset.Size() / 2f, null, value * globalCloudAlpha, theCloud.rotation, asset.Size() / 2f, theCloud.scale, theCloud.spriteDir, 0f);
		}

		// Token: 0x0600467D RID: 18045 RVA: 0x0001997E File Offset: 0x00017B7E
		public void CloudsEnd()
		{
		}
	}
}
