using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000937 RID: 2359
	public class WhipTagEffect_Possession : WhipTagEffect
	{
		// Token: 0x060048D2 RID: 18642 RVA: 0x006930BB File Offset: 0x006912BB
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			Projectile.SpawnMoonLordWhipProc(optionalProjectile, npcHit, 20, 0);
			return true;
		}
	}
}
