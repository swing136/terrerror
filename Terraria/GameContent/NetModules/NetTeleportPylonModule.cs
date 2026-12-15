using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200063B RID: 1595
	public class NetTeleportPylonModule : NetModule
	{
		// Token: 0x060034F7 RID: 13559 RVA: 0x005E0978 File Offset: 0x005DEB78
		public static NetPacket SerializePylonWasAddedOrRemoved(TeleportPylonInfo info, NetTeleportPylonModule.SubPacketType packetType)
		{
			NetPacket result = NetModule.CreatePacket<NetTeleportPylonModule>(65530);
			result.Writer.Write((byte)packetType);
			result.Writer.Write(info.PositionInTiles.X);
			result.Writer.Write(info.PositionInTiles.Y);
			result.Writer.Write((byte)info.TypeOfPylon);
			return result;
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x005E09E0 File Offset: 0x005DEBE0
		public static NetPacket SerializeUseRequest(TeleportPylonInfo info)
		{
			NetPacket result = NetModule.CreatePacket<NetTeleportPylonModule>(65530);
			result.Writer.Write(2);
			result.Writer.Write(info.PositionInTiles.X);
			result.Writer.Write(info.PositionInTiles.Y);
			result.Writer.Write((byte)info.TypeOfPylon);
			return result;
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x005E0A48 File Offset: 0x005DEC48
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			switch (reader.ReadByte())
			{
			case 0:
			{
				if (Main.dedServ)
				{
					return false;
				}
				TeleportPylonInfo info = default(TeleportPylonInfo);
				info.PositionInTiles = new Point16(reader.ReadInt16(), reader.ReadInt16());
				info.TypeOfPylon = (TeleportPylonType)reader.ReadByte();
				Main.PylonSystem.AddForClient(info);
				break;
			}
			case 1:
			{
				if (Main.dedServ)
				{
					return false;
				}
				TeleportPylonInfo info2 = default(TeleportPylonInfo);
				info2.PositionInTiles = new Point16(reader.ReadInt16(), reader.ReadInt16());
				info2.TypeOfPylon = (TeleportPylonType)reader.ReadByte();
				Main.PylonSystem.RemoveForClient(info2);
				break;
			}
			case 2:
			{
				TeleportPylonInfo info3 = default(TeleportPylonInfo);
				info3.PositionInTiles = new Point16(reader.ReadInt16(), reader.ReadInt16());
				info3.TypeOfPylon = (TeleportPylonType)reader.ReadByte();
				Main.PylonSystem.HandleTeleportRequest(info3, userId);
				break;
			}
			}
			return true;
		}

		// Token: 0x0200063C RID: 1596
		public enum SubPacketType : byte
		{
			// Token: 0x04006503 RID: 25859
			PylonWasAdded,
			// Token: 0x04006504 RID: 25860
			PylonWasRemoved,
			// Token: 0x04006505 RID: 25861
			PlayerRequestsTeleport
		}
	}
}
