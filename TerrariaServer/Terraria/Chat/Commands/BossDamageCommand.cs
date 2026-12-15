using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B09 RID: 2825
	[ChatCommand("BossDamage")]
	public class BossDamageCommand : IChatCommand
	{
		// Token: 0x060051E6 RID: 20966 RVA: 0x006F984C File Offset: 0x006F7A4C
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

		// Token: 0x060051E7 RID: 20967 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078D9 RID: 30937
		private static readonly Color RESPONSE_COLOR = ChatColors.World;
	}
}
