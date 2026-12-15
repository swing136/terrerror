using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AAB RID: 2731
	public struct PortableStoolUsage
	{
		// Token: 0x06004FD6 RID: 20438 RVA: 0x006D7211 File Offset: 0x006D5411
		public void Reset()
		{
			this.HasAStool = false;
			this.IsInUse = false;
			this.HeightBoost = 0;
			this.VisualYOffset = 0;
			this.MapYOffset = 0;
		}

		// Token: 0x06004FD7 RID: 20439 RVA: 0x006D7236 File Offset: 0x006D5436
		public void SetStats(int heightBoost, int visualYOffset, int mapYOffset)
		{
			this.HasAStool = true;
			this.HeightBoost = heightBoost;
			this.VisualYOffset = visualYOffset;
			this.MapYOffset = mapYOffset;
		}

		// Token: 0x04007721 RID: 30497
		public bool HasAStool;

		// Token: 0x04007722 RID: 30498
		public bool IsInUse;

		// Token: 0x04007723 RID: 30499
		public int HeightBoost;

		// Token: 0x04007724 RID: 30500
		public int VisualYOffset;

		// Token: 0x04007725 RID: 30501
		public int MapYOffset;
	}
}
