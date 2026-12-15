using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000934 RID: 2356
	public abstract class UniqueTagEffect
	{
		// Token: 0x060048BF RID: 18623 RVA: 0x0003AE5D File Offset: 0x0003905D
		public virtual bool CanApplyTagToNPC(int npcType)
		{
			return true;
		}

		// Token: 0x060048C0 RID: 18624 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnRemovedFromPlayer(Player owner)
		{
		}

		// Token: 0x060048C1 RID: 18625 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnSetToPlayer(Player owner)
		{
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnTagAppliedToNPC(Player owner, NPC npc)
		{
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x0003AE5D File Offset: 0x0003905D
		public virtual bool CanRunHitEffects(Player owner, Projectile optionalProjectile, NPC npcHit)
		{
			return true;
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void ModifyTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
		}

		// Token: 0x060048C5 RID: 18629 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
		}

		// Token: 0x060048C7 RID: 18631 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public virtual bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return false;
		}

		// Token: 0x04007223 RID: 29219
		public int TagDuration;
	}
}
