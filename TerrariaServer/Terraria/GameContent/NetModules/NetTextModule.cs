using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.Net;
using Terraria.UI.Chat;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000788 RID: 1928
	public class NetTextModule : NetModule
	{
		// Token: 0x06003F74 RID: 16244 RVA: 0x00635008 File Offset: 0x00633208
		public static NetPacket SerializeClientMessage(ChatMessage message)
		{
			NetPacket result = NetModule.CreatePacket<NetTextModule>(65530);
			message.Serialize(result.Writer);
			return result;
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x0063502E File Offset: 0x0063322E
		public static NetPacket SerializeServerMessage(NetworkText text, Color color)
		{
			return NetTextModule.SerializeServerMessage(text, color, byte.MaxValue);
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x0063503C File Offset: 0x0063323C
		public static NetPacket SerializeServerMessage(NetworkText text, Color color, byte authorId)
		{
			NetPacket result = NetModule.CreatePacket<NetTextModule>(65530);
			result.Writer.Write(authorId);
			text.Serialize(result.Writer);
			result.Writer.WriteRGB(color);
			return result;
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x0063507C File Offset: 0x0063327C
		private bool DeserializeAsClient(BinaryReader reader, int senderPlayerId)
		{
			byte messageAuthor = reader.ReadByte();
			NetworkText text = NetworkText.Deserialize(reader);
			Color color = reader.ReadRGB();
			ChatHelper.DisplayMessage(text, color, messageAuthor);
			return true;
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x006350A8 File Offset: 0x006332A8
		private bool DeserializeAsServer(BinaryReader reader, int senderPlayerId)
		{
			ChatMessage message = ChatMessage.Deserialize(reader);
			ChatManager.Commands.ProcessIncomingMessage(message, senderPlayerId);
			return true;
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x006350C9 File Offset: 0x006332C9
		public override bool Deserialize(BinaryReader reader, int senderPlayerId)
		{
			if (Main.dedServ)
			{
				return this.DeserializeAsServer(reader, senderPlayerId);
			}
			return this.DeserializeAsClient(reader, senderPlayerId);
		}
	}
}
