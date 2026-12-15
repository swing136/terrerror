using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200093A RID: 2362
	public class WhipTagEffect_DarkHarvest : WhipTagEffect
	{
		// Token: 0x060048DA RID: 18650 RVA: 0x0069330D File Offset: 0x0069150D
		public override void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			this.SpawnBlackLightning(optionalProjectile, npcHit);
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x00693318 File Offset: 0x00691518
		private void SpawnBlackLightning(Projectile projectile, NPC npcHit)
		{
			int damage = (int)((float)this.TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type]);
			int num = Projectile.NewProjectile(projectile.GetProjectileSource_OnHit_TagProc(npcHit, this), npcHit.Center, Vector2.Zero, 916, damage, 0f, projectile.owner, 0f, 0f, 0f, null);
			Main.projectile[num].localNPCImmunity[npcHit.whoAmI] = -1;
			WhipTagEffect_DarkHarvest.EmitBlackLightningParticles(npcHit);
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x00693390 File Offset: 0x00691590
		private static void EmitBlackLightningParticles(NPC targetNPC)
		{
			ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.BlackLightningHit, new ParticleOrchestraSettings
			{
				PositionInWorld = targetNPC.Center
			}, null);
		}
	}
}
