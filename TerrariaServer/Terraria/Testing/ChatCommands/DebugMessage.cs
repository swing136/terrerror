using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Chat;
using Terraria.Localization;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x020002B4 RID: 692
	public class DebugMessage
	{
		// Token: 0x060021BB RID: 8635 RVA: 0x0052BDD4 File Offset: 0x00529FD4
		public DebugMessage(byte author, string message) : this(author, message, new Vector2((float)Main.mouseX, (float)Main.mouseY) + Main.screenPosition)
		{
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x0052BDFC File Offset: 0x00529FFC
		private DebugMessage(byte author, string message, Vector2 mousePosition)
		{
			this.CommandName = "";
			this.Arguments = "";
			base..ctor();
			this.MousePosition = mousePosition;
			this.Author = author;
			if (message[0] != '/')
			{
				return;
			}
			string text = message.ToLower();
			int num = text.Length;
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] == ' ')
				{
					num = i;
					break;
				}
			}
			string text2 = text.Substring(1, num - 1);
			this.CommandName = text2;
			if (text2.Length == 0)
			{
				return;
			}
			if (num < message.Length - 1)
			{
				this.Arguments = message.Substring(num + 1);
			}
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0052BEA2 File Offset: 0x0052A0A2
		private DebugMessage(byte author, string commandName, string arguments, Vector2 mousePosition)
		{
			this.CommandName = "";
			this.Arguments = "";
			base..ctor();
			this.Author = author;
			this.CommandName = commandName;
			this.Arguments = arguments;
			this.MousePosition = mousePosition;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x0052BEDD File Offset: 0x0052A0DD
		public void Reply(string message)
		{
			this.DisplayMessage(message, ChatColors.Command);
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x0052BEEB File Offset: 0x0052A0EB
		public void ReplyError(string message)
		{
			this.DisplayMessage(message, ChatColors.Error);
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x0052BEF9 File Offset: 0x0052A0F9
		private void DisplayMessage(string message, Color color)
		{
			if (Main.dedServ && this.Author == 255)
			{
				Console.WriteLine(message);
				return;
			}
			ChatHelper.DisplayMessageOnClient(NetworkText.FromLiteral(message), color, (int)this.Author);
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x0052BF28 File Offset: 0x0052A128
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.CommandName);
			writer.Write(this.Arguments);
			writer.WriteVector2(this.MousePosition);
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x0052BF50 File Offset: 0x0052A150
		public static DebugMessage Deserialize(byte author, BinaryReader reader)
		{
			string commandName = reader.ReadString();
			string arguments = reader.ReadString();
			Vector2 mousePosition = reader.ReadVector2();
			return new DebugMessage(author, commandName, arguments, mousePosition);
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0052BF7B File Offset: 0x0052A17B
		public DebugMessage CreateSubMessage(string newMessage)
		{
			return new DebugMessage(this.Author, newMessage, this.MousePosition);
		}

		// Token: 0x04001C73 RID: 7283
		private const char COMMAND_PREFIX = '/';

		// Token: 0x04001C74 RID: 7284
		public readonly byte Author;

		// Token: 0x04001C75 RID: 7285
		public readonly string CommandName;

		// Token: 0x04001C76 RID: 7286
		public readonly string Arguments;

		// Token: 0x04001C77 RID: 7287
		public readonly Vector2 MousePosition;
	}
}
