using System;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x020002E0 RID: 736
	public class DLCSocialModule : DLCSocialModule
	{
		// Token: 0x06002347 RID: 9031 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Initialize()
		{
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x0053109E File Offset: 0x0052F29E
		public override bool HasDLC(DLCName dlc)
		{
			return dlc == DLCName.CollectorsEdition && SteamApps.BIsSubscribedApp(new AppId_t(4922500U));
		}

		// Token: 0x04001D07 RID: 7431
		private const int AppId_CollectorsEdition = 4922500;
	}
}
