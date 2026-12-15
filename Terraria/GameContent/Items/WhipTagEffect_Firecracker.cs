using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200093B RID: 2363
	public class WhipTagEffect_Firecracker : WhipTagEffect
	{
		// Token: 0x060048DE RID: 18654 RVA: 0x006933C3 File Offset: 0x006915C3
		public override void ModifyProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, ref TagDamageChanges changes)
		{
			changes.TotalDamageMultiplier *= WhipTagEffect_Firecracker.ProcDamageMultiplier;
		}

		// Token: 0x060048DF RID: 18655 RVA: 0x006933D5 File Offset: 0x006915D5
		public override bool OnProcHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			this.CreateExplosion(optionalProjectile, npcHit, (int)((float)calcDamage * WhipTagEffect_Firecracker.ProcDamageMultiplier));
			return true;
		}

		// Token: 0x060048E0 RID: 18656 RVA: 0x006933EC File Offset: 0x006915EC
		private void CreateExplosion(Projectile projectile, NPC npcHit, int procDamage)
		{
			int num = Projectile.NewProjectile(projectile.GetProjectileSource_OnHit_TagProc(npcHit, this), npcHit.Center, Vector2.Zero, 918, procDamage, 0f, projectile.owner, 0f, 0f, 0f, null);
			Main.projectile[num].localNPCImmunity[npcHit.whoAmI] = -1;
		}

		// Token: 0x0400722A RID: 29226
		private static float ProcDamageMultiplier = 2.75f;
	}
}
