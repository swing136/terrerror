using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000938 RID: 2360
	public class WhipTagEffect_ViolentDisplayOfFlower : WhipTagEffect
	{
		// Token: 0x060048D4 RID: 18644 RVA: 0x006930C8 File Offset: 0x006912C8
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			if (optionalProjectile != null)
			{
				this.SpawnFlowerExplosionOn(optionalProjectile, npcHit, calcDamage);
			}
			return true;
		}

		// Token: 0x060048D5 RID: 18645 RVA: 0x006930D8 File Offset: 0x006912D8
		private void SpawnFlowerExplosionOn(Projectile projectile, NPC targetNPC, int calcDamage)
		{
			float num = (float)(calcDamage + projectile.bonusTagDamage);
			float num2 = Main.rand.NextFloat() * 6.2831855f;
			int num3 = 3;
			int num4 = 3;
			float num5 = 2.25f;
			num3 += Main.rand.Next(0, num4 + 1);
			int damage = (int)Math.Ceiling((double)((float)((int)(num * num5)) / (float)num3));
			for (int i = 0; i < num3; i++)
			{
				float num6 = (float)i / (float)num3 * 6.2831855f + num2;
				float scaleFactor = (float)((targetNPC.width > targetNPC.height) ? targetNPC.width : targetNPC.height) / 8f;
				Vector2 velocity = Vector2.UnitX.RotatedBy((double)num6, default(Vector2)).RotatedByRandom(0.39269909262657166) * scaleFactor;
				int num7 = Projectile.NewProjectile(projectile.GetProjectileSource_OnHit_TagProc(targetNPC, this), targetNPC.Center, velocity, 1038, damage, 0f, projectile.owner, Main.rand.NextFloat() * -20f, 0f, 0f, null);
				Main.projectile[num7].localNPCImmunity[targetNPC.whoAmI] = 30;
			}
		}
	}
}
