using System;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B16 RID: 2838
	[ChatCommand("Emote")]
	public class EmoteCommand : IChatCommand
	{
		// Token: 0x06005211 RID: 21009 RVA: 0x006F9EDA File Offset: 0x006F80DA
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			if (text != "")
			{
				text = string.Format("*{0} {1}", Main.player[(int)clientId].name, text);
				ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), EmoteCommand.RESPONSE_COLOR, -1);
			}
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E8 RID: 30952
		private static readonly Color RESPONSE_COLOR = new Color(200, 100, 0);
	}
}
