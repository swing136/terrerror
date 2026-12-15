using System;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B1C RID: 2844
	[ChatCommand("Say")]
	public class SayChatCommand : IChatCommand
	{
		// Token: 0x0600522C RID: 21036 RVA: 0x006FA23A File Offset: 0x006F843A
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			ChatHelper.BroadcastChatMessageAs(clientId, NetworkText.FromLiteral(text), Main.player[(int)clientId].ChatColor(), -1);
			if (Main.dedServ)
			{
				Console.WriteLine("<{0}> {1}", Main.player[(int)clientId].name, text);
			}
		}

		// Token: 0x0600522D RID: 21037 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}
	}
}
