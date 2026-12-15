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
	// Token: 0x020002B3 RID: 691
	public class DebugCommandProcessor
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x0052B9A8 File Offset: 0x00529BA8
		public IEnumerable<IDebugCommand> Commands
		{
			get
			{
				return this._commands.Values;
			}
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0052B9B5 File Offset: 0x00529BB5
		public DebugCommandProcessor()
		{
			if (DebugOptions.enableDebugCommands)
			{
				this.AddAttributeCommandsFromType(typeof(ToolkitDebugCommands));
			}
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x0052B9E0 File Offset: 0x00529BE0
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

		// Token: 0x060021B1 RID: 8625 RVA: 0x0052BA23 File Offset: 0x00529C23
		public void AddCommand(IDebugCommand debugCommand)
		{
			this._commands[debugCommand.Name.ToLower()] = debugCommand;
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x0052BA3C File Offset: 0x00529C3C
		public bool Process(byte playerId, string message)
		{
			return this.Process(new DebugMessage(playerId, message));
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x0052BA4C File Offset: 0x00529C4C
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

		// Token: 0x060021B4 RID: 8628 RVA: 0x0052BAA4 File Offset: 0x00529CA4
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

		// Token: 0x060021B5 RID: 8629 RVA: 0x0052BC14 File Offset: 0x00529E14
		public bool ExecuteSubMessage(DebugMessage baseMessage, string newMessage)
		{
			return this.Process(baseMessage.CreateSubMessage(newMessage));
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x0052BC24 File Offset: 0x00529E24
		private static bool CanRunCommandLocally(int playerId, CommandRequirement requirements)
		{
			return (Main.netMode == 0 && (requirements & CommandRequirement.SinglePlayer) != (CommandRequirement)0) || (Main.netMode == 1 && (requirements & CommandRequirement.MultiplayerClient) != (CommandRequirement)0) || (Main.netMode == 2 && (requirements & CommandRequirement.LocalServer) != (CommandRequirement)0 && playerId == 255) || (Main.netMode == 2 && (requirements & CommandRequirement.MultiplayerRPC) != (CommandRequirement)0 && playerId < 255);
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0052BC78 File Offset: 0x00529E78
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

		// Token: 0x060021B8 RID: 8632 RVA: 0x0052BD20 File Offset: 0x00529F20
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

		// Token: 0x060021B9 RID: 8633 RVA: 0x0052BD64 File Offset: 0x00529F64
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

		// Token: 0x04001C6F RID: 7279
		private readonly Dictionary<string, IDebugCommand> _commands = new Dictionary<string, IDebugCommand>();

		// Token: 0x04001C70 RID: 7280
		private static DebugMessage _lastCachedMessage;

		// Token: 0x04001C71 RID: 7281
		private static bool _infiniteRepeatLock;

		// Token: 0x04001C72 RID: 7282
		private static string MemoCommandsPath = Path.Combine(Main.SavePath, "MemoCommands");
	}
}
