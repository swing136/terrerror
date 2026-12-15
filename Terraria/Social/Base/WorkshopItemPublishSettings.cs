using System;
using System.Linq;

namespace Terraria.Social.Base
{
	// Token: 0x0200036A RID: 874
	public class WorkshopItemPublishSettings
	{
		// Token: 0x0600282B RID: 10283 RVA: 0x0055C544 File Offset: 0x0055A744
		public string[] GetUsedTagsInternalNames()
		{
			return (from x in this.UsedTags
			select x.InternalNameForAPIs).ToArray<string>();
		}

		// Token: 0x04002022 RID: 8226
		public WorkshopTagOption[] UsedTags = new WorkshopTagOption[0];

		// Token: 0x04002023 RID: 8227
		public WorkshopItemPublicSettingId Publicity;

		// Token: 0x04002024 RID: 8228
		public string PreviewImagePath;
	}
}
