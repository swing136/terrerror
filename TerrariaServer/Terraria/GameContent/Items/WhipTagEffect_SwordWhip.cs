using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Drawing;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000835 RID: 2101
	public class WhipTagEffect_SwordWhip : WhipTagEffect
	{
		// Token: 0x060042BE RID: 17086 RVA: 0x0064324F File Offset: 0x0064144F
		public override void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			WhipTagEffect_SwordWhip.MegaSlash(npcHit, ref changes);
		}

		// Token: 0x060042BF RID: 17087 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return true;
		}

		// Token: 0x060042C0 RID: 17088 RVA: 0x0064325C File Offset: 0x0064145C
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
