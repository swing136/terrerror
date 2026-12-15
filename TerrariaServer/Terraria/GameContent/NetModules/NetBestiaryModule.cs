using System;
using System.IO;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x0200077D RID: 1917
	public class NetBestiaryModule : NetModule
	{
		// Token: 0x06003F56 RID: 16214 RVA: 0x00634990 File Offset: 0x00632B90
		public static NetPacket SerializeKillCount(int npcNetId, int killcount)
		{
			NetPacket result = NetModule.CreatePacket<NetBestiaryModule>(65530);
			result.Writer.Write(0);
			result.Writer.Write((short)npcNetId);
			result.Writer.Write7BitEncodedInt(killcount);
			return result;
		}

		// Token: 0x06003F57 RID: 16215 RVA: 0x006349D4 File Offset: 0x00632BD4
		public static NetPacket SerializeSight(int npcNetId)
		{
			NetPacket result = NetModule.CreatePacket<NetBestiaryModule>(65530);
			result.Writer.Write(1);
			result.Writer.Write((short)npcNetId);
			return result;
		}

		// Token: 0x06003F58 RID: 16216 RVA: 0x00634A08 File Offset: 0x00632C08
		public static NetPacket SerializeChat(int npcNetId)
		{
			NetPacket result = NetModule.CreatePacket<NetBestiaryModule>(65530);
			result.Writer.Write(2);
			result.Writer.Write((short)npcNetId);
			return result;
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x00634A3C File Offset: 0x00632C3C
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

		// Token: 0x0200077E RID: 1918
		private enum BestiaryUnlockType : byte
		{
			// Token: 0x04006CE4 RID: 27876
			Kill,
			// Token: 0x04006CE5 RID: 27877
			Sight,
			// Token: 0x04006CE6 RID: 27878
			Chat
		}
	}
}
