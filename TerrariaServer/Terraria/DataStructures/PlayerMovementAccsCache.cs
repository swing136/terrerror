using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9E RID: 2718
	public struct PlayerMovementAccsCache
	{
		// Token: 0x06004F7F RID: 20351 RVA: 0x006D49B4 File Offset: 0x006D2BB4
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

		// Token: 0x06004F80 RID: 20352 RVA: 0x006D4A70 File Offset: 0x006D2C70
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

		// Token: 0x040076EB RID: 30443
		private bool _readyToPaste;

		// Token: 0x040076EC RID: 30444
		private bool _mountPreventedFlight;

		// Token: 0x040076ED RID: 30445
		private bool _mountPreventedExtraJumps;

		// Token: 0x040076EE RID: 30446
		private int rocketTime;

		// Token: 0x040076EF RID: 30447
		private float wingTime;

		// Token: 0x040076F0 RID: 30448
		private int rocketDelay;

		// Token: 0x040076F1 RID: 30449
		private int rocketDelay2;

		// Token: 0x040076F2 RID: 30450
		private bool jumpAgainCloud;

		// Token: 0x040076F3 RID: 30451
		private bool jumpAgainSandstorm;

		// Token: 0x040076F4 RID: 30452
		private bool jumpAgainBlizzard;

		// Token: 0x040076F5 RID: 30453
		private bool jumpAgainFart;

		// Token: 0x040076F6 RID: 30454
		private bool jumpAgainSail;

		// Token: 0x040076F7 RID: 30455
		private bool jumpAgainUnicorn;
	}
}
