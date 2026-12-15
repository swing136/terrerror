using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0E RID: 2830
	[ChatCommand("PVPDeath")]
	public class PVPDeathCommand : IChatCommand
	{
		// Token: 0x060051F2 RID: 20978 RVA: 0x006F9980 File Offset: 0x006F7B80
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			NetworkText text2 = NetworkText.FromKey("LegacyMultiplayer.24", new object[]
			{
				Main.player[(int)clientId].name,
				Main.player[(int)clientId].numberOfDeathsPVP
			});
			if (Main.player[(int)clientId].numberOfDeathsPVP == 1)
			{
				text2 = NetworkText.FromKey("LegacyMultiplayer.26", new object[]
				{
					Main.player[(int)clientId].name,
					Main.player[(int)clientId].numberOfDeathsPVP
				});
			}
			ChatHelper.BroadcastChatMessage(text2, PVPDeathCommand.RESPONSE_COLOR, -1);
		}

		// Token: 0x060051F3 RID: 20979 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078DC RID: 30940
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
