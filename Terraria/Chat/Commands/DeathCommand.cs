using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0E RID: 2830
	[ChatCommand("Death")]
	public class DeathCommand : IChatCommand
	{
		// Token: 0x060051F7 RID: 20983 RVA: 0x006FB610 File Offset: 0x006F9810
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			NetworkText text2 = NetworkText.FromKey("LegacyMultiplayer.23", new object[]
			{
				Main.player[(int)clientId].name,
				Main.player[(int)clientId].numberOfDeathsPVE
			});
			if (Main.player[(int)clientId].numberOfDeathsPVE == 1)
			{
				text2 = NetworkText.FromKey("LegacyMultiplayer.25", new object[]
				{
					Main.player[(int)clientId].name,
					Main.player[(int)clientId].numberOfDeathsPVE
				});
			}
			ChatHelper.BroadcastChatMessage(text2, DeathCommand.RESPONSE_COLOR, -1);
		}

		// Token: 0x060051F8 RID: 20984 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E2 RID: 30946
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
