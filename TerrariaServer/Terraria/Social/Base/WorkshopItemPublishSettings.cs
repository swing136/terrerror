using System;
using System.Linq;

namespace Terraria.Social.Base
{
	// Token: 0x02000319 RID: 793
	public class WorkshopItemPublishSettings
	{
		// Token: 0x06002480 RID: 9344 RVA: 0x00534EC4 File Offset: 0x005330C4
		public string[] GetUsedTagsInternalNames()
		{
			return (from x in this.UsedTags
			select x.InternalNameForAPIs).ToArray<string>();
		}

		// Token: 0x04001DB1 RID: 7601
		public WorkshopTagOption[] UsedTags = new WorkshopTagOption[0];

		// Token: 0x04001DB2 RID: 7602
		public WorkshopItemPublicSettingId Publicity;

		// Token: 0x04001DB3 RID: 7603
		public string PreviewImagePath;
	}
}
