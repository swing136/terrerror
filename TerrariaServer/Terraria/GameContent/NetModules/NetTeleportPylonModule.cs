using System;
using System.IO;
using Terraria.DataStructures;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000785 RID: 1925
	public class NetTeleportPylonModule : NetModule
	{
		// Token: 0x06003F6D RID: 16237 RVA: 0x00634E00 File Offset: 0x00633000
		public static NetPacket SerializePylonWasAddedOrRemoved(TeleportPylonInfo info, NetTeleportPylonModule.SubPacketType packetType)
		{
			NetPacket result = NetModule.CreatePacket<NetTeleportPylonModule>(65530);
			result.Writer.Write((byte)packetType);
			result.Writer.Write(info.PositionInTiles.X);
			result.Writer.Write(info.PositionInTiles.Y);
			result.Writer.Write((byte)info.TypeOfPylon);
			return result;
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x00634E68 File Offset: 0x00633068
		public static NetPacket SerializeUseRequest(TeleportPylonInfo info)
		{
			NetPacket result = NetModule.CreatePacket<NetTeleportPylonModule>(65530);
			result.Writer.Write(2);
			result.Writer.Write(info.PositionInTiles.X);
			result.Writer.Write(info.PositionInTiles.Y);
			result.Writer.Write((byte)info.TypeOfPylon);
			return result;
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x00634ED0 File Offset: 0x006330D0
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

		// Token: 0x02000786 RID: 1926
		public enum SubPacketType : byte
		{
			// Token: 0x04006CE9 RID: 27881
			PylonWasAdded,
			// Token: 0x04006CEA RID: 27882
			PylonWasRemoved,
			// Token: 0x04006CEB RID: 27883
			PlayerRequestsTeleport
		}
	}
}
