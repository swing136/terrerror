using System;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.NetModules;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000731 RID: 1841
	public class NPCKillsTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x060039F5 RID: 14837 RVA: 0x005FABC3 File Offset: 0x005F8DC3
		public NPCKillsTracker()
		{
			this._killCountsByNpcId = new Dictionary<string, int>();
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x005FABE4 File Offset: 0x005F8DE4
		public void RegisterKill(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			int num;
			this._killCountsByNpcId.TryGetValue(bestiaryCreditId, out num);
			num++;
			this.SetKillCountDirectly(bestiaryCreditId, num);
			if (Main.netMode == 2)
			{
				NetManager.Instance.Broadcast(NetBestiaryModule.SerializeKillCount(npc.netID, num), -1);
			}
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x005FAC34 File Offset: 0x005F8E34
		public int GetKillCount(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			return this.GetKillCount(bestiaryCreditId);
		}

		// Token: 0x060039F8 RID: 14840 RVA: 0x005FAC50 File Offset: 0x005F8E50
		public void SetKillCountDirectly(string persistentId, int killCount)
		{
			object entryCreationLock = this._entryCreationLock;
			lock (entryCreationLock)
			{
				bool flag2 = this._killCountsByNpcId.ContainsKey(persistentId);
				this._killCountsByNpcId[persistentId] = Utils.Clamp<int>(killCount, 0, 999999999);
				if (!flag2)
				{
					AchievementsHelper.TryGrantingBestiary100PercentAchievement();
				}
			}
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x005FACB8 File Offset: 0x005F8EB8
		public int GetKillCount(string persistentId)
		{
			int result;
			this._killCountsByNpcId.TryGetValue(persistentId, out result);
			return result;
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x005FACD8 File Offset: 0x005F8ED8
		public void Save(BinaryWriter writer)
		{
			Dictionary<string, int> killCountsByNpcId = this._killCountsByNpcId;
			lock (killCountsByNpcId)
			{
				writer.Write(this._killCountsByNpcId.Count);
				foreach (KeyValuePair<string, int> keyValuePair in this._killCountsByNpcId)
				{
					writer.Write(keyValuePair.Key);
					writer.Write(keyValuePair.Value);
				}
			}
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x005FAD78 File Offset: 0x005F8F78
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string key = reader.ReadString();
				int value = reader.ReadInt32();
				this._killCountsByNpcId[key] = value;
			}
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x005FADB4 File Offset: 0x005F8FB4
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
				reader.ReadInt32();
			}
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x005FADE2 File Offset: 0x005F8FE2
		public void Reset()
		{
			this._killCountsByNpcId.Clear();
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x005FADF0 File Offset: 0x005F8FF0
		public void OnPlayerJoining(int playerIndex)
		{
			foreach (KeyValuePair<string, int> keyValuePair in this._killCountsByNpcId)
			{
				int npcNetId;
				if (ContentSamples.NpcNetIdsByPersistentIds.TryGetValue(keyValuePair.Key, out npcNetId))
				{
					NetManager.Instance.SendToClient(NetBestiaryModule.SerializeKillCount(npcNetId, keyValuePair.Value), playerIndex);
				}
			}
		}

		// Token: 0x040066E5 RID: 26341
		private object _entryCreationLock = new object();

		// Token: 0x040066E6 RID: 26342
		public const int POSITIVE_KILL_COUNT_CAP = 999999999;

		// Token: 0x040066E7 RID: 26343
		private Dictionary<string, int> _killCountsByNpcId;
	}
}
