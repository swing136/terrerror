using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7B RID: 2683
	public class BackgroundVariantSet
	{
		// Token: 0x06004F40 RID: 20288 RVA: 0x006D57C5 File Offset: 0x006D39C5
		public void Clear()
		{
			this.Pure.Clear();
			this.Corrupt.Clear();
			this.Crimson.Clear();
			this.Hallow.Clear();
		}

		// Token: 0x0400768B RID: 30347
		public BackgroundVariant Pure = new BackgroundVariant();

		// Token: 0x0400768C RID: 30348
		public BackgroundVariant Corrupt = new BackgroundVariant();

		// Token: 0x0400768D RID: 30349
		public BackgroundVariant Crimson = new BackgroundVariant();

		// Token: 0x0400768E RID: 30350
		public BackgroundVariant Hallow = new BackgroundVariant();
	}
}
