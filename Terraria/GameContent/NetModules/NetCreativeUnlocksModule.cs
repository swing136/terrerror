using System;
using System.IO;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000635 RID: 1589
	public class NetCreativeUnlocksModule : NetModule
	{
		// Token: 0x060034E5 RID: 13541 RVA: 0x005E0678 File Offset: 0x005DE878
		public static NetPacket SerializeItemSacrifice(int itemId, int sacrificeCount)
		{
			NetPacket result = NetModule.CreatePacket<NetCreativeUnlocksModule>(3);
			result.Writer.Write((short)itemId);
			result.Writer.Write((ushort)sacrificeCount);
			return result;
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x005E06AC File Offset: 0x005DE8AC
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
