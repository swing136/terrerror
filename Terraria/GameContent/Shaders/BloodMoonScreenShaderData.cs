using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020005CA RID: 1482
	public class BloodMoonScreenShaderData : ScreenShaderData
	{
		// Token: 0x0600337B RID: 13179 RVA: 0x005D550C File Offset: 0x005D370C
		public BloodMoonScreenShaderData(string passName) : base(passName)
		{
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x005D6E44 File Offset: 0x005D5044
		public override void Update(GameTime gameTime)
		{
			float num = 1f - Utils.SmoothStep((float)Main.worldSurface + 50f, (float)Main.rockLayer + 100f, (Main.screenPosition.Y + (float)(Main.screenHeight / 2)) / 16f);
			if (Main.remixWorld)
			{
				num = Utils.SmoothStep((float)(Main.rockLayer + Main.worldSurface) / 2f, (float)Main.rockLayer, (Main.screenPosition.Y + (float)(Main.screenHeight / 2)) / 16f);
			}
			if (Main.shimmerAlpha > 0f)
			{
				num *= 1f - Main.shimmerAlpha;
			}
			base.UseOpacity(num * 0.75f);
		}
	}
}
