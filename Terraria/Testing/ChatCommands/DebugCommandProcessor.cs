using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.Chat;
using Terraria.GameContent.NetModules;
using Terraria.Localization;
using Terraria.Net;
using Terraria.UI.Chat;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x0200030B RID: 779
	public class DebugCommandProcessor
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x005543EC File Offset: 0x005525EC
		public IEnumerable<IDebugCommand> Commands
		{
			get
			{
				return this._commands.Values;
			}
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x005543F9 File Offset: 0x005525F9
		public DebugCommandProcessor()
		{
			if (DebugOptions.enableDebugCommands)
			{
				this.AddAttributeCommandsFromType(typeof(ToolkitDebugCommands));
			}
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00554424 File Offset: 0x00552624
		public void AddAttributeCommandsFromType(Type type)
		{
			foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				DebugCommandAttribute attribute = AttributeUtilities.GetAttribute<DebugCommandAttribute>(methodInfo);
				if (attribute != null)
				{
					IDebugCommand debugCommand = attribute.ToDebugCommand(methodInfo);
					this.AddCommand(debugCommand);
				}
			}
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x00554467 File Offset: 0x00552667
		public void AddCommand(IDebugCommand debugCommand)
		{
			this._commands[debugCommand.Name.ToLower()] = debugCommand;
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x00554480 File Offset: 0x00552680
		public bool Process(byte playerId, string message)
		{
			return this.Process(new DebugMessage(playerId, message));
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x00554490 File Offset: 0x00552690
		public static void RepeatLatestMessage()
		{
			if (DebugCommandProcessor._infiniteRepeatLock)
			{
				Main.NewTextMultiline("infinite recursion command! " + DebugCommandProcessor._lastCachedMessage.CommandName, false, Color.Red, -1);
				return;
			}
			DebugCommandProcessor._infiniteRepeatLock = true;
			if (DebugCommandProcessor._lastCachedMessage != null)
			{
				ChatManager.DebugCommands.Process(DebugCommandProcessor._lastCachedMessage);
			}
			DebugCommandProcessor._infiniteRepeatLock = false;
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x005544E8 File Offset: 0x005526E8
		public bool Process(DebugMessage message)
		{
			if (!DebugOptions.enableDebugCommands && !message.CommandName.Equals("toggledebugcommands"))
			{
				return false;
			}
			if (message.CommandName != "=" && !message.CommandName.StartsWith("numpad"))
			{
				DebugCommandProcessor._lastCachedMessage = message;
			}
			IDebugCommand debugCommand;
			if (!this._commands.TryGetValue(message.CommandName, out debugCommand))
			{
				return (int)message.Author == Main.myPlayer && this.TryProcessMemo(message);
			}
			if ((debugCommand.Requirements & CommandRequirement.MultiplayerRPC) != (CommandRequirement)0 && Main.netMode == 1)
			{
				NetPacket packet = NetDebugModule.Serialize(message);
				NetManager.Instance.SendToServer(packet);
				return true;
			}
			if (!DebugCommandProcessor.CanRunCommandLocally((int)message.Author, debugCommand.Requirements))
			{
				return false;
			}
			bool flag = debugCommand.Process(message);
			if (!flag && debugCommand.HelpText != null)
			{
				message.Reply(debugCommand.HelpText);
			}
			if ((DebugOptions.Shared_ReportCommandUsage || debugCommand.Name == "showdebug") && flag && Main.netMode != 0)
			{
				string arg = (message.Author == byte.MaxValue) ? "server" : Main.player[(int)message.Author].name;
				string text = string.Format("{0} debugged: /{1} {2}", arg, message.CommandName, message.Arguments);
				if (Main.netMode != 1)
				{
					ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), new Color(250, 250, 0), -1);
				}
				else
				{
					ChatHelper.SendChatMessageFromClient(new ChatMessage(text));
				}
			}
			return true;
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x00554658 File Offset: 0x00552858
		public bool ExecuteSubMessage(DebugMessage baseMessage, string newMessage)
		{
			return this.Process(baseMessage.CreateSubMessage(newMessage));
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x00554668 File Offset: 0x00552868
		private static bool CanRunCommandLocally(int playerId, CommandRequirement requirements)
		{
			return (Main.netMode == 0 && (requirements & CommandRequirement.SinglePlayer) != (CommandRequirement)0) || (Main.netMode == 1 && (requirements & CommandRequirement.MultiplayerClient) != (CommandRequirement)0) || (Main.netMode == 2 && (requirements & CommandRequirement.LocalServer) != (CommandRequirement)0 && playerId == 255) || (Main.netMode == 2 && (requirements & CommandRequirement.MultiplayerRPC) != (CommandRequirement)0 && playerId < 255);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x005546BC File Offset: 0x005528BC
		private bool TryProcessMemo(DebugMessage message)
		{
			string path = Path.Combine(DebugCommandProcessor.MemoCommandsPath, message.CommandName.ToLower() + ".txt");
			if (!File.Exists(path))
			{
				return false;
			}
			try
			{
				string[] array = message.Arguments.Split(new char[]
				{
					' '
				});
				foreach (string text in File.ReadAllLines(path))
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						string format = text;
						object[] args = array;
						this.ExecuteMemo(message, string.Format(format, args));
					}
				}
			}
			catch (FormatException)
			{
				message.ReplyError("Memo formatting error. Perhaps you forgot to pass arguments?");
			}
			return true;
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x00554764 File Offset: 0x00552964
		private void ExecuteMemo(DebugMessage message, string cmd)
		{
			if (this.ExecuteSubMessage(message, cmd))
			{
				return;
			}
			ChatMessage message2 = ChatManager.Commands.CreateOutgoingMessage(cmd);
			if (Main.netMode == 1)
			{
				ChatHelper.SendChatMessageFromClient(message2);
				return;
			}
			ChatManager.Commands.ProcessIncomingMessage(message2, (int)message.Author);
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x005547A8 File Offset: 0x005529A8
		public static void OpenMemo(string name)
		{
			Utils.TryCreatingDirectory(DebugCommandProcessor.MemoCommandsPath);
			string text = Path.Combine(DebugCommandProcessor.MemoCommandsPath, name.ToLower() + ".txt");
			if (!File.Exists(text))
			{
				File.WriteAllBytes(text, new byte[0]);
			}
			System.Diagnostics.Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}

		// Token: 0x04001EF4 RID: 7924
		private readonly Dictionary<string, IDebugCommand> _commands = new Dictionary<string, IDebugCommand>();

		// Token: 0x04001EF5 RID: 7925
		private static DebugMessage _lastCachedMessage;

		// Token: 0x04001EF6 RID: 7926
		private static bool _infiniteRepeatLock;

		// Token: 0x04001EF7 RID: 7927
		private static string MemoCommandsPath = Path.Combine(Main.SavePath, "MemoCommands");
	}
}
