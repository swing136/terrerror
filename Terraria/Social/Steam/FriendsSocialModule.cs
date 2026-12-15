using System;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x02000349 RID: 841
	public class FriendsSocialModule : FriendsSocialModule
	{
		// Token: 0x06002783 RID: 10115 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Initialize()
		{
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0055A279 File Offset: 0x00558479
		public override string GetUsername()
		{
			return SteamFriends.GetPersonaName();
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x0055A280 File Offset: 0x00558480
		public override void OpenJoinInterface()
		{
			SteamFriends.ActivateGameOverlay("Friends");
		}
	}
}
