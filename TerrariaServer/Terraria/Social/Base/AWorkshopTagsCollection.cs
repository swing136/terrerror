using System;
using System.Collections.Generic;

namespace Terraria.Social.Base
{
	// Token: 0x0200030B RID: 779
	public abstract class AWorkshopTagsCollection
	{
		// Token: 0x0600243E RID: 9278 RVA: 0x005347E7 File Offset: 0x005329E7
		protected void AddWorldTag(string tagNameKey, string tagInternalName)
		{
			this.WorldTags.Add(new WorkshopTagOption(tagNameKey, tagInternalName));
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x005347FB File Offset: 0x005329FB
		protected void AddResourcePackTag(string tagNameKey, string tagInternalName)
		{
			this.ResourcePackTags.Add(new WorkshopTagOption(tagNameKey, tagInternalName));
		}

		// Token: 0x04001D94 RID: 7572
		public readonly List<WorkshopTagOption> WorldTags = new List<WorkshopTagOption>();

		// Token: 0x04001D95 RID: 7573
		public readonly List<WorkshopTagOption> ResourcePackTags = new List<WorkshopTagOption>();
	}
}
