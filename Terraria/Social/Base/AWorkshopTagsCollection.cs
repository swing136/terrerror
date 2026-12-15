using System;
using System.Collections.Generic;

namespace Terraria.Social.Base
{
	// Token: 0x0200036E RID: 878
	public abstract class AWorkshopTagsCollection
	{
		// Token: 0x06002845 RID: 10309 RVA: 0x0055C5F7 File Offset: 0x0055A7F7
		protected void AddWorldTag(string tagNameKey, string tagInternalName)
		{
			this.WorldTags.Add(new WorkshopTagOption(tagNameKey, tagInternalName));
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x0055C60B File Offset: 0x0055A80B
		protected void AddResourcePackTag(string tagNameKey, string tagInternalName)
		{
			this.ResourcePackTags.Add(new WorkshopTagOption(tagNameKey, tagInternalName));
		}

		// Token: 0x0400202D RID: 8237
		public readonly List<WorkshopTagOption> WorldTags = new List<WorkshopTagOption>();

		// Token: 0x0400202E RID: 8238
		public readonly List<WorkshopTagOption> ResourcePackTags = new List<WorkshopTagOption>();
	}
}
