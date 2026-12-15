using System;
using System.Collections.Generic;
using Terraria.GameContent.UI;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B13 RID: 2835
	[ChatCommand("Emoji")]
	public class EmojiCommand : IChatCommand, ICommandAliasProvider
	{
		// Token: 0x06005206 RID: 20998 RVA: 0x006F9C54 File Offset: 0x006F7E54
		public EmojiCommand()
		{
			this.Initialize();
		}

		// Token: 0x06005207 RID: 20999 RVA: 0x006F9C70 File Offset: 0x006F7E70
		public void Initialize()
		{
			this._byName.Clear();
			for (int i = 0; i < EmoteID.Count; i++)
			{
				LocalizedText emojiName = Lang.GetEmojiName(i);
				if (emojiName != LocalizedText.Empty)
				{
					this._byName[emojiName] = i;
				}
			}
		}

		// Token: 0x06005208 RID: 21000 RVA: 0x006F9CB4 File Offset: 0x006F7EB4
		public void PrepareAliases(ChatCommandProcessor commandProcessor)
		{
			for (int i = 0; i < EmoteID.Count; i++)
			{
				string name = EmoteID.Search.GetName(i);
				commandProcessor.AddAlias(Language.GetText("EmojiCommand." + name), () => string.Format("{0} {1}", Language.GetTextValue("ChatCommand.Emoji_1"), Language.GetTextValue("EmojiName." + name)));
			}
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x0001997E File Offset: 0x00017B7E
		public void ProcessIncomingMessage(string text, byte clientId)
		{
		}

		// Token: 0x0600520A RID: 21002 RVA: 0x006F9D10 File Offset: 0x006F7F10
		public void ProcessOutgoingMessage(ChatMessage message)
		{
			if (Main.netMode != 2 && Main.LocalPlayer.dead)
			{
				message.Consume();
				return;
			}
			int num = -1;
			if (int.TryParse(message.Text, out num))
			{
				if (num < 0 || num >= EmoteID.Count)
				{
					return;
				}
			}
			else
			{
				num = -1;
			}
			if (num == -1)
			{
				foreach (LocalizedText localizedText in this._byName.Keys)
				{
					if (localizedText.EqualsCommand(message.Text))
					{
						num = this._byName[localizedText];
						break;
					}
				}
			}
			if (num != -1)
			{
				if (Main.netMode == 0)
				{
					EmoteBubble.NewBubble(num, new WorldUIAnchor(Main.LocalPlayer), 360);
					EmoteBubble.CheckForNPCsToReactToEmoteBubble(num, Main.LocalPlayer);
				}
				else
				{
					NetMessage.SendData(120, -1, -1, null, Main.myPlayer, (float)num, 0f, 0f, 0, 0, 0);
				}
			}
			message.Consume();
		}

		// Token: 0x0600520B RID: 21003 RVA: 0x006F9E10 File Offset: 0x006F8010
		public void PrintWarning(string text)
		{
			throw new Exception("This needs localized text!");
		}

		// Token: 0x040078E5 RID: 30949
		public const int PlayerEmojiDuration = 360;

		// Token: 0x040078E6 RID: 30950
		private readonly Dictionary<LocalizedText, int> _byName = new Dictionary<LocalizedText, int>();
	}
}
