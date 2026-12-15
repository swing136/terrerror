using System;

namespace Terraria
{
	// Token: 0x02000076 RID: 118
	public static class NewProjectileModifiers
	{
		// Token: 0x06000629 RID: 1577 RVA: 0x0013BC65 File Offset: 0x00139E65
		public static void HardmodeDungeonSkeletonShot(Projectile projectile)
		{
			projectile.timeLeft = 300;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0013BC72 File Offset: 0x00139E72
		public static void RainHazard(Projectile projectile)
		{
			projectile.netImportant = true;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0013BC7C File Offset: 0x00139E7C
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
