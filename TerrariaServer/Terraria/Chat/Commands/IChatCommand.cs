using System;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0B RID: 2827
	public interface IChatCommand
	{
		// Token: 0x060051EB RID: 20971
		void ProcessIncomingMessage(string text, byte clientId);

		// Token: 0x060051EC RID: 20972
		void ProcessOutgoingMessage(ChatMessage message);
	}
}
