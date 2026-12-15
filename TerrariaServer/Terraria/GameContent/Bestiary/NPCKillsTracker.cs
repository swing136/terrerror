using System;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.NetModules;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B2 RID: 2482
	public class NPCKillsTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06004B6F RID: 19311 RVA: 0x006BAC53 File Offset: 0x006B8E53
		public NPCKillsTracker()
		{
			this._killCountsByNpcId = new Dictionary<string, int>();
		}

		// Token: 0x06004B70 RID: 19312 RVA: 0x006BAC74 File Offset: 0x006B8E74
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

		// Token: 0x06004B71 RID: 19313 RVA: 0x006BACC4 File Offset: 0x006B8EC4
		public int GetKillCount(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			return this.GetKillCount(bestiaryCreditId);
		}

		// Token: 0x06004B72 RID: 19314 RVA: 0x006BACE0 File Offset: 0x006B8EE0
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

		// Token: 0x06004B73 RID: 19315 RVA: 0x006BAD48 File Offset: 0x006B8F48
		public int GetKillCount(string persistentId)
		{
			int result;
			this._killCountsByNpcId.TryGetValue(persistentId, out result);
			return result;
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x006BAD68 File Offset: 0x006B8F68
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

		// Token: 0x06004B75 RID: 19317 RVA: 0x006BAE08 File Offset: 0x006B9008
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

		// Token: 0x06004B76 RID: 19318 RVA: 0x006BAE44 File Offset: 0x006B9044
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
				reader.ReadInt32();
			}
		}

		// Token: 0x06004B77 RID: 19319 RVA: 0x006BAE72 File Offset: 0x006B9072
		public void Reset()
		{
			this._killCountsByNpcId.Clear();
		}

		// Token: 0x06004B78 RID: 19320 RVA: 0x006BAE80 File Offset: 0x006B9080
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

		// Token: 0x040073E7 RID: 29671
		private object _entryCreationLock = new object();

		// Token: 0x040073E8 RID: 29672
		public const int POSITIVE_KILL_COUNT_CAP = 999999999;

		// Token: 0x040073E9 RID: 29673
		private Dictionary<string, int> _killCountsByNpcId;
	}
}
