using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Chat;
using Terraria.Localization;

namespace Terraria.Testing.ChatCommands
{
	// Token: 0x0200030C RID: 780
	public class DebugMessage
	{
		// Token: 0x060025C4 RID: 9668 RVA: 0x00554818 File Offset: 0x00552A18
		public DebugMessage(byte author, string message) : this(author, message, new Vector2((float)Main.mouseX, (float)Main.mouseY) + Main.screenPosition)
		{
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00554840 File Offset: 0x00552A40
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

		// Token: 0x060025C6 RID: 9670 RVA: 0x005548E6 File Offset: 0x00552AE6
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

		// Token: 0x060025C7 RID: 9671 RVA: 0x00554921 File Offset: 0x00552B21
		public void Reply(string message)
		{
			this.DisplayMessage(message, ChatColors.Command);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x0055492F File Offset: 0x00552B2F
		public void ReplyError(string message)
		{
			this.DisplayMessage(message, ChatColors.Error);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x0055493D File Offset: 0x00552B3D
		private void DisplayMessage(string message, Color color)
		{
			if (Main.dedServ && this.Author == 255)
			{
				Console.WriteLine(message);
				return;
			}
			ChatHelper.DisplayMessageOnClient(NetworkText.FromLiteral(message), color, (int)this.Author);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0055496C File Offset: 0x00552B6C
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.CommandName);
			writer.Write(this.Arguments);
			writer.WriteVector2(this.MousePosition);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00554994 File Offset: 0x00552B94
		public static DebugMessage Deserialize(byte author, BinaryReader reader)
		{
			string commandName = reader.ReadString();
			string arguments = reader.ReadString();
			Vector2 mousePosition = reader.ReadVector2();
			return new DebugMessage(author, commandName, arguments, mousePosition);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x005549BF File Offset: 0x00552BBF
		public DebugMessage CreateSubMessage(string newMessage)
		{
			return new DebugMessage(this.Author, newMessage, this.MousePosition);
		}

		// Token: 0x04001EF8 RID: 7928
		private const char COMMAND_PREFIX = '/';

		// Token: 0x04001EF9 RID: 7929
		public readonly byte Author;

		// Token: 0x04001EFA RID: 7930
		public readonly string CommandName;

		// Token: 0x04001EFB RID: 7931
		public readonly string Arguments;

		// Token: 0x04001EFC RID: 7932
		public readonly Vector2 MousePosition;
	}
}
