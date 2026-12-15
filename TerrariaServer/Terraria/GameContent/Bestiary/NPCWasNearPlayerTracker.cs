using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.NetModules;
using Terraria.ID;
using Terraria.Net;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B3 RID: 2483
	public class NPCWasNearPlayerTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06004B79 RID: 19321 RVA: 0x0001997E File Offset: 0x00017B7E
		public void PrepareSamplesBasedOptimizations()
		{
		}

		// Token: 0x06004B7A RID: 19322 RVA: 0x006BAEFC File Offset: 0x006B90FC
		public NPCWasNearPlayerTracker()
		{
			this._wasNearPlayer = new HashSet<string>();
			this._playerHitboxesForBestiary = new List<Rectangle>();
			this._wasSeenNearPlayerByNetId = new List<int>();
		}

		// Token: 0x06004B7B RID: 19323 RVA: 0x006BAF30 File Offset: 0x006B9130
		public void RegisterWasNearby(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			bool flag = !this._wasNearPlayer.Contains(bestiaryCreditId);
			this.SetWasSeenDirectly(bestiaryCreditId);
			if (Main.netMode == 2 && flag)
			{
				NetManager.Instance.Broadcast(NetBestiaryModule.SerializeSight(npc.netID), -1);
			}
		}

		// Token: 0x06004B7C RID: 19324 RVA: 0x006BAF80 File Offset: 0x006B9180
		public void SetWasSeenDirectly(string persistentId)
		{
			object entryCreationLock = this._entryCreationLock;
			lock (entryCreationLock)
			{
				if (this._wasNearPlayer.Add(persistentId))
				{
					AchievementsHelper.TryGrantingBestiary100PercentAchievement();
				}
			}
		}

		// Token: 0x06004B7D RID: 19325 RVA: 0x006BAFD0 File Offset: 0x006B91D0
		public bool GetWasNearbyBefore(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			return this.GetWasNearbyBefore(bestiaryCreditId);
		}

		// Token: 0x06004B7E RID: 19326 RVA: 0x006BAFEB File Offset: 0x006B91EB
		public bool GetWasNearbyBefore(string persistentIdentifier)
		{
			return this._wasNearPlayer.Contains(persistentIdentifier);
		}

		// Token: 0x06004B7F RID: 19327 RVA: 0x006BAFFC File Offset: 0x006B91FC
		public void Save(BinaryWriter writer)
		{
			object entryCreationLock = this._entryCreationLock;
			lock (entryCreationLock)
			{
				writer.Write(this._wasNearPlayer.Count);
				foreach (string value in this._wasNearPlayer)
				{
					writer.Write(value);
				}
			}
		}

		// Token: 0x06004B80 RID: 19328 RVA: 0x006BB088 File Offset: 0x006B9288
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string item = reader.ReadString();
				this._wasNearPlayer.Add(item);
			}
		}

		// Token: 0x06004B81 RID: 19329 RVA: 0x006BB0BC File Offset: 0x006B92BC
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
			}
		}

		// Token: 0x06004B82 RID: 19330 RVA: 0x006BB0E3 File Offset: 0x006B92E3
		public void Reset()
		{
			this._wasNearPlayer.Clear();
			this._playerHitboxesForBestiary.Clear();
			this._wasSeenNearPlayerByNetId.Clear();
		}

		// Token: 0x06004B83 RID: 19331 RVA: 0x006BB108 File Offset: 0x006B9308
		public void ScanWorldForFinds()
		{
			this._playerHitboxesForBestiary.Clear();
			for (int i = 0; i < 255; i++)
			{
				Player player = Main.player[i];
				if (player.active)
				{
					this._playerHitboxesForBestiary.Add(player.HitboxForBestiaryNearbyCheck);
				}
			}
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				NPC npc = Main.npc[j];
				if (npc.active && npc.CountsAsACritter && !this._wasSeenNearPlayerByNetId.Contains(npc.netID))
				{
					Rectangle hitbox = npc.Hitbox;
					for (int k = 0; k < this._playerHitboxesForBestiary.Count; k++)
					{
						Rectangle value = this._playerHitboxesForBestiary[k];
						if (hitbox.Intersects(value))
						{
							this._wasSeenNearPlayerByNetId.Add(npc.netID);
							this.RegisterWasNearby(npc);
						}
					}
				}
			}
		}

		// Token: 0x06004B84 RID: 19332 RVA: 0x006BB1E8 File Offset: 0x006B93E8
		public void OnPlayerJoining(int playerIndex)
		{
			foreach (string key in this._wasNearPlayer)
			{
				int npcNetId;
				if (ContentSamples.NpcNetIdsByPersistentIds.TryGetValue(key, out npcNetId))
				{
					NetManager.Instance.SendToClient(NetBestiaryModule.SerializeSight(npcNetId), playerIndex);
				}
			}
		}

		// Token: 0x040073EA RID: 29674
		private object _entryCreationLock = new object();

		// Token: 0x040073EB RID: 29675
		private HashSet<string> _wasNearPlayer;

		// Token: 0x040073EC RID: 29676
		private List<Rectangle> _playerHitboxesForBestiary;

		// Token: 0x040073ED RID: 29677
		private List<int> _wasSeenNearPlayerByNetId;
	}
}
