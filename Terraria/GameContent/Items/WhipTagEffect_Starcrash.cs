using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000939 RID: 2361
	public class WhipTagEffect_Starcrash : WhipTagEffect
	{
		// Token: 0x060048D7 RID: 18647 RVA: 0x006931FE File Offset: 0x006913FE
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			this.SpawnMeteorWhipMeteorOn(optionalProjectile, npcHit, calcDamage);
			return true;
		}

		// Token: 0x060048D8 RID: 18648 RVA: 0x0069320C File Offset: 0x0069140C
		private void SpawnMeteorWhipMeteorOn(Projectile projectile, NPC targetNPC, int calcDamage)
		{
			int num = 200;
			int num2 = 600;
			int damage = (int)((float)calcDamage * 1.33f);
			Vector2 vector = new Vector2((float)(-(float)num + Main.rand.Next(num * 2)), (float)(-(float)num2));
			Vector2 vector2 = targetNPC.Center + vector;
			Vector2 velocity = vector.SafeNormalize(Vector2.Zero) * -12f;
			int num3 = 8;
			int num4 = 35;
			vector2 = targetNPC.Center + new Vector2(0f, (float)(-(float)num3 * num4)).RotatedBy((double)(Main.rand.NextFloatDirection() * 6.2831855f * 0.125f), default(Vector2));
			velocity = targetNPC.DirectionFrom(vector2) * (float)num3;
			Projectile.NewProjectile(projectile.GetProjectileSource_OnHit_TagProc(targetNPC, this), vector2, velocity, 1037, damage, projectile.knockBack, projectile.owner, (float)Main.rand.Next(3), targetNPC.position.Y, 0f, null);
		}
	}
}
