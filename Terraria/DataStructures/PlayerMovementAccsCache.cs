using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAA RID: 2730
	public struct PlayerMovementAccsCache
	{
		// Token: 0x06004FD4 RID: 20436 RVA: 0x006D70B0 File Offset: 0x006D52B0
		public void CopyFrom(Player player)
		{
			if (this._readyToPaste)
			{
				return;
			}
			this._readyToPaste = true;
			this._mountPreventedFlight = !player.mount.CanUseWings;
			this._mountPreventedExtraJumps = player.mount.BlockExtraJumps;
			this.rocketTime = player.rocketTime;
			this.rocketDelay = player.rocketDelay;
			this.rocketDelay2 = player.rocketDelay2;
			this.wingTime = player.wingTime;
			this.jumpAgainCloud = player.canJumpAgain_Cloud;
			this.jumpAgainSandstorm = player.canJumpAgain_Sandstorm;
			this.jumpAgainBlizzard = player.canJumpAgain_Blizzard;
			this.jumpAgainFart = player.canJumpAgain_Fart;
			this.jumpAgainSail = player.canJumpAgain_Sail;
			this.jumpAgainUnicorn = player.canJumpAgain_Unicorn;
		}

		// Token: 0x06004FD5 RID: 20437 RVA: 0x006D716C File Offset: 0x006D536C
		public void PasteInto(Player player)
		{
			if (!this._readyToPaste)
			{
				return;
			}
			this._readyToPaste = false;
			if (this._mountPreventedFlight)
			{
				player.rocketTime = this.rocketTime;
				player.rocketDelay = this.rocketDelay;
				player.rocketDelay2 = this.rocketDelay2;
				player.wingTime = this.wingTime;
			}
			if (this._mountPreventedExtraJumps)
			{
				player.canJumpAgain_Cloud = this.jumpAgainCloud;
				player.canJumpAgain_Sandstorm = this.jumpAgainSandstorm;
				player.canJumpAgain_Blizzard = this.jumpAgainBlizzard;
				player.canJumpAgain_Fart = this.jumpAgainFart;
				player.canJumpAgain_Sail = this.jumpAgainSail;
				player.canJumpAgain_Unicorn = this.jumpAgainUnicorn;
			}
		}

		// Token: 0x04007714 RID: 30484
		private bool _readyToPaste;

		// Token: 0x04007715 RID: 30485
		private bool _mountPreventedFlight;

		// Token: 0x04007716 RID: 30486
		private bool _mountPreventedExtraJumps;

		// Token: 0x04007717 RID: 30487
		private int rocketTime;

		// Token: 0x04007718 RID: 30488
		private float wingTime;

		// Token: 0x04007719 RID: 30489
		private int rocketDelay;

		// Token: 0x0400771A RID: 30490
		private int rocketDelay2;

		// Token: 0x0400771B RID: 30491
		private bool jumpAgainCloud;

		// Token: 0x0400771C RID: 30492
		private bool jumpAgainSandstorm;

		// Token: 0x0400771D RID: 30493
		private bool jumpAgainBlizzard;

		// Token: 0x0400771E RID: 30494
		private bool jumpAgainFart;

		// Token: 0x0400771F RID: 30495
		private bool jumpAgainSail;

		// Token: 0x04007720 RID: 30496
		private bool jumpAgainUnicorn;
	}
}
