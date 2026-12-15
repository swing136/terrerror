using System;

namespace Terraria.Chat
{
	// Token: 0x02000B09 RID: 2825
	public interface IChatProcessor
	{
		// Token: 0x060051ED RID: 20973
		void ProcessIncomingMessage(ChatMessage message, int clientId);

		// Token: 0x060051EE RID: 20974
		ChatMessage CreateOutgoingMessage(string text);
	}
}
