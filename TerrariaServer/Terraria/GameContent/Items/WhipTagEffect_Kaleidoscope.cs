using System;
using Terraria.GameContent.Drawing;

namespace Terraria.GameContent.Items
{
	// Token: 0x0200082F RID: 2095
	public class WhipTagEffect_Kaleidoscope : WhipTagEffect
	{
		// Token: 0x060042AB RID: 17067 RVA: 0x00642E7C File Offset: 0x0064107C
		public override void OnTaggedHit(Player owner, Projectile optionalProjectile, NPC npcHit, int calcDamage)
		{
			ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.RainbowRodHit, new ParticleOrchestraSettings
			{
				PositionInWorld = optionalProjectile.Center
			}, null);
		}
	}
}
