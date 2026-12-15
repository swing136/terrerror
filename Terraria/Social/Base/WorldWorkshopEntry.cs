using System;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x02000365 RID: 869
	public class WorldWorkshopEntry : AWorkshopEntry
	{
		// Token: 0x06002815 RID: 10261 RVA: 0x0055C2B9 File Offset: 0x0055A4B9
		public static string GetHeaderTextFor(WorldFileData world, ulong workshopEntryId, string[] tags, WorkshopItemPublicSettingId publicity, string previewImagePath)
		{
			return AWorkshopEntry.CreateHeaderJson("World", workshopEntryId, tags, publicity, previewImagePath);
		}
	}
}
