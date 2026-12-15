using System;

namespace Terraria.Audio
{
	// Token: 0x02000B22 RID: 2850
	public class VampireSizzleTracker
	{
		// Token: 0x0600524E RID: 21070 RVA: 0x006FC3E7 File Offset: 0x006FA5E7
		public VampireSizzleTracker(int whoAmI)
		{
			this._playerIndex = whoAmI;
		}

		// Token: 0x0600524F RID: 21071 RVA: 0x006FC3F6 File Offset: 0x006FA5F6
		public bool IsActiveAndInGame()
		{
			return !Main.gameMenu && Main.vampireSeed && Main.player[this._playerIndex].sunScorchCounter > 0;
		}

		// Token: 0x04007901 RID: 30977
		private int _playerIndex;
	}
}
