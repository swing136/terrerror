using System;
using System.IO;
using Terraria.GameContent.Creative;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000636 RID: 1590
	public class NetCreativePowersModule : NetModule
	{
		// Token: 0x060034E8 RID: 13544 RVA: 0x005E06F0 File Offset: 0x005DE8F0
		public static NetPacket PreparePacket(ushort powerId, int specificInfoBytesInPacketCount)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativePowersModule>(65530);
			result.Writer.Write(powerId);
			return result;
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x005E0718 File Offset: 0x005DE918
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
