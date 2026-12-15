using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B17 RID: 2839
	[ChatCommand("Help")]
	public class HelpCommand : IChatCommand
	{
		// Token: 0x06005215 RID: 21013 RVA: 0x006F9F27 File Offset: 0x006F8127
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			ChatHelper.SendChatMessageToClient(HelpCommand.ComposeMessage(HelpCommand.GetCommandAliasesByID()), HelpCommand.RESPONSE_COLOR, (int)clientId);
		}

		// Token: 0x06005216 RID: 21014 RVA: 0x006F9F40 File Offset: 0x006F8140
		private static Dictionary<string, List<LocalizedText>> GetCommandAliasesByID()
		{
			LocalizedText[] array = Language.FindAll(Lang.CreateDialogFilter("ChatCommandDescription.", true));
			Dictionary<string, List<LocalizedText>> dictionary = new Dictionary<string, List<LocalizedText>>();
			foreach (LocalizedText localizedText in array)
			{
				string text = localizedText.Key;
				text = text.Replace("ChatCommandDescription.", "");
				int num = text.IndexOf('_');
				if (num != -1)
				{
					text = text.Substring(0, num);
				}
				List<LocalizedText> list;
				if (!dictionary.TryGetValue(text, out list))
				{
					list = new List<LocalizedText>();
					dictionary[text] = list;
				}
				list.Add(localizedText);
			}
			return dictionary;
		}

		// Token: 0x06005217 RID: 21015 RVA: 0x006F9FD4 File Offset: 0x006F81D4
		private static NetworkText ComposeMessage(Dictionary<string, List<LocalizedText>> aliases)
		{
			string text = "";
			for (int i = 0; i < aliases.Count; i++)
			{
				text = string.Concat(new object[]
				{
					text,
					"{",
					i,
					"}\n"
				});
			}
			List<NetworkText> list = new List<NetworkText>();
			foreach (KeyValuePair<string, List<LocalizedText>> keyValuePair in aliases)
			{
				list.Add(Language.GetText("ChatCommandDescription." + keyValuePair.Key).ToNetworkText());
			}
			string text2 = text;
			object[] substitutions = list.ToArray();
			return NetworkText.FromFormattable(text2, substitutions);
		}

		// Token: 0x06005218 RID: 21016 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078E9 RID: 30953
		private static readonly Color RESPONSE_COLOR = ChatColors.ServerMessage;
	}
}
