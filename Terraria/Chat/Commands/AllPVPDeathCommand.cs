using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B12 RID: 2834
	[ChatCommand("AllPVPDeath")]
	public class AllPVPDeathCommand : IChatCommand
	{
		// Token: 0x06005207 RID: 20999 RVA: 0x006FB86C File Offset: 0x006F9A6C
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

		// Token: 0x06005208 RID: 21000 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E8 RID: 30952
		private static readonly Color RESPONSE_COLOR = ChatColors.Death;
	}
}
