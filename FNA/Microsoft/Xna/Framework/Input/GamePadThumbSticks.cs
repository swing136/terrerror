using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x02000063 RID: 99
	public struct GamePadThumbSticks
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x00022D9A File Offset: 0x00020F9A
		public Vector2 Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x00022DA2 File Offset: 0x00020FA2
		public Vector2 Right
		{
			get
			{
				return this.right;
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x00022DAA File Offset: 0x00020FAA
		public GamePadThumbSticks(Vector2 leftPosition, Vector2 rightPosition)
		{
			this.left = leftPosition;
			this.right = rightPosition;
			this.ApplySquareClamp();
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00022DC0 File Offset: 0x00020FC0
		internal GamePadThumbSticks(Vector2 leftPosition, Vector2 rightPosition, GamePadDeadZone deadZoneMode)
		{
			this.left = leftPosition;
			this.right = rightPosition;
			this.ApplyDeadZone(deadZoneMode);
			if (deadZoneMode == GamePadDeadZone.Circular)
			{
				this.ApplyCircularClamp();
				return;
			}
			this.ApplySquareClamp();
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00022DE8 File Offset: 0x00020FE8
		private void ApplyDeadZone(GamePadDeadZone dz)
		{
			switch (dz)
			{
			case GamePadDeadZone.None:
				break;
			case GamePadDeadZone.IndependentAxes:
				this.left.X = GamePad.ExcludeAxisDeadZone(this.left.X, 0.23953247f);
				this.left.Y = GamePad.ExcludeAxisDeadZone(this.left.Y, 0.23953247f);
				this.right.X = GamePad.ExcludeAxisDeadZone(this.right.X, 0.26516724f);
				this.right.Y = GamePad.ExcludeAxisDeadZone(this.right.Y, 0.26516724f);
				return;
			case GamePadDeadZone.Circular:
				this.left = GamePadThumbSticks.ExcludeCircularDeadZone(this.left, 0.23953247f);
				this.right = GamePadThumbSticks.ExcludeCircularDeadZone(this.right, 0.26516724f);
				break;
			default:
				return;
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00022EB8 File Offset: 0x000210B8
		private void ApplySquareClamp()
		{
			this.left.X = MathHelper.Clamp(this.left.X, -1f, 1f);
			this.left.Y = MathHelper.Clamp(this.left.Y, -1f, 1f);
			this.right.X = MathHelper.Clamp(this.right.X, -1f, 1f);
			this.right.Y = MathHelper.Clamp(this.right.Y, -1f, 1f);
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00022F59 File Offset: 0x00021159
		private void ApplyCircularClamp()
		{
			if (this.left.LengthSquared() > 1f)
			{
				this.left.Normalize();
			}
			if (this.right.LengthSquared() > 1f)
			{
				this.right.Normalize();
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00022F98 File Offset: 0x00021198
		private static Vector2 ExcludeCircularDeadZone(Vector2 value, float deadZone)
		{
			float num = value.Length();
			if (num <= deadZone)
			{
				return Vector2.Zero;
			}
			float num2 = (num - deadZone) / (1f - deadZone);
			return value * (num2 / num);
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00022FCC File Offset: 0x000211CC
		public static bool operator ==(GamePadThumbSticks left, GamePadThumbSticks right)
		{
			return left.left == right.left && left.right == right.right;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00022FF4 File Offset: 0x000211F4
		public static bool operator !=(GamePadThumbSticks left, GamePadThumbSticks right)
		{
			return !(left == right);
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x00023000 File Offset: 0x00021200
		public override bool Equals(object obj)
		{
			return obj is GamePadThumbSticks && this == (GamePadThumbSticks)obj;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00023020 File Offset: 0x00021220
		public override int GetHashCode()
		{
			return this.Left.GetHashCode() + 37 * this.Right.GetHashCode();
		}

		// Token: 0x040006A3 RID: 1699
		private Vector2 left;

		// Token: 0x040006A4 RID: 1700
		private Vector2 right;
	}
}
