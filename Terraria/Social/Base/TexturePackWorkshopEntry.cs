using System;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x02000366 RID: 870
	public class TexturePackWorkshopEntry : AWorkshopEntry
	{
		// Token: 0x06002817 RID: 10263 RVA: 0x0055C2D2 File Offset: 0x0055A4D2
		public static string GetHeaderTextFor(ResourcePack resourcePack, ulong workshopEntryId, string[] tags, WorkshopItemPublicSettingId publicity, string previewImagePath)
		{
			return AWorkshopEntry.CreateHeaderJson("ResourcePack", workshopEntryId, tags, publicity, previewImagePath);
		}
	}
}
