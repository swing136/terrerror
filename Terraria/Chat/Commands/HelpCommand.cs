using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B18 RID: 2840
	[ChatCommand("Help")]
	public class HelpCommand : IChatCommand
	{
		// Token: 0x0600521E RID: 21022 RVA: 0x006FBC53 File Offset: 0x006F9E53
		public void ProcessIncomingMessage(string text, byte clientId)
		{
			ChatHelper.SendChatMessageToClient(HelpCommand.ComposeMessage(HelpCommand.GetCommandAliasesByID()), HelpCommand.RESPONSE_COLOR, (int)clientId);
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x006FBC6C File Offset: 0x006F9E6C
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

		// Token: 0x06005220 RID: 21024 RVA: 0x006FBD00 File Offset: 0x006F9F00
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

		// Token: 0x06005221 RID: 21025 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessOutgoingMessage(ChatMessage message)
		{
		}

		// Token: 0x040078F0 RID: 30960
		private static readonly Color RESPONSE_COLOR = ChatColors.ServerMessage;
	}
}
