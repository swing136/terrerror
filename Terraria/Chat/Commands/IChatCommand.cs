using System;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0B RID: 2827
	public interface IChatCommand
	{
		// Token: 0x060051F0 RID: 20976
		void ProcessIncomingMessage(string text, byte clientId);

		// Token: 0x060051F1 RID: 20977
		void ProcessOutgoingMessage(ChatMessage message);
	}
}
