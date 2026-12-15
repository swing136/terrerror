using System;
using Terraria.GameContent.Drawing;

namespace Terraria.GameContent
{
	// Token: 0x02000539 RID: 1337
	public struct ShimmerUnstuckHelper
	{
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x005BB510 File Offset: 0x005B9710
		public bool ShouldUnstuck
		{
			get
			{
				return this.IndefiniteProtectionActive || this.TimeLeftUnstuck > 0;
			}
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x005BB528 File Offset: 0x005B9728
		public void Update(Player player)
		{
			bool flag = !player.shimmering && !player.shimmerWet;
			if (flag)
			{
				this.IndefiniteProtectionActive = false;
			}
			if (this.TimeLeftUnstuck > 0 && !flag)
			{
				this.StartUnstuck();
			}
			if (this.IndefiniteProtectionActive)
			{
				return;
			}
			if (this.TimeLeftUnstuck > 0)
			{
				this.TimeLeftUnstuck--;
				if (this.TimeLeftUnstuck == 0)
				{
					ParticleOrchestrator.BroadcastOrRequestParticleSpawn(ParticleOrchestraType.ShimmerTownNPC, new ParticleOrchestraSettings
					{
						PositionInWorld = player.Bottom
					});
				}
			}
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x005BB5AB File Offset: 0x005B97AB
		public void StartUnstuck()
		{
			this.IndefiniteProtectionActive = true;
			this.TimeLeftUnstuck = 120;
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x005BB5BC File Offset: 0x005B97BC
		public void Clear()
		{
			this.IndefiniteProtectionActive = false;
			this.TimeLeftUnstuck = 0;
		}

		// Token: 0x04006079 RID: 24697
		public int TimeLeftUnstuck;

		// Token: 0x0400607A RID: 24698
		public bool IndefiniteProtectionActive;
	}
}
