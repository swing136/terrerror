using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Physics
{
	// Token: 0x02000446 RID: 1094
	public static class CollisionVisualizer
	{
		// Token: 0x06002B46 RID: 11078 RVA: 0x00594064 File Offset: 0x00592264
		public static void VisualizeElipticalLine(Vector2 attacker, Vector2 target, float allowedDistance, float squishX, float squishY, bool needsCanHitCheck)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Vector2 vector = (target - attacker).SafeNormalize(Vector2.UnitX);
			vector.X /= squishX;
			vector.Y /= squishY;
			Vector2 value = Vector2.Zero.MoveTowards(target - attacker, allowedDistance) * new Vector2(squishX, squishY);
			Utils.DrawLine(Main.spriteBatch, attacker, attacker + value, CollisionVisualizer.colorSelf, CollisionVisualizer.colorSelf, 8f);
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x005940E8 File Offset: 0x005922E8
		public static void VisualizeRects(Rectangle attacker, Rectangle target, bool needsCanHitCheck)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Utils.DrawLine(Main.spriteBatch, new Vector2((float)(attacker.Left + attacker.Width / 2), (float)attacker.Top), new Vector2((float)(attacker.Left + attacker.Width / 2), (float)attacker.Bottom), CollisionVisualizer.colorSelf, CollisionVisualizer.colorSelf, (float)attacker.Width);
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x00594154 File Offset: 0x00592354
		public static void VisualizeConeFast(Vector2 attacker, Rectangle targetRect, float correctedAngle, float maximumAngle, float allowedDistance, bool needsCanHitCheck)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Color color = CollisionVisualizer.colorSelf * 0.3f;
			for (float num = maximumAngle; num > 0f; num -= 0.017453292f)
			{
				Vector2 value = (correctedAngle - num).ToRotationVector2();
				Vector2 value2 = (correctedAngle + num).ToRotationVector2();
				Utils.DrawLine(Main.spriteBatch, attacker, attacker + value * allowedDistance, color, color, 4f);
				Utils.DrawLine(Main.spriteBatch, attacker, attacker + value2 * allowedDistance, color, color, 4f);
			}
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x005941E0 File Offset: 0x005923E0
		public static void VisualizeConeSlow(Vector2 attacker, Rectangle targetRect, float correctedAngle, float maximumAngle, float allowedDistance, bool needsCanHitCheck)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Color color = CollisionVisualizer.colorSelf * 0.3f;
			for (float num = maximumAngle; num > 0f; num -= 0.017453292f)
			{
				Vector2 value = (correctedAngle - num).ToRotationVector2();
				Vector2 value2 = (correctedAngle + num).ToRotationVector2();
				Utils.DrawLine(Main.spriteBatch, attacker, attacker + value * allowedDistance, color, color, 4f);
				Utils.DrawLine(Main.spriteBatch, attacker, attacker + value2 * allowedDistance, color, color, 4f);
			}
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x0059426B File Offset: 0x0059246B
		public static void VisualizeAABBvLine(Rectangle targetRect, Vector2 lineStart, Vector2 lineEnd, float lineWidth)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Utils.DrawLine(Main.spriteBatch, lineStart, lineEnd, CollisionVisualizer.colorSelf, CollisionVisualizer.colorSelf, lineWidth);
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x0059428C File Offset: 0x0059248C
		public static void VisualizeAABBvMultiPoint(Rectangle targetRectangle, MultiPointHitbox lightning)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			foreach (Vector2 center in lightning.Points)
			{
				Utils.DrawRect(Main.spriteBatch, Utils.CenteredRectangle(center, new Vector2(4f, 4f)), CollisionVisualizer.colorSelf);
			}
		}

		// Token: 0x04005BF9 RID: 23545
		public static bool enabled;

		// Token: 0x04005BFA RID: 23546
		public static Color colorSelf;

		// Token: 0x04005BFB RID: 23547
		public static Color colorTarget;
	}
}
