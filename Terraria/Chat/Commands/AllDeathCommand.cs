using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B10 RID: 2832
	[ChatCommand("AllDeath")]
	public class AllDeathCommand : IChatCommand
	{
		// Token: 0x060051FF RID: 20991 RVA: 0x006FB748 File Offset: 0x006F9948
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

		// Token: 0x06005200 RID: 20992 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E4 RID: 30948
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
