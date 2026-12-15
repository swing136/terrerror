using System;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x02000307 RID: 775
	[Flags]
	public enum CommandRequirement
	{
		// Token: 0x04001EE2 RID: 7906
		SinglePlayer = 1,
		// Token: 0x04001EE3 RID: 7907
		MultiplayerClient = 2,
		// Token: 0x04001EE4 RID: 7908
		MultiplayerRPC = 4,
		// Token: 0x04001EE5 RID: 7909
		LocalServer = 8,
		// Token: 0x04001EE6 RID: 7910
		ClientAuthority = 5,
		// Token: 0x04001EE7 RID: 7911
		AnyAuthority = 13,
		// Token: 0x04001EE8 RID: 7912
		Client = 3,
		// Token: 0x04001EE9 RID: 7913
		Local = 11,
		// Token: 0x04001EEA RID: 7914
		All = 15
	}
}
