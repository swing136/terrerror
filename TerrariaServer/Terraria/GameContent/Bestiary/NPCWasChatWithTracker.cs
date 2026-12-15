using System;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.NetModules;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B4 RID: 2484
	public class NPCWasChatWithTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06004B85 RID: 19333 RVA: 0x006BB254 File Offset: 0x006B9454
		public NPCWasChatWithTracker()
		{
			this._chattedWithPlayer = new HashSet<string>();
		}

		// Token: 0x06004B86 RID: 19334 RVA: 0x006BB274 File Offset: 0x006B9474
		public void RegisterChatStartWith(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			bool flag = !this._chattedWithPlayer.Contains(bestiaryCreditId);
			this.SetWasChatWithDirectly(bestiaryCreditId);
			if (Main.netMode == 2 && flag)
			{
				NetManager.Instance.Broadcast(NetBestiaryModule.SerializeChat(npc.netID), -1);
			}
		}

		// Token: 0x06004B87 RID: 19335 RVA: 0x006BB2C4 File Offset: 0x006B94C4
		public void SetWasChatWithDirectly(string persistentId)
		{
			object entryCreationLock = this._entryCreationLock;
			lock (entryCreationLock)
			{
				if (this._chattedWithPlayer.Add(persistentId))
				{
					AchievementsHelper.TryGrantingBestiary100PercentAchievement();
				}
			}
		}

		// Token: 0x06004B88 RID: 19336 RVA: 0x006BB314 File Offset: 0x006B9514
		public bool GetWasChatWith(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			return this._chattedWithPlayer.Contains(bestiaryCreditId);
		}

		// Token: 0x06004B89 RID: 19337 RVA: 0x006BB334 File Offset: 0x006B9534
		public bool GetWasChatWith(string persistentId)
		{
			return this._chattedWithPlayer.Contains(persistentId);
		}

		// Token: 0x06004B8A RID: 19338 RVA: 0x006BB344 File Offset: 0x006B9544
		public void Save(BinaryWriter writer)
		{
			object entryCreationLock = this._entryCreationLock;
			lock (entryCreationLock)
			{
				writer.Write(this._chattedWithPlayer.Count);
				foreach (string value in this._chattedWithPlayer)
				{
					writer.Write(value);
				}
			}
		}

		// Token: 0x06004B8B RID: 19339 RVA: 0x006BB3D0 File Offset: 0x006B95D0
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string item = reader.ReadString();
				this._chattedWithPlayer.Add(item);
			}
		}

		// Token: 0x06004B8C RID: 19340 RVA: 0x006BB404 File Offset: 0x006B9604
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
			}
		}

		// Token: 0x06004B8D RID: 19341 RVA: 0x006BB42B File Offset: 0x006B962B
		public void Reset()
		{
			this._chattedWithPlayer.Clear();
		}

		// Token: 0x06004B8E RID: 19342 RVA: 0x006BB438 File Offset: 0x006B9638
		public void OnPlayerJoining(int playerIndex)
		{
			foreach (string key in this._chattedWithPlayer)
			{
				int npcNetId;
				if (ContentSamples.NpcNetIdsByPersistentIds.TryGetValue(key, out npcNetId))
				{
					NetManager.Instance.SendToClient(NetBestiaryModule.SerializeChat(npcNetId), playerIndex);
				}
			}
		}

		// Token: 0x040073EE RID: 29678
		private object _entryCreationLock = new object();

		// Token: 0x040073EF RID: 29679
		private HashSet<string> _chattedWithPlayer;
	}
}
