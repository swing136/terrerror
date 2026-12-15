using System;
using System.Collections.Generic;
using ReLogic.Utilities;
using Terraria.Chat.Commands;
using Terraria.Localization;
using Terraria.Testing;

namespace Terraria.Chat
{
	// Token: 0x02000B04 RID: 2820
	public class ChatCommandProcessor : IChatProcessor
	{
		// Token: 0x060051C7 RID: 20935 RVA: 0x006FAE30 File Offset: 0x006F9030
		public ChatCommandProcessor AddCommand<T>() where T : IChatCommand, new()
		{
			ChatCommandAttribute cacheableAttribute = AttributeUtilities.GetCacheableAttribute<T, ChatCommandAttribute>();
			Invariant.Assert<Type>(cacheableAttribute != null, "AddCommand<T>(): {0} must have a ChatCommand attribute.", typeof(T));
			string commandKey = "ChatCommand." + cacheableAttribute.Name;
			ChatCommandId chatCommandId = ChatCommandId.FromType<T>();
			this._commands[chatCommandId] = Activator.CreateInstance<T>();
			if (Language.Exists(commandKey))
			{
				this._localizedCommands.Add(Language.GetText(commandKey), chatCommandId);
			}
			else
			{
				commandKey += "_";
				foreach (LocalizedText key2 in Language.FindAll((string key, LocalizedText text) => key.StartsWith(commandKey)))
				{
					this._localizedCommands.Add(key2, chatCommandId);
				}
			}
			return this;
		}

		// Token: 0x060051C8 RID: 20936 RVA: 0x006FAF08 File Offset: 0x006F9108
		public void AddAlias(LocalizedText alias, Func<string> result)
		{
			this._aliases[alias] = result;
		}

		// Token: 0x060051C9 RID: 20937 RVA: 0x006FAF18 File Offset: 0x006F9118
		public void PrepareAliases()
		{
			foreach (IChatCommand chatCommand in this._commands.Values)
			{
				if (chatCommand is ICommandAliasProvider)
				{
					((ICommandAliasProvider)chatCommand).PrepareAliases(this);
				}
			}
		}

		// Token: 0x060051CA RID: 20938 RVA: 0x006FAF80 File Offset: 0x006F9180
		public ChatCommandProcessor AddDefaultCommand<T>() where T : IChatCommand, new()
		{
			this.AddCommand<T>();
			ChatCommandId key = ChatCommandId.FromType<T>();
			this._defaultCommand = this._commands[key];
			return this;
		}

		// Token: 0x060051CB RID: 20939 RVA: 0x006FAFB0 File Offset: 0x006F91B0
		private static bool ParseCommandPrefix<T>(string text, Dictionary<LocalizedText, T> commands, out string remainder, out T value)
		{
			foreach (KeyValuePair<LocalizedText, T> keyValuePair in commands)
			{
				if (keyValuePair.Key.ParseCommandPrefix(text, out remainder))
				{
					value = keyValuePair.Value;
					return true;
				}
			}
			remainder = "";
			value = default(T);
			return false;
		}

		// Token: 0x060051CC RID: 20940 RVA: 0x006FB02C File Offset: 0x006F922C
		public ChatMessage CreateOutgoingMessage(string text)
		{
			ChatMessage chatMessage = new ChatMessage(text);
			string text2;
			ChatCommandId chatCommandId;
			if (ChatCommandProcessor.ParseCommandPrefix<ChatCommandId>(chatMessage.Text, this._localizedCommands, out text2, out chatCommandId))
			{
				chatMessage.Text = text2;
				chatMessage.SetCommand(chatCommandId);
				this._commands[chatCommandId].ProcessOutgoingMessage(chatMessage);
				return chatMessage;
			}
			Func<string> func;
			if (ChatCommandProcessor.ParseCommandPrefix<Func<string>>(chatMessage.Text, this._aliases, out text2, out func))
			{
				return this.CreateOutgoingMessage(func());
			}
			return chatMessage;
		}

		// Token: 0x060051CD RID: 20941 RVA: 0x006FB0A0 File Offset: 0x006F92A0
		public void ProcessIncomingMessage(ChatMessage message, int clientId)
		{
			IChatCommand chatCommand;
			if (this._commands.TryGetValue(message.CommandId, out chatCommand))
			{
				chatCommand.ProcessIncomingMessage(message.Text, (byte)clientId);
				message.Consume();
				return;
			}
			if (this._defaultCommand != null)
			{
				this._defaultCommand.ProcessIncomingMessage(message.Text, (byte)clientId);
				message.Consume();
			}
		}

		// Token: 0x040078D0 RID: 30928
		private readonly Dictionary<LocalizedText, ChatCommandId> _localizedCommands = new Dictionary<LocalizedText, ChatCommandId>();

		// Token: 0x040078D1 RID: 30929
		private readonly Dictionary<ChatCommandId, IChatCommand> _commands = new Dictionary<ChatCommandId, IChatCommand>();

		// Token: 0x040078D2 RID: 30930
		private Dictionary<LocalizedText, Func<string>> _aliases = new Dictionary<LocalizedText, Func<string>>();

		// Token: 0x040078D3 RID: 30931
		private IChatCommand _defaultCommand;
	}
}
