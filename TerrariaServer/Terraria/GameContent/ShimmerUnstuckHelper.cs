using System;
using Terraria.GameContent.Drawing;

namespace Terraria.GameContent
{
	// Token: 0x02000551 RID: 1361
	public struct ShimmerUnstuckHelper
	{
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x005BB6D0 File Offset: 0x005B98D0
		public bool ShouldUnstuck
		{
			get
			{
				return this.IndefiniteProtectionActive || this.TimeLeftUnstuck > 0;
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x005BB6E8 File Offset: 0x005B98E8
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

		// Token: 0x060030EC RID: 12524 RVA: 0x005BB76B File Offset: 0x005B996B
		public void StartUnstuck()
		{
			this.IndefiniteProtectionActive = true;
			this.TimeLeftUnstuck = 120;
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x005BB77C File Offset: 0x005B997C
		public void Clear()
		{
			this.IndefiniteProtectionActive = false;
			this.TimeLeftUnstuck = 0;
		}

		// Token: 0x0400608C RID: 24716
		public int TimeLeftUnstuck;

		// Token: 0x0400608D RID: 24717
		public bool IndefiniteProtectionActive;
	}
}
