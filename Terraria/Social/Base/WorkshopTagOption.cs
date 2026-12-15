using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200036D RID: 877
	public class WorkshopTagOption
	{
		// Token: 0x06002844 RID: 10308 RVA: 0x0055C5E1 File Offset: 0x0055A7E1
		public WorkshopTagOption(string nameKey, string internalName)
		{
			this.NameKey = nameKey;
			this.InternalNameForAPIs = internalName;
		}

		// Token: 0x0400202B RID: 8235
		public readonly string NameKey;

		// Token: 0x0400202C RID: 8236
		public readonly string InternalNameForAPIs;
	}
}
