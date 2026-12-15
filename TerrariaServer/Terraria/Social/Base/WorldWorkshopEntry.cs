using System;
using Terraria.IO;

namespace Terraria.Social.Base
{
	// Token: 0x02000309 RID: 777
	public class WorldWorkshopEntry : AWorkshopEntry
	{
		// Token: 0x0600243A RID: 9274 RVA: 0x005347BD File Offset: 0x005329BD
		public static string GetHeaderTextFor(WorldFileData world, ulong workshopEntryId, string[] tags, WorkshopItemPublicSettingId publicity, string previewImagePath)
		{
			return AWorkshopEntry.CreateHeaderJson("World", workshopEntryId, tags, publicity, previewImagePath);
		}
	}
}
