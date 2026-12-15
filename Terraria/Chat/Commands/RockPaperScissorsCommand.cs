using System;
using Terraria.GameContent.UI;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B16 RID: 2838
	[ChatCommand("RPS")]
	public class RockPaperScissorsCommand : IChatCommand
	{
		// Token: 0x06005217 RID: 21015 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessIncomingMessage(string text, byte clientId)
		{
		}

		// Token: 0x06005218 RID: 21016 RVA: 0x006FBB74 File Offset: 0x006F9D74
		public void ProcessOutgoingMessage(ChatMessage message)
		{
			if (Main.netMode != 2 && Main.LocalPlayer.dead)
			{
				message.Consume();
				return;
			}
			int num = Main.rand.NextFromList(new int[]
			{
				37,
				38,
				36
			});
			if (Main.netMode == 0)
			{
				EmoteBubble.NewBubble(num, new WorldUIAnchor(Main.LocalPlayer), 360);
				EmoteBubble.CheckForNPCsToReactToEmoteBubble(num, Main.LocalPlayer);
			}
			else
			{
				NetMessage.SendData(120, -1, -1, null, Main.myPlayer, (float)num, 0f, 0f, 0, 0, 0);
			}
			message.Consume();
		}
	}
}
