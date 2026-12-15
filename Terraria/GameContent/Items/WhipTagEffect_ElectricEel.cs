using System;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200093D RID: 2365
	public class WhipTagEffect_ElectricEel : WhipTagEffect
	{
		// Token: 0x060048E7 RID: 18663 RVA: 0x006934AE File Offset: 0x006916AE
		public override void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			WhipTagEffect_ElectricEel.CreateLightningBlast(owner, npcHit, ref changes);
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x0003AE5D File Offset: 0x0003905D
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			return true;
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x006934BC File Offset: 0x006916BC
		public static void CreateLightningBlast(Player owner, NPC npcHit, ref TagDamageChanges changes)
		{
			int num = 0;
			int num2 = 5;
			int num3 = 50;
			int num4 = 50;
			int num5 = 450;
			int damage = 20;
			int num6 = 0;
			while (num6 < Main.maxNPCs && num < num2)
			{
				if (num6 != npcHit.whoAmI)
				{
					NPC npc = Main.npc[num6];
					if (npc.CanBeChasedBy(null, false) && (npcHit.realLife == -1 || npcHit.realLife != npc.realLife) && npcHit.Distance(npc.Hitbox.ClosestPointInRect(npcHit.Center)) <= (float)num5)
					{
						num++;
						Vector2 value = Main.rand.NextVector2FromRectangle(npcHit.Hitbox);
						Vector2 vector = Main.rand.NextVector2FromRectangle(npc.Hitbox);
						ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.BlueLightningSmallLong, new ParticleOrchestraSettings
						{
							PositionInWorld = vector,
							MovementVector = value - vector
						}, null);
						owner.TryHittingNPC(npc, damage, 0f, null, 5478, 0, 0);
					}
				}
				num6++;
			}
			SoundEngine.PlaySound(SoundID.NPCHit34, npcHit.Center, 0f, 1f);
			changes.AddedFlatDamage += num3 + num * num4;
		}
	}
}
