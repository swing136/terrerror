using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000837 RID: 2103
	public class WhipTagEffect_Constellation : WhipTagEffect
	{
		// Token: 0x060042C6 RID: 17094 RVA: 0x006433F4 File Offset: 0x006415F4
		public override void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			owner.TagEffectStack.TryEnableProcOnNPC(5479, npcHit);
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x00643407 File Offset: 0x00641607
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return optionalProjectile != null && optionalProjectile.type == 1034;
		}
	}
}
