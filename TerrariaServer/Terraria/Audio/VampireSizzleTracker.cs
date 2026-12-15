using System;

namespace Terraria.Audio
{
	// Token: 0x02000B21 RID: 2849
	public class VampireSizzleTracker
	{
		// Token: 0x06005245 RID: 21061 RVA: 0x006FA6BB File Offset: 0x006F88BB
		public VampireSizzleTracker(int whoAmI)
		{
			this._playerIndex = whoAmI;
		}

		// Token: 0x06005246 RID: 21062 RVA: 0x006FA6CA File Offset: 0x006F88CA
		public bool IsActiveAndInGame()
		{
			return !Main.gameMenu && Main.vampireSeed && Main.player[this._playerIndex].sunScorchCounter > 0;
		}

		// Token: 0x040078FA RID: 30970
		private int _playerIndex;
	}
}
