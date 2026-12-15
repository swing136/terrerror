using System;
using Terraria.GameContent.UI;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B15 RID: 2837
	[ChatCommand("RPS")]
	public class RockPaperScissorsCommand : IChatCommand
	{
		// Token: 0x0600520E RID: 21006 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessIncomingMessage(string text, byte clientId)
		{
		}

		// Token: 0x0600520F RID: 21007 RVA: 0x006F9E48 File Offset: 0x006F8048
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
