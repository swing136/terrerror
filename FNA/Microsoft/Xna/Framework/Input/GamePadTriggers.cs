using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x02000064 RID: 100
	public struct GamePadTriggers
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00023059 File Offset: 0x00021259
		public float Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x00023061 File Offset: 0x00021261
		public float Right
		{
			get
			{
				return this.right;
			}
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00023069 File Offset: 0x00021269
		public GamePadTriggers(float leftTrigger, float rightTrigger)
		{
			this.left = MathHelper.Clamp(leftTrigger, 0f, 1f);
			this.right = MathHelper.Clamp(rightTrigger, 0f, 1f);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00023098 File Offset: 0x00021298
		internal GamePadTriggers(float leftTrigger, float rightTrigger, GamePadDeadZone deadZoneMode)
		{
			if (deadZoneMode == GamePadDeadZone.None)
			{
				this.left = MathHelper.Clamp(leftTrigger, 0f, 1f);
				this.right = MathHelper.Clamp(rightTrigger, 0f, 1f);
				return;
			}
			this.left = MathHelper.Clamp(GamePad.ExcludeAxisDeadZone(leftTrigger, 0.11764706f), 0f, 1f);
			this.right = MathHelper.Clamp(GamePad.ExcludeAxisDeadZone(rightTrigger, 0.11764706f), 0f, 1f);
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00023115 File Offset: 0x00021315
		public static bool operator ==(GamePadTriggers left, GamePadTriggers right)
		{
			return MathHelper.WithinEpsilon(left.left, right.left) && MathHelper.WithinEpsilon(left.right, right.right);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0002313D File Offset: 0x0002133D
		public static bool operator !=(GamePadTriggers left, GamePadTriggers right)
		{
			return !(left == right);
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00023149 File Offset: 0x00021349
		public override bool Equals(object obj)
		{
			return obj is GamePadTriggers && this == (GamePadTriggers)obj;
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00023168 File Offset: 0x00021368
		public override int GetHashCode()
		{
			return this.Left.GetHashCode() + this.Right.GetHashCode();
		}

		// Token: 0x040006A5 RID: 1701
		private float left;

		// Token: 0x040006A6 RID: 1702
		private float right;
	}
}
