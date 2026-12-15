using System;
using System.Collections.Generic;
using Terraria.GameContent.UI;
using Terraria.Localization;

namespace Terraria.Chat.Commands
{
	// Token: 0x02000B14 RID: 2836
	[ChatCommand("Emoji")]
	public class EmojiCommand : IChatCommand, ICommandAliasProvider
	{
		// Token: 0x0600520F RID: 21007 RVA: 0x006FB980 File Offset: 0x006F9B80
		public EmojiCommand()
		{
			this.Initialize();
		}

		// Token: 0x06005210 RID: 21008 RVA: 0x006FB99C File Offset: 0x006F9B9C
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

		// Token: 0x06005211 RID: 21009 RVA: 0x006FB9E0 File Offset: 0x006F9BE0
		public void PrepareAliases(ChatCommandProcessor commandProcessor)
		{
			for (int i = 0; i < EmoteID.Count; i++)
			{
				string name = EmoteID.Search.GetName(i);
				commandProcessor.AddAlias(Language.GetText("EmojiCommand." + name), () => string.Format("{0} {1}", Language.GetTextValue("ChatCommand.Emoji_1"), Language.GetTextValue("EmojiName." + name)));
			}
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void ProcessIncomingMessage(string text, byte clientId)
		{
		}

		// Token: 0x06005213 RID: 21011 RVA: 0x006FBA3C File Offset: 0x006F9C3C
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

		// Token: 0x06005214 RID: 21012 RVA: 0x006FBB3C File Offset: 0x006F9D3C
		public void PrintWarning(string text)
		{
			throw new Exception("This needs localized text!");
		}

		// Token: 0x040078EC RID: 30956
		public const int PlayerEmojiDuration = 360;

		// Token: 0x040078ED RID: 30957
		private readonly Dictionary<LocalizedText, int> _byName = new Dictionary<LocalizedText, int>();
	}
}
