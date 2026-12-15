using System;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B1D RID: 2845
	[ChatCommand("Say")]
	public class SayChatCommand : IChatCommand
	{
		// Token: 0x06005235 RID: 21045 RVA: 0x006FBF66 File Offset: 0x006FA166
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			ChatHelper.BroadcastChatMessageAs(clientId, NetworkText.FromLiteral(text), Main.player[(int)clientId].ChatColor(), -1);
			if (Main.dedServ)
			{
				Console.WriteLine("<{0}> {1}", Main.player[(int)clientId].name, text);
			}
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}
	}
}
