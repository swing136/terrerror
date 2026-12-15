using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B0D RID: 2829
	[ChatCommand("BossDamage")]
	public class BossDamageCommand : IChatCommand
	{
		// Token: 0x060051F3 RID: 20979 RVA: 0x006FB588 File Offset: 0x006F9788
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			foreach (NPCDamageTracker npcdamageTracker in NPCDamageTracker.RecentAttempts())
			{
				for (int i = 0; i < 255; i++)
				{
					if (Main.player[i].active)
					{
						ChatHelper.SendChatMessageToClient(npcdamageTracker.GetReport(Main.player[i]), BossDamageCommand.RESPONSE_COLOR, i);
					}
				}
			}
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E1 RID: 30945
		private static readonly Color RESPONSE_COLOR = ChatColors.World;
	}
}
