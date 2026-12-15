using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADF RID: 2783
	public class DrawAnimationScryingOrb : DrawAnimation
	{
		// Token: 0x0600504C RID: 20556 RVA: 0x006D8BB0 File Offset: 0x006D6DB0
		public override void Update()
		{
			int num = this.FrameCounter + 1;
			this.FrameCounter = num;
			if (num < this.TicksPerFrame)
			{
				return;
			}
			this.FrameCounter = 0;
			num = this._nextStateCounter - 1;
			this._nextStateCounter = num;
			if (num <= 0)
			{
				if (this._state == DrawAnimationScryingOrb.State.Moving)
				{
					this._state = ((Main.rand.Next(4) == 0) ? DrawAnimationScryingOrb.State.FrozenCenter : DrawAnimationScryingOrb.State.Frozen);
					this._nextStateCounter = Main.rand.Next(7, 10);
					return;
				}
				this._state = DrawAnimationScryingOrb.State.Moving;
				this._nextStateCounter = Main.rand.Next(3, 9);
				if (Main.rand.Next(4) == 0)
				{
					this._dir *= -1;
					return;
				}
			}
			else if (this._state == DrawAnimationScryingOrb.State.Moving)
			{
				this.Frame += this._dir;
				if (this.Frame >= this.FrameCount)
				{
					this.Frame = 1;
					return;
				}
				if (this.Frame <= 0)
				{
					this.Frame = this.FrameCount - 1;
				}
			}
		}

		// Token: 0x0600504D RID: 20557 RVA: 0x006D8CA8 File Offset: 0x006D6EA8
		public override Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
		{
			int frameY = (this._state == DrawAnimationScryingOrb.State.FrozenCenter) ? 0 : this.Frame;
			if (frameCounterOverride >= 0)
			{
				frameY = frameCounterOverride;
			}
			return texture.Frame(1, this.FrameCount, 0, frameY, 0, -2);
		}

		// Token: 0x0400778B RID: 30603
		private DrawAnimationScryingOrb.State _state;

		// Token: 0x0400778C RID: 30604
		private int _nextStateCounter;

		// Token: 0x0400778D RID: 30605
		private int _dir = 1;

		// Token: 0x02000AE0 RID: 2784
		private enum State
		{
			// Token: 0x0400778F RID: 30607
			Moving,
			// Token: 0x04007790 RID: 30608
			Frozen,
			// Token: 0x04007791 RID: 30609
			FrozenCenter
		}
	}
}
