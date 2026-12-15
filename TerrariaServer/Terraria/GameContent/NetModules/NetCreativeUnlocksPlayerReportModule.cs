using System;
using System.IO;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000781 RID: 1921
	public class NetCreativeUnlocksPlayerReportModule : NetModule
	{
		// Token: 0x06003F61 RID: 16225 RVA: 0x00634BD0 File Offset: 0x00632DD0
		public static NetPacket SerializeSacrificeRequest(int userId, int itemId, int amount)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativeUnlocksPlayerReportModule>(65530);
			result.Writer.Write((byte)userId);
			result.Writer.Write((ushort)itemId);
			result.Writer.Write((ushort)amount);
			return result;
		}

		// Token: 0x06003F62 RID: 16226 RVA: 0x00634C14 File Offset: 0x00632E14
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			int num = (int)reader.ReadByte();
			int itemId = (int)reader.ReadUInt16();
			int amount = (int)reader.ReadUInt16();
			if (Main.dedServ)
			{
				NetManager.Instance.Broadcast(NetCreativeUnlocksPlayerReportModule.SerializeSacrificeRequest(userId, itemId, amount), userId);
				return true;
			}
			Player player = Main.player[num];
			if (Main.LocalPlayer.team > 0 && Main.LocalPlayer.team == player.team)
			{
				Main.LocalPlayerCreativeTracker.ItemSacrifices.RegisterItemSacrifice(itemId, amount, player.name);
			}
			return true;
		}
	}
}
