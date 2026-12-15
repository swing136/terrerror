using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009F2 RID: 2546
	public class ScreenDarkness
	{
		// Token: 0x06004C5F RID: 19551 RVA: 0x006C14C0 File Offset: 0x006BF6C0
		public static void Update(SceneState sceneState, SceneMetrics metrics)
		{
			float target = 0f;
			float amount = 0.016666668f;
			Vector2 center = metrics.Center;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].active && Main.npc[i].type == 370 && Main.npc[i].Distance(center) < 3000f && (Main.npc[i].ai[0] >= 10f || (Main.npc[i].ai[0] == 9f && Main.npc[i].ai[2] > 120f)))
				{
					target = 0.95f;
					ScreenDarkness.frontColor = new Color(0, 0, 120) * 0.3f;
					amount = 0.03f;
				}
				if (Main.npc[i].active && Main.npc[i].type == 113 && Main.npc[i].Distance(center) < 3000f)
				{
					float num = Utils.Remap(Main.npc[i].Distance(center), 2000f, 3000f, 1f, 0f, true);
					target = Main.npc[i].localAI[1] * num;
					amount = 1f;
					ScreenDarkness.frontColor = Color.Black;
				}
			}
			sceneState.MoveTowards(ref ScreenDarkness.screenObstruction, target, amount);
		}

		// Token: 0x06004C60 RID: 19552 RVA: 0x006C161C File Offset: 0x006BF81C
		public static void DrawBack(SpriteBatch spriteBatch)
		{
			if (ScreenDarkness.screenObstruction == 0f)
			{
				return;
			}
			Color color = Color.Black * ScreenDarkness.screenObstruction;
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(-2, -2, Main.screenWidth + 4, Main.screenHeight + 4), new Rectangle?(new Rectangle(0, 0, 1, 1)), color);
		}

		// Token: 0x06004C61 RID: 19553 RVA: 0x006C167C File Offset: 0x006BF87C
		public static void DrawFront(SpriteBatch spriteBatch)
		{
			if (ScreenDarkness.screenObstruction == 0f)
			{
				return;
			}
			Color color = ScreenDarkness.frontColor * ScreenDarkness.screenObstruction;
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(-2, -2, Main.screenWidth + 4, Main.screenHeight + 4), new Rectangle?(new Rectangle(0, 0, 1, 1)), color);
		}

		// Token: 0x04007523 RID: 29987
		public static float screenObstruction;

		// Token: 0x04007524 RID: 29988
		public static Color frontColor = new Color(0, 0, 120);
	}
}
