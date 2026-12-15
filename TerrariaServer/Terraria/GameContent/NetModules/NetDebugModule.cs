using System;
using System.IO;
using Terraria.Net;
using Terraria.Testing.ChatCommands;
using Terraria.UI.Chat;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000787 RID: 1927
	public class NetDebugModule : NetModule
	{
		// Token: 0x06003F71 RID: 16241 RVA: 0x00634FBC File Offset: 0x006331BC
		public static NetPacket Serialize(DebugMessage message)
		{
			NetPacket result = NetModule.CreatePacket<NetDebugModule>(65530);
			message.Serialize(result.Writer);
			return result;
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x00634FE4 File Offset: 0x006331E4
		public override bool Deserialize(BinaryReader reader, int senderPlayerId)
		{
			DebugMessage message = DebugMessage.Deserialize((byte)senderPlayerId, reader);
			ChatManager.DebugCommands.Process(message);
			return true;
		}
	}
}
