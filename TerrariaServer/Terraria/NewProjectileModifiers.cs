using System;

namespace Terraria
{
	// Token: 0x020000B9 RID: 185
	public static class NewProjectileModifiers
	{
		// Token: 0x06001134 RID: 4404 RVA: 0x003E0AC9 File Offset: 0x003DECC9
		public static void HardmodeDungeonSkeletonShot(Projectile projectile)
		{
			projectile.timeLeft = 300;
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x003E0AD6 File Offset: 0x003DECD6
		public static void RainHazard(Projectile projectile)
		{
			projectile.netImportant = true;
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x003E0AE0 File Offset: 0x003DECE0
		public static void IchorDartUpdatePenetrate(Projectile projectile)
		{
			if (Main.myPlayer != projectile.owner)
			{
				return;
			}
			if (projectile.ai[1] >= 0f)
			{
				projectile.maxPenetrate = (projectile.penetrate = -1);
				return;
			}
			if (projectile.penetrate < 0)
			{
				projectile.maxPenetrate = (projectile.penetrate = 1);
			}
		}
	}
}
