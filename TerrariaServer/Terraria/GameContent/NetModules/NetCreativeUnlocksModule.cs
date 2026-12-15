using System;
using System.IO;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200077F RID: 1919
	public class NetCreativeUnlocksModule : NetModule
	{
		// Token: 0x06003F5B RID: 16219 RVA: 0x00634B00 File Offset: 0x00632D00
		public static NetPacket SerializeItemSacrifice(int itemId, int sacrificeCount)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativeUnlocksModule>(3);
			result.Writer.Write((short)itemId);
			result.Writer.Write((ushort)sacrificeCount);
			return result;
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x00634B34 File Offset: 0x00632D34
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			if (Main.dedServ)
			{
				return false;
			}
			short key = reader.ReadInt16();
			string persistentId = ContentSamples.ItemPersistentIdsByNetIds[(int)key];
			ushort sacrificeCount = reader.ReadUInt16();
			Main.LocalPlayerCreativeTracker.ItemSacrifices.SetSacrificeCountDirectly(persistentId, (int)sacrificeCount);
			return true;
		}
	}
}
