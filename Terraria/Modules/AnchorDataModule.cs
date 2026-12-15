using System;
using Terraria.DataStructures;

namespace Terraria.Modules
{
	// Token: 0x02000101 RID: 257
	public class AnchorDataModule
	{
		// Token: 0x06001891 RID: 6289 RVA: 0x004FE02C File Offset: 0x004FC22C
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

		// Token: 0x040014C2 RID: 5314
		public AnchorData top;

		// Token: 0x040014C3 RID: 5315
		public AnchorData bottom;

		// Token: 0x040014C4 RID: 5316
		public AnchorData left;

		// Token: 0x040014C5 RID: 5317
		public AnchorData right;

		// Token: 0x040014C6 RID: 5318
		public bool wall;
	}
}
