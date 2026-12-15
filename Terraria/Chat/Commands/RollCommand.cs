using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B1C RID: 2844
	[ChatCommand("Roll")]
	public class RollCommand : IChatCommand
	{
		// Token: 0x06005231 RID: 21041 RVA: 0x006FBEFC File Offset: 0x006FA0FC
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

		// Token: 0x06005232 RID: 21042 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078F6 RID: 30966
		private static readonly Color RESPONSE_COLOR = ChatColors.ServerMessage;
	}
}
