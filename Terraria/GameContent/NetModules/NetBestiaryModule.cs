using System;
using System.IO;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000633 RID: 1587
	public class NetBestiaryModule : NetModule
	{
		// Token: 0x060034E0 RID: 13536 RVA: 0x005E0508 File Offset: 0x005DE708
		public static NetPacket SerializeKillCount(int npcNetId, int killcount)
		{
			NetPacket result = NetModule.CreatePacket<NetBestiaryModule>(65530);
			result.Writer.Write(0);
			result.Writer.Write((short)npcNetId);
			result.Writer.Write7BitEncodedInt(killcount);
			return result;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x005E054C File Offset: 0x005DE74C
		public static NetPacket SerializeSight(int npcNetId)
		{
			NetPacket result = NetModule.CreatePacket<NetBestiaryModule>(65530);
			result.Writer.Write(1);
			result.Writer.Write((short)npcNetId);
			return result;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x005E0580 File Offset: 0x005DE780
		public static NetPacket SerializeChat(int npcNetId)
		{
			NetPacket result = NetModule.CreatePacket<NetBestiaryModule>(65530);
			result.Writer.Write(2);
			result.Writer.Write((short)npcNetId);
			return result;
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x005E05B4 File Offset: 0x005DE7B4
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			if (Main.dedServ)
			{
				return false;
			}
			switch (reader.ReadByte())
			{
			case 0:
			{
				short key = reader.ReadInt16();
				string bestiaryCreditId = ContentSamples.NpcsByNetId[(int)key].GetBestiaryCreditId();
				int killCount = reader.Read7BitEncodedInt();
				Main.BestiaryTracker.Kills.SetKillCountDirectly(bestiaryCreditId, killCount);
				break;
			}
			case 1:
			{
				short key2 = reader.ReadInt16();
				string bestiaryCreditId2 = ContentSamples.NpcsByNetId[(int)key2].GetBestiaryCreditId();
				Main.BestiaryTracker.Sights.SetWasSeenDirectly(bestiaryCreditId2);
				break;
			}
			case 2:
			{
				short key3 = reader.ReadInt16();
				string bestiaryCreditId3 = ContentSamples.NpcsByNetId[(int)key3].GetBestiaryCreditId();
				Main.BestiaryTracker.Chats.SetWasChatWithDirectly(bestiaryCreditId3);
				break;
			}
			}
			return true;
		}

		// Token: 0x02000634 RID: 1588
		private enum BestiaryUnlockType : byte
		{
			// Token: 0x040064FE RID: 25854
			Kill,
			// Token: 0x040064FF RID: 25855
			Sight,
			// Token: 0x04006500 RID: 25856
			Chat
		}
	}
}
