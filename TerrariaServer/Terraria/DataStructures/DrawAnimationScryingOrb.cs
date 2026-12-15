using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADE RID: 2782
	public class DrawAnimationScryingOrb : DrawAnimation
	{
		// Token: 0x06005043 RID: 20547 RVA: 0x006D6E84 File Offset: 0x006D5084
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

		// Token: 0x06005044 RID: 20548 RVA: 0x006D6F7C File Offset: 0x006D517C
		public override Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
		{
			int frameY = (this._state == DrawAnimationScryingOrb.State.FrozenCenter) ? 0 : this.Frame;
			if (frameCounterOverride >= 0)
			{
				frameY = frameCounterOverride;
			}
			return texture.Frame(1, this.FrameCount, 0, frameY, 0, -2);
		}

		// Token: 0x04007784 RID: 30596
		private DrawAnimationScryingOrb.State _state;

		// Token: 0x04007785 RID: 30597
		private int _nextStateCounter;

		// Token: 0x04007786 RID: 30598
		private int _dir = 1;

		// Token: 0x02000ADF RID: 2783
		private enum State
		{
			// Token: 0x04007788 RID: 30600
			Moving,
			// Token: 0x04007789 RID: 30601
			Frozen,
			// Token: 0x0400778A RID: 30602
			FrozenCenter
		}
	}
}
