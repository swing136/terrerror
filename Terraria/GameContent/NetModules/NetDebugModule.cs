using System;
using System.IO;
using Terraria.Net;
using Terraria.Testing.ChatCommands;
using Terraria.UI.Chat;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200063D RID: 1597
	public class NetDebugModule : NetModule
	{
		// Token: 0x060034FB RID: 13563 RVA: 0x005E0B34 File Offset: 0x005DED34
		public static NetPacket Serialize(DebugMessage message)
		{
			NetPacket result = NetModule.CreatePacket<NetDebugModule>(65530);
			message.Serialize(result.Writer);
			return result;
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x005E0B5C File Offset: 0x005DED5C
		public override bool Deserialize(BinaryReader reader, int senderPlayerId)
		{
			DebugMessage message = DebugMessage.Deserialize((byte)senderPlayerId, reader);
			ChatManager.DebugCommands.Process(message);
			return true;
		}
	}
}
