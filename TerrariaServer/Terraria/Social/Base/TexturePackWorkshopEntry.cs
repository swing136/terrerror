using System;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x0200030A RID: 778
	public class TexturePackWorkshopEntry : AWorkshopEntry
	{
		// Token: 0x0600243C RID: 9276 RVA: 0x005347D6 File Offset: 0x005329D6
		public static string GetHeaderTextFor(ResourcePack resourcePack, ulong workshopEntryId, string[] tags, WorkshopItemPublicSettingId publicity, string previewImagePath)
		{
			return AWorkshopEntry.CreateHeaderJson("ResourcePack", workshopEntryId, tags, publicity, previewImagePath);
		}
	}
}
