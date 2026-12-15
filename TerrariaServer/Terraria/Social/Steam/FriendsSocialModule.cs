using System;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x020002F4 RID: 756
	public class FriendsSocialModule : FriendsSocialModule
	{
		// Token: 0x060023C0 RID: 9152 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Initialize()
		{
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00532949 File Offset: 0x00530B49
		public override string GetUsername()
		{
			return SteamFriends.GetPersonaName();
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x00532950 File Offset: 0x00530B50
		public override void OpenJoinInterface()
		{
			SteamFriends.ActivateGameOverlay("Friends");
		}
	}
}
