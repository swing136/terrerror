using System;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002AF RID: 687
	[Flags]
	public enum CommandRequirement
	{
		// Token: 0x04001C5D RID: 7261
		SinglePlayer = 1,
		// Token: 0x04001C5E RID: 7262
		MultiplayerClient = 2,
		// Token: 0x04001C5F RID: 7263
		MultiplayerRPC = 4,
		// Token: 0x04001C60 RID: 7264
		LocalServer = 8,
		// Token: 0x04001C61 RID: 7265
		ClientAuthority = 5,
		// Token: 0x04001C62 RID: 7266
		AnyAuthority = 13,
		// Token: 0x04001C63 RID: 7267
		Client = 3,
		// Token: 0x04001C64 RID: 7268
		Local = 11,
		// Token: 0x04001C65 RID: 7269
		All = 15
	}
}
