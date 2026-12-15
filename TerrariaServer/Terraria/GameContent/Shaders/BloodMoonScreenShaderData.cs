using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020006FB RID: 1787
	public class BloodMoonScreenShaderData : ScreenShaderData
	{
		// Token: 0x06003DBC RID: 15804 RVA: 0x00628754 File Offset: 0x00626954
		public BloodMoonScreenShaderData(string passName) : base(passName)
		{
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x0062A08C File Offset: 0x0062828C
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
