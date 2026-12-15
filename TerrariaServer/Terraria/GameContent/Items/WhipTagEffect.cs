using System;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200082E RID: 2094
	public class WhipTagEffect : UniqueTagEffect
	{
		// Token: 0x060042A4 RID: 17060 RVA: 0x00642D5C File Offset: 0x00640F5C
		public WhipTagEffect()
		{
			this.TagDuration = 240;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x00642D70 File Offset: 0x00640F70
		public override bool CanApplyTagToNPC(int npcType)
		{
			NPCDebuffImmunityData npcdebuffImmunityData;
			return !NPCID.Sets.DebuffImmunitySets.TryGetValue(npcType, out npcdebuffImmunityData) || npcdebuffImmunityData == null || !npcdebuffImmunityData.ImmuneToWhips;
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x00642D9C File Offset: 0x00640F9C
		public override void OnRemovedFromPlayer(Player player)
		{
			if (player == Main.LocalPlayer)
			{
				player.ClearBuff(this.PlayerBuffId);
			}
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x00642DB2 File Offset: 0x00640FB2
		public override void OnTagAppliedToNPC(Player player, NPC npc)
		{
			if (player == Main.LocalPlayer)
			{
				this.AddTheBuff(player);
			}
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x00642DC4 File Offset: 0x00640FC4
		protected void AddTheBuff(Player player)
		{
			if (this.PlayerBuffAppliedManually)
			{
				return;
			}
			if (this.PlayerBuffId <= 0)
			{
				return;
			}
			int time = (int)((float)this.PlayerBuffTime * player.tagEffectDuration);
			player.AddBuff(this.PlayerBuffId, time, false);
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x00642E02 File Offset: 0x00641002
		public override void ModifyTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			changes.AddProjectileTagDamage = true;
			changes.AddedBaseDamage += this.TagDamage;
			if (Main.rand.Next(100) < this.CritChance)
			{
				changes.Crit = new bool?(true);
			}
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x00642E3E File Offset: 0x0064103E
		public override bool CanRunHitEffects(Player owner, Projectile optionalProjectile, NPC npcHit)
		{
			return optionalProjectile != null && optionalProjectile.OwnedBySomeone && (optionalProjectile.minion || ProjectileID.Sets.MinionShot[optionalProjectile.type] || optionalProjectile.sentry || ProjectileID.Sets.SentryShot[optionalProjectile.type]);
		}

		// Token: 0x04006E02 RID: 28162
		public int PlayerBuffId;

		// Token: 0x04006E03 RID: 28163
		public int PlayerBuffTime;

		// Token: 0x04006E04 RID: 28164
		public bool PlayerBuffAppliedManually;

		// Token: 0x04006E05 RID: 28165
		public int CritChance;

		// Token: 0x04006E06 RID: 28166
		public int TagDamage;

		// Token: 0x04006E07 RID: 28167
		private const int generalWhipMarkDuration = 240;
	}
}
