using System;
using System.Collections.Generic;
using ReLogic.Utilities;
using Terraria.Chat.Commands;
using Terraria.Localization;
using Terraria.Testing;

namespace Terraria.Chat
{
	// Token: 0x02000B03 RID: 2819
	public class ChatCommandProcessor : IChatProcessor
	{
		// Token: 0x060051BE RID: 20926 RVA: 0x006F9100 File Offset: 0x006F7300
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

		// Token: 0x060051BF RID: 20927 RVA: 0x006F91D8 File Offset: 0x006F73D8
		public void AddAlias(LocalizedText alias, Func<string> result)
		{
			this._aliases[alias] = result;
		}

		// Token: 0x060051C0 RID: 20928 RVA: 0x006F91E8 File Offset: 0x006F73E8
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

		// Token: 0x060051C1 RID: 20929 RVA: 0x006F9250 File Offset: 0x006F7450
		public ChatCommandProcessor AddDefaultCommand<T>() where T : IChatCommand, new()
		{
			this.AddCommand<T>();
			ChatCommandId key = ChatCommandId.FromType<T>();
			this._defaultCommand = this._commands[key];
			return this;
		}

		// Token: 0x060051C2 RID: 20930 RVA: 0x006F9280 File Offset: 0x006F7480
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

		// Token: 0x060051C3 RID: 20931 RVA: 0x006F92FC File Offset: 0x006F74FC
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

		// Token: 0x060051C4 RID: 20932 RVA: 0x006F9370 File Offset: 0x006F7570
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

		// Token: 0x040078C9 RID: 30921
		private readonly Dictionary<LocalizedText, ChatCommandId> _localizedCommands = new Dictionary<LocalizedText, ChatCommandId>();

		// Token: 0x040078CA RID: 30922
		private readonly Dictionary<ChatCommandId, IChatCommand> _commands = new Dictionary<ChatCommandId, IChatCommand>();

		// Token: 0x040078CB RID: 30923
		private Dictionary<LocalizedText, Func<string>> _aliases = new Dictionary<LocalizedText, Func<string>>();

		// Token: 0x040078CC RID: 30924
		private IChatCommand _defaultCommand;
	}
}
