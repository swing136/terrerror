using System;

namespace Terraria.Chat
{
	// Token: 0x02000B08 RID: 2824
	public interface IChatProcessor
	{
		// Token: 0x060051E4 RID: 20964
		void ProcessIncomingMessage(ChatMessage message, int clientId);

		// Token: 0x060051E5 RID: 20965
		ChatMessage CreateOutgoingMessage(string text);
	}
}
