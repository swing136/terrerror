using System;
using System.IO;
using Terraria.GameContent.Creative;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000782 RID: 1922
	public class NetCreativePowerPermissionsModule : NetModule
	{
		// Token: 0x06003F64 RID: 16228 RVA: 0x00634C94 File Offset: 0x00632E94
		public static NetPacket SerializeCurrentPowerPermissionLevel(ushort powerId, int level)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativePowerPermissionsModule>(65530);
			result.Writer.Write(0);
			result.Writer.Write(powerId);
			result.Writer.Write((byte)level);
			return result;
		}

		// Token: 0x06003F65 RID: 16229 RVA: 0x00634CD8 File Offset: 0x00632ED8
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

		// Token: 0x04006CE7 RID: 27879
		private const byte _setPermissionLevelId = 0;
	}
}
