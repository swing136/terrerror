using System;

namespace Terraria.Audio
{
	// Token: 0x02000B21 RID: 2849
	public class ProjectileAudioTracker
	{
		// Token: 0x0600524C RID: 21068 RVA: 0x006FC389 File Offset: 0x006FA589
		public ProjectileAudioTracker(Projectile proj)
		{
			this._expectedIndex = proj.whoAmI;
			this._expectedType = proj.type;
		}

		// Token: 0x0600524D RID: 21069 RVA: 0x006FC3AC File Offset: 0x006FA5AC
		public bool IsActiveAndInGame()
		{
			if (Main.gameMenu)
			{
				return false;
			}
			Projectile projectile = Main.projectile[this._expectedIndex];
			return projectile.active && projectile.type == this._expectedType;
		}

		// Token: 0x040078FF RID: 30975
		private int _expectedType;

		// Token: 0x04007900 RID: 30976
		private int _expectedIndex;
	}
}
