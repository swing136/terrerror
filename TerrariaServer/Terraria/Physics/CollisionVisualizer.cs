using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Physics
{
	// Token: 0x02000352 RID: 850
	public static class CollisionVisualizer
	{
		// Token: 0x06002684 RID: 9860 RVA: 0x005401D4 File Offset: 0x0053E3D4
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

		// Token: 0x06002685 RID: 9861 RVA: 0x00540258 File Offset: 0x0053E458
		public static void VisualizeRects(Rectangle attacker, Rectangle target, bool needsCanHitCheck)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Utils.DrawLine(Main.spriteBatch, new Vector2((float)(attacker.Left + attacker.Width / 2), (float)attacker.Top), new Vector2((float)(attacker.Left + attacker.Width / 2), (float)attacker.Bottom), CollisionVisualizer.colorSelf, CollisionVisualizer.colorSelf, (float)attacker.Width);
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x005402C4 File Offset: 0x0053E4C4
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

		// Token: 0x06002687 RID: 9863 RVA: 0x00540350 File Offset: 0x0053E550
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

		// Token: 0x06002688 RID: 9864 RVA: 0x005403DB File Offset: 0x0053E5DB
		public static void VisualizeAABBvLine(Rectangle targetRect, Vector2 lineStart, Vector2 lineEnd, float lineWidth)
		{
			if (!CollisionVisualizer.enabled)
			{
				return;
			}
			Utils.DrawLine(Main.spriteBatch, lineStart, lineEnd, CollisionVisualizer.colorSelf, CollisionVisualizer.colorSelf, lineWidth);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x005403FC File Offset: 0x0053E5FC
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

		// Token: 0x04001ED2 RID: 7890
		public static bool enabled;

		// Token: 0x04001ED3 RID: 7891
		public static Color colorSelf;

		// Token: 0x04001ED4 RID: 7892
		public static Color colorTarget;
	}
}
