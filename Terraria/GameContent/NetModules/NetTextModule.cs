using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Chat;
using Terraria.Localization;
using Terraria.Net;
using Terraria.UI.Chat;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200063E RID: 1598
	public class NetTextModule : NetModule
	{
		// Token: 0x060034FE RID: 13566 RVA: 0x005E0B80 File Offset: 0x005DED80
		public static NetPacket SerializeClientMessage(ChatMessage message)
		{
			NetPacket result = NetModule.CreatePacket<NetTextModule>(65530);
			message.Serialize(result.Writer);
			return result;
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x005E0BA6 File Offset: 0x005DEDA6
		public static NetPacket SerializeServerMessage(NetworkText text, Color color)
		{
			return NetTextModule.SerializeServerMessage(text, color, byte.MaxValue);
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x005E0BB4 File Offset: 0x005DEDB4
		public static NetPacket SerializeServerMessage(NetworkText text, Color color, byte authorId)
		{
			NetPacket result = NetModule.CreatePacket<NetTextModule>(65530);
			result.Writer.Write(authorId);
			text.Serialize(result.Writer);
			result.Writer.WriteRGB(color);
			return result;
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x005E0BF4 File Offset: 0x005DEDF4
		private bool DeserializeAsClient(BinaryReader reader, int senderPlayerId)
		{
			byte messageAuthor = reader.ReadByte();
			NetworkText text = NetworkText.Deserialize(reader);
			Color color = reader.ReadRGB();
			ChatHelper.DisplayMessage(text, color, messageAuthor);
			return true;
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x005E0C20 File Offset: 0x005DEE20
		private bool DeserializeAsServer(BinaryReader reader, int senderPlayerId)
		{
			ChatMessage message = ChatMessage.Deserialize(reader);
			ChatManager.Commands.ProcessIncomingMessage(message, senderPlayerId);
			return true;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x005E0C41 File Offset: 0x005DEE41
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
