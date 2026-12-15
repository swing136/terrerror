using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008C6 RID: 2246
	public class EmptyHorizonRenderer : IHorizonRenderer
	{
		// Token: 0x0600458A RID: 17802 RVA: 0x00655354 File Offset: 0x00653554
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

		// Token: 0x0600458B RID: 17803 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void DrawLensFlare()
		{
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ModifyHorizonLight(ref Color color)
		{
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void DrawSun(Vector2 sunPosition)
		{
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void DrawSurfaceLayer(int layerIndex)
		{
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void CloudsStart()
		{
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x006553AC File Offset: 0x006535AC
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

		// Token: 0x06004591 RID: 17809 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void CloudsEnd()
		{
		}
	}
}
