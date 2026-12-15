using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200063A RID: 1594
	public class NetPingModule : NetModule
	{
		// Token: 0x060034F4 RID: 13556 RVA: 0x005E0914 File Offset: 0x005DEB14
		public static NetPacket Serialize(Vector2 position)
		{
			NetPacket result = NetModule.CreatePacket<NetPingModule>(65530);
			result.Writer.WriteVector2(position);
			return result;
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x005E093C File Offset: 0x005DEB3C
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
