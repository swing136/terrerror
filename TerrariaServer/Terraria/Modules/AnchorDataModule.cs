using System;
using Terraria.DataStructures;

namespace Terraria.Modules
{
	// Token: 0x020001C4 RID: 452
	public class AnchorDataModule
	{
		// Token: 0x06001BAE RID: 7086 RVA: 0x00507B00 File Offset: 0x00505D00
		public AnchorDataModule(AnchorDataModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.top = default(AnchorData);
				this.bottom = default(AnchorData);
				this.left = default(AnchorData);
				this.right = default(AnchorData);
				this.wall = false;
				return;
			}
			this.top = copyFrom.top;
			this.bottom = copyFrom.bottom;
			this.left = copyFrom.left;
			this.right = copyFrom.right;
			this.wall = copyFrom.wall;
		}

		// Token: 0x040016E8 RID: 5864
		public AnchorData top;

		// Token: 0x040016E9 RID: 5865
		public AnchorData bottom;

		// Token: 0x040016EA RID: 5866
		public AnchorData left;

		// Token: 0x040016EB RID: 5867
		public AnchorData right;

		// Token: 0x040016EC RID: 5868
		public bool wall;
	}
}
