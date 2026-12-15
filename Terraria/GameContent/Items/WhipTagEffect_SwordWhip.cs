using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Drawing;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200093C RID: 2364
	public class WhipTagEffect_SwordWhip : WhipTagEffect
	{
		// Token: 0x060048E3 RID: 18659 RVA: 0x00693453 File Offset: 0x00691653
		public override void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			WhipTagEffect_SwordWhip.MegaSlash(npcHit, ref changes);
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return true;
		}

		// Token: 0x060048E5 RID: 18661 RVA: 0x00693460 File Offset: 0x00691660
		public static void MegaSlash(NPC npcHit, ref TagDamageChanges changes)
		{
			int num = 30;
			Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(npcHit.Hitbox);
			ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TrueExcalibur, new ParticleOrchestraSettings
			{
				PositionInWorld = positionInWorld
			}, null);
			changes.AddedFlatDamage += num;
		}
	}
}
