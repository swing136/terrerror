using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200031C RID: 796
	public class WorkshopTagOption
	{
		// Token: 0x06002499 RID: 9369 RVA: 0x00534F61 File Offset: 0x00533161
		public WorkshopTagOption(string nameKey, string internalName)
		{
			this.NameKey = nameKey;
			this.InternalNameForAPIs = internalName;
		}

		// Token: 0x04001DBA RID: 7610
		public readonly string NameKey;

		// Token: 0x04001DBB RID: 7611
		public readonly string InternalNameForAPIs;
	}
}
