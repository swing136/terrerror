using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000784 RID: 1924
	public class NetPingModule : NetModule
	{
		// Token: 0x06003F6A RID: 16234 RVA: 0x00634D9C File Offset: 0x00632F9C
		public static NetPacket Serialize(Vector2 position)
		{
			NetPacket result = NetModule.CreatePacket<NetPingModule>(65530);
			result.Writer.WriteVector2(position);
			return result;
		}

		// Token: 0x06003F6B RID: 16235 RVA: 0x00634DC4 File Offset: 0x00632FC4
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			Vector2 position = reader.ReadVector2();
			if (Main.dedServ)
			{
				NetManager.Instance.Broadcast(NetPingModule.Serialize(position), userId);
			}
			else
			{
				Main.Pings.Add(position);
			}
			return true;
		}
	}
}
