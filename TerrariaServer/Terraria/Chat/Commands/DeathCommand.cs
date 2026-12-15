using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0D RID: 2829
	[ChatCommand("Death")]
	public class DeathCommand : IChatCommand
	{
		// Token: 0x060051EE RID: 20974 RVA: 0x006F98E4 File Offset: 0x006F7AE4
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

		// Token: 0x060051EF RID: 20975 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078DB RID: 30939
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
