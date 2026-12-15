using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000834 RID: 2100
	public class WhipTagEffect_Firecracker : WhipTagEffect
	{
		// Token: 0x060042B9 RID: 17081 RVA: 0x006431BF File Offset: 0x006413BF
		public override void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			changes.TotalDamageMultiplier *= WhipTagEffect_Firecracker.ProcDamageMultiplier;
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x006431D1 File Offset: 0x006413D1
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			this.CreateExplosion(optionalProjectile, npcHit, (int)((float)calcDamage * WhipTagEffect_Firecracker.ProcDamageMultiplier));
			return true;
		}

		// Token: 0x060042BB RID: 17083 RVA: 0x006431E8 File Offset: 0x006413E8
		private void CreateExplosion(Projectile projectile, NPC npcHit, int procDamage)
		{
			int num = Projectile.NewProjectile(projectile.GetProjectileSource_OnHit_TagProc(npcHit, this), npcHit.Center, Vector2.Zero, 918, procDamage, 0f, projectile.owner, 0f, 0f, 0f, null);
			Main.projectile[num].localNPCImmunity[npcHit.whoAmI] = -1;
		}

		// Token: 0x04006E08 RID: 28168
		private static float ProcDamageMultiplier = 2.75f;
	}
}
