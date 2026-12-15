using System;

namespace Terraria.Audio
{
	// Token: 0x02000B20 RID: 2848
	public class ProjectileAudioTracker
	{
		// Token: 0x06005243 RID: 21059 RVA: 0x006FA65D File Offset: 0x006F885D
		public ProjectileAudioTracker(Projectile proj)
		{
			this._expectedIndex = proj.whoAmI;
			this._expectedType = proj.type;
		}

		// Token: 0x06005244 RID: 21060 RVA: 0x006FA680 File Offset: 0x006F8880
		public bool IsActiveAndInGame()
		{
			if (Main.gameMenu)
			{
				return false;
			}
			Projectile projectile = Main.projectile[this._expectedIndex];
			return projectile.active && projectile.type == this._expectedType;
		}

		// Token: 0x040078F8 RID: 30968
		private int _expectedType;

		// Token: 0x040078F9 RID: 30969
		private int _expectedIndex;
	}
}
