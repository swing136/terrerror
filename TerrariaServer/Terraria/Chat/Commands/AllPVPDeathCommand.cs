using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B11 RID: 2833
	[ChatCommand("AllPVPDeath")]
	public class AllPVPDeathCommand : IChatCommand
	{
		// Token: 0x060051FE RID: 20990 RVA: 0x006F9B40 File Offset: 0x006F7D40
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			foreach (Player player in from x in Main.player
			where x != null && x.active
			orderby x.numberOfDeathsPVP descending
			select x)
			{
				NetworkText text2 = NetworkText.FromKey("LegacyMultiplayer.24", new object[]
				{
					player.name,
					player.numberOfDeathsPVP
				});
				if (player.numberOfDeathsPVP == 1)
				{
					text2 = NetworkText.FromKey("LegacyMultiplayer.26", new object[]
					{
						player.name,
						player.numberOfDeathsPVP
					});
				}
				ChatHelper.BroadcastChatMessage(text2, AllPVPDeathCommand.RESPONSE_COLOR, -1);
			}
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E1 RID: 30945
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
