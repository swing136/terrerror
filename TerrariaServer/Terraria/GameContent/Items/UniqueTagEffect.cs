using System;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200082D RID: 2093
	public abstract class UniqueTagEffect
	{
		// Token: 0x0600429A RID: 17050 RVA: 0x0012871C File Offset: 0x0012691C
		public virtual bool CanApplyTagToNPC(int npcType)
		{
			return true;
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnRemovedFromPlayer(Player owner)
		{
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnSetToPlayer(Player owner)
		{
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnTagAppliedToNPC(Player owner, NPC npc)
		{
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x0012871C File Offset: 0x0012691C
		public virtual bool CanRunHitEffects(Player owner, Projectile optionalProjectile, NPC npcHit)
		{
			return true;
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void ModifyTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public virtual bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return false;
		}

		// Token: 0x04006E01 RID: 28161
		public int TagDuration;
	}
}
