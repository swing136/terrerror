using System;
using Terraria.DataStructures;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000935 RID: 2357
	public class WhipTagEffect : UniqueTagEffect
	{
		// Token: 0x060048C9 RID: 18633 RVA: 0x00692F60 File Offset: 0x00691160
		public WhipTagEffect()
		{
			this.TagDuration = 240;
		}

		// Token: 0x060048CA RID: 18634 RVA: 0x00692F74 File Offset: 0x00691174
		public override bool CanApplyTagToNPC(int npcType)
		{
			NPCDebuffImmunityData npcdebuffImmunityData;
			return !NPCID.Sets.DebuffImmunitySets.TryGetValue(npcType, out npcdebuffImmunityData) || npcdebuffImmunityData == null || !npcdebuffImmunityData.ImmuneToWhips;
		}

		// Token: 0x060048CB RID: 18635 RVA: 0x00692FA0 File Offset: 0x006911A0
		public override void OnRemovedFromPlayer(Player player)
		{
			if (player == Main.LocalPlayer)
			{
				player.ClearBuff(this.PlayerBuffId);
			}
		}

		// Token: 0x060048CC RID: 18636 RVA: 0x00692FB6 File Offset: 0x006911B6
		public override void OnTagAppliedToNPC(Player player, NPC npc)
		{
			if (player == Main.LocalPlayer)
			{
				this.AddTheBuff(player);
			}
		}

		// Token: 0x060048CD RID: 18637 RVA: 0x00692FC8 File Offset: 0x006911C8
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

		// Token: 0x060048CE RID: 18638 RVA: 0x00693006 File Offset: 0x00691206
		public override void ModifyTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			changes.AddProjectileTagDamage = true;
			changes.AddedBaseDamage += this.TagDamage;
			if (Main.rand.Next(100) < this.CritChance)
			{
				changes.Crit = new bool?(true);
			}
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x00693042 File Offset: 0x00691242
		public override bool CanRunHitEffects(Player owner, Projectile optionalProjectile, NPC npcHit)
		{
			return optionalProjectile != null && optionalProjectile.OwnedBySomeone && (optionalProjectile.minion || ProjectileID.Sets.MinionShot[optionalProjectile.type] || optionalProjectile.sentry || ProjectileID.Sets.SentryShot[optionalProjectile.type]);
		}

		// Token: 0x04007224 RID: 29220
		public int PlayerBuffId;

		// Token: 0x04007225 RID: 29221
		public int PlayerBuffTime;

		// Token: 0x04007226 RID: 29222
		public bool PlayerBuffAppliedManually;

		// Token: 0x04007227 RID: 29223
		public int CritChance;

		// Token: 0x04007228 RID: 29224
		public int TagDamage;

		// Token: 0x04007229 RID: 29225
		private const int generalWhipMarkDuration = 240;
	}
}
