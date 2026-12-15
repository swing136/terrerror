using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A6F RID: 2671
	public class BackgroundVariantSet
	{
		// Token: 0x06004EE1 RID: 20193 RVA: 0x006D28A8 File Offset: 0x006D0AA8
		public void Clear()
		{
			this.Pure.Clear();
			this.Corrupt.Clear();
			this.Crimson.Clear();
			this.Hallow.Clear();
		}

		// Token: 0x04007658 RID: 30296
		public BackgroundVariant Pure = new BackgroundVariant();

		// Token: 0x04007659 RID: 30297
		public BackgroundVariant Corrupt = new BackgroundVariant();

		// Token: 0x0400765A RID: 30298
		public BackgroundVariant Crimson = new BackgroundVariant();

		// Token: 0x0400765B RID: 30299
		public BackgroundVariant Hallow = new BackgroundVariant();
	}
}
