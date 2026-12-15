using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B1B RID: 2843
	[ChatCommand("Roll")]
	public class RollCommand : IChatCommand
	{
		// Token: 0x06005228 RID: 21032 RVA: 0x006FA1D0 File Offset: 0x006F83D0
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			int num = Main.rand.Next(1, 101);
			ChatHelper.BroadcastChatMessage(NetworkText.FromFormattable("*{0} {1} {2}", new object[]
			{
				Main.player[(int)clientId].name,
				Lang.mp[9].ToNetworkText(),
				num
			}), RollCommand.RESPONSE_COLOR, -1);
		}

		// Token: 0x06005229 RID: 21033 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078EF RID: 30959
		private static readonly Color RESPONSE_COLOR = ChatColors.ServerMessage;
	}
}
