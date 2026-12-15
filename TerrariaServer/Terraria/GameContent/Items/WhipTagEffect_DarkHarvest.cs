using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000833 RID: 2099
	public class WhipTagEffect_DarkHarvest : WhipTagEffect
	{
		// Token: 0x060042B5 RID: 17077 RVA: 0x00643109 File Offset: 0x00641309
		public override void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			this.SpawnBlackLightning(optionalProjectile, npcHit);
		}

		// Token: 0x060042B6 RID: 17078 RVA: 0x00643114 File Offset: 0x00641314
		private void SpawnBlackLightning(Projectile projectile, NPC npcHit)
		{
			int damage = (int)((float)this.TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type]);
			int num = Projectile.NewProjectile(projectile.GetProjectileSource_OnHit_TagProc(npcHit, this), npcHit.Center, Vector2.Zero, 916, damage, 0f, projectile.owner, 0f, 0f, 0f, null);
			Main.projectile[num].localNPCImmunity[npcHit.whoAmI] = -1;
			WhipTagEffect_DarkHarvest.EmitBlackLightningParticles(npcHit);
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x0064318C File Offset: 0x0064138C
		private static void EmitBlackLightningParticles(NPC targetNPC)
		{
			ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.BlackLightningHit, new ParticleOrchestraSettings
			{
				PositionInWorld = targetNPC.Center
			}, null);
		}
	}
}
