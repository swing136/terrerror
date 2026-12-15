using System;
using System.IO;
using Terraria.GameContent.Creative;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000780 RID: 1920
	public class NetCreativePowersModule : NetModule
	{
		// Token: 0x06003F5E RID: 16222 RVA: 0x00634B78 File Offset: 0x00632D78
		public static NetPacket PreparePacket(ushort powerId, int specificInfoBytesInPacketCount)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativePowersModule>(65530);
			result.Writer.Write(powerId);
			return result;
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x00634BA0 File Offset: 0x00632DA0
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			ushort id = reader.ReadUInt16();
			ICreativePower creativePower;
			if (!CreativePowerManager.Instance.TryGetPower(id, out creativePower))
			{
				return false;
			}
			creativePower.DeserializeNetMessage(reader, userId);
			return true;
		}
	}
}
