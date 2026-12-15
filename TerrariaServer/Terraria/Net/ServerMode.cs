using System;

namespace Terraria.Net
{
	// Token: 0x0200035A RID: 858
	[Flags]
	public enum ServerMode : byte
	{
		// Token: 0x04001EDE RID: 7902
		None = 0,
		// Token: 0x04001EDF RID: 7903
		Lobby = 1,
		// Token: 0x04001EE0 RID: 7904
		FriendsCanJoin = 2,
		// Token: 0x04001EE1 RID: 7905
		FriendsOfFriends = 4
	}
}
