using System;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x02000333 RID: 819
	public class DLCSocialModule : DLCSocialModule
	{
		// Token: 0x060026FB RID: 9979 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Initialize()
		{
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x00558762 File Offset: 0x00556962
		public override bool HasDLC(DLCName dlc)
		{
			return dlc == DLCName.CollectorsEdition && SteamApps.BIsSubscribedApp(new AppId_t(4922500U));
		}

		// Token: 0x04001F7A RID: 8058
		private const int AppId_CollectorsEdition = 4922500;
	}
}
