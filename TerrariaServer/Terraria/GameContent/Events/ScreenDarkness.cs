using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.GameContent.Events
{
	// Token: 0x020008EC RID: 2284
	public class ScreenDarkness
	{
		// Token: 0x0600465C RID: 18012 RVA: 0x00672EAC File Offset: 0x006710AC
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

		// Token: 0x0600465D RID: 18013 RVA: 0x00673008 File Offset: 0x00671208
		public static void DrawBack(SpriteBatch spriteBatch)
		{
			if (ScreenDarkness.screenObstruction == 0f)
			{
				return;
			}
			Color color = Color.Black * ScreenDarkness.screenObstruction;
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(-2, -2, Main.screenWidth + 4, Main.screenHeight + 4), new Rectangle?(new Rectangle(0, 0, 1, 1)), color);
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x00673068 File Offset: 0x00671268
		public static void DrawFront(SpriteBatch spriteBatch)
		{
			if (ScreenDarkness.screenObstruction == 0f)
			{
				return;
			}
			Color color = ScreenDarkness.frontColor * ScreenDarkness.screenObstruction;
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(-2, -2, Main.screenWidth + 4, Main.screenHeight + 4), new Rectangle?(new Rectangle(0, 0, 1, 1)), color);
		}

		// Token: 0x04007112 RID: 28946
		public static float screenObstruction;

		// Token: 0x04007113 RID: 28947
		public static Color frontColor = new Color(0, 0, 120);
	}
}
