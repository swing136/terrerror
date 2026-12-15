using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200093E RID: 2366
	public class WhipTagEffect_Constellation : WhipTagEffect
	{
		// Token: 0x060048EB RID: 18667 RVA: 0x006935F8 File Offset: 0x006917F8
		public override void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			owner.TagEffectStack.TryEnableProcOnNPC(5479, npcHit);
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x0069360B File Offset: 0x0069180B
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return optionalProjectile != null && optionalProjectile.type == 1034;
		}
	}
}
