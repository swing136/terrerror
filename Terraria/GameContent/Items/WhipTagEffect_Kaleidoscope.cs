using System;
using Terraria.GameContent.Drawing;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000936 RID: 2358
	public class WhipTagEffect_Kaleidoscope : WhipTagEffect
	{
		// Token: 0x060048D0 RID: 18640 RVA: 0x00693080 File Offset: 0x00691280
		public override void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.RainbowRodHit, new ParticleOrchestraSettings
			{
				PositionInWorld = optionalProjectile.Center
			}, null);
		}
	}
}
