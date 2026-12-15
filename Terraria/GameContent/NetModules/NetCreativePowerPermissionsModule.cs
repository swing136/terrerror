using System;
using System.IO;
using Terraria.GameContent.Creative;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000638 RID: 1592
	public class NetCreativePowerPermissionsModule : NetModule
	{
		// Token: 0x060034EE RID: 13550 RVA: 0x005E080C File Offset: 0x005DEA0C
		public static NetPacket SerializeCurrentPowerPermissionLevel(ushort powerId, int level)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativePowerPermissionsModule>(65530);
			result.Writer.Write(0);
			result.Writer.Write(powerId);
			result.Writer.Write((byte)level);
			return result;
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x005E0850 File Offset: 0x005DEA50
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			if (reader.ReadByte() == 0)
			{
				ushort id = reader.ReadUInt16();
				int currentPermissionLevel = (int)reader.ReadByte();
				if (Main.netMode == 2)
				{
					return false;
				}
				ICreativePower creativePower;
				if (!CreativePowerManager.Instance.TryGetPower(id, out creativePower))
				{
					return false;
				}
				creativePower.CurrentPermissionLevel = (PowerPermissionLevel)currentPermissionLevel;
			}
			return true;
		}

		// Token: 0x04006501 RID: 25857
		private const byte _setPermissionLevelId = 0;
	}
}
