using System;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.NetModules;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000733 RID: 1843
	public class NPCWasChatWithTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06003A0B RID: 14859 RVA: 0x005FB1C4 File Offset: 0x005F93C4
		public NPCWasChatWithTracker()
		{
			this._chattedWithPlayer = new HashSet<string>();
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x005FB1E4 File Offset: 0x005F93E4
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

		// Token: 0x06003A0D RID: 14861 RVA: 0x005FB234 File Offset: 0x005F9434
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

		// Token: 0x06003A0E RID: 14862 RVA: 0x005FB284 File Offset: 0x005F9484
		public bool GetWasChatWith(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			return this._chattedWithPlayer.Contains(bestiaryCreditId);
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x005FB2A4 File Offset: 0x005F94A4
		public bool GetWasChatWith(string persistentId)
		{
			return this._chattedWithPlayer.Contains(persistentId);
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x005FB2B4 File Offset: 0x005F94B4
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

		// Token: 0x06003A11 RID: 14865 RVA: 0x005FB340 File Offset: 0x005F9540
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string item = reader.ReadString();
				this._chattedWithPlayer.Add(item);
			}
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x005FB374 File Offset: 0x005F9574
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
			}
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x005FB39B File Offset: 0x005F959B
		public void Reset()
		{
			this._chattedWithPlayer.Clear();
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x005FB3A8 File Offset: 0x005F95A8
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

		// Token: 0x040066EC RID: 26348
		private object _entryCreationLock = new object();

		// Token: 0x040066ED RID: 26349
		private HashSet<string> _chattedWithPlayer;
	}
}
