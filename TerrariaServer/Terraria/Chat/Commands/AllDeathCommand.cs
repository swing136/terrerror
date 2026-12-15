using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0F RID: 2831
	[ChatCommand("AllDeath")]
	public class AllDeathCommand : IChatCommand
	{
		// Token: 0x060051F6 RID: 20982 RVA: 0x006F9A1C File Offset: 0x006F7C1C
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			foreach (Player player in from x in Main.player
			where x != null && x.active
			orderby x.numberOfDeathsPVE descending
			select x)
			{
				NetworkText text2 = NetworkText.FromKey("LegacyMultiplayer.23", new object[]
				{
					player.name,
					player.numberOfDeathsPVE
				});
				if (player.numberOfDeathsPVE == 1)
				{
					text2 = NetworkText.FromKey("LegacyMultiplayer.25", new object[]
					{
						player.name,
						player.numberOfDeathsPVE
					});
				}
				ChatHelper.BroadcastChatMessage(text2, AllDeathCommand.RESPONSE_COLOR, -1);
			}
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078DD RID: 30941
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
