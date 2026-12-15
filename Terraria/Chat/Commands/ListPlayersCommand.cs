using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B19 RID: 2841
	[ChatCommand("Playing")]
	public class ListPlayersCommand : IChatCommand
	{
		// Token: 0x06005224 RID: 21028 RVA: 0x006FBDCC File Offset: 0x006F9FCC
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			ChatHelper.SendChatMessageToClient(NetworkText.FromLiteral(string.Join(", ", from player in Main.player
			where player.active
			select player.name)), ListPlayersCommand.RESPONSE_COLOR, (int)clientId);
		}

		// Token: 0x06005225 RID: 21029 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078F1 RID: 30961
		private static readonly Color RESPONSE_COLOR = ChatColors.ServerMessage;
	}
}
