using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9F RID: 2719
	public struct PortableStoolUsage
	{
		// Token: 0x06004F81 RID: 20353 RVA: 0x006D4B15 File Offset: 0x006D2D15
		public void Reset()
		{
			this.HasAStool = false;
			this.IsInUse = false;
			this.HeightBoost = 0;
			this.VisualYOffset = 0;
			this.MapYOffset = 0;
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x006D4B3A File Offset: 0x006D2D3A
		public void SetStats(int heightBoost, int visualYOffset, int mapYOffset)
		{
			this.HasAStool = true;
			this.HeightBoost = heightBoost;
			this.VisualYOffset = visualYOffset;
			this.MapYOffset = mapYOffset;
		}

		// Token: 0x040076F8 RID: 30456
		public bool HasAStool;

		// Token: 0x040076F9 RID: 30457
		public bool IsInUse;

		// Token: 0x040076FA RID: 30458
		public int HeightBoost;

		// Token: 0x040076FB RID: 30459
		public int VisualYOffset;

		// Token: 0x040076FC RID: 30460
		public int MapYOffset;
	}
}
