using System;

namespace Terraria.Net
{
	// Token: 0x0200037F RID: 895
	[Flags]
	public enum ServerMode : byte
	{
		// Token: 0x04002046 RID: 8262
		None = 0,
		// Token: 0x04002047 RID: 8263
		Lobby = 1,
		// Token: 0x04002048 RID: 8264
		FriendsCanJoin = 2,
		// Token: 0x04002049 RID: 8265
		FriendsOfFriends = 4
	}
}
