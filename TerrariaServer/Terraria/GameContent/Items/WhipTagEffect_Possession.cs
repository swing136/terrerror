using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000830 RID: 2096
	public class WhipTagEffect_Possession : WhipTagEffect
	{
		// Token: 0x060042AD RID: 17069 RVA: 0x00642EB7 File Offset: 0x006410B7
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			Projectile.SpawnMoonLordWhipProc(optionalProjectile, npcHit, 20, 0);
			return true;
		}
	}
}
