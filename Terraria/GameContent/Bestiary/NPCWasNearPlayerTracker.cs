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
	// Token: 0x02000732 RID: 1842
	public class NPCWasNearPlayerTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x060039FF RID: 14847 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void PrepareSamplesBasedOptimizations()
		{
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x005FAE6C File Offset: 0x005F906C
		public NPCWasNearPlayerTracker()
		{
			this._wasNearPlayer = new HashSet<string>();
			this._playerHitboxesForBestiary = new List<Rectangle>();
			this._wasSeenNearPlayerByNetId = new List<int>();
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x005FAEA0 File Offset: 0x005F90A0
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

		// Token: 0x06003A02 RID: 14850 RVA: 0x005FAEF0 File Offset: 0x005F90F0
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

		// Token: 0x06003A03 RID: 14851 RVA: 0x005FAF40 File Offset: 0x005F9140
		public bool GetWasNearbyBefore(NPC npc)
		{
			string bestiaryCreditId = npc.GetBestiaryCreditId();
			return this.GetWasNearbyBefore(bestiaryCreditId);
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x005FAF5B File Offset: 0x005F915B
		public bool GetWasNearbyBefore(string persistentIdentifier)
		{
			return this._wasNearPlayer.Contains(persistentIdentifier);
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x005FAF6C File Offset: 0x005F916C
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

		// Token: 0x06003A06 RID: 14854 RVA: 0x005FAFF8 File Offset: 0x005F91F8
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string item = reader.ReadString();
				this._wasNearPlayer.Add(item);
			}
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x005FB02C File Offset: 0x005F922C
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
			}
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x005FB053 File Offset: 0x005F9253
		public void Reset()
		{
			this._wasNearPlayer.Clear();
			this._playerHitboxesForBestiary.Clear();
			this._wasSeenNearPlayerByNetId.Clear();
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x005FB078 File Offset: 0x005F9278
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

		// Token: 0x06003A0A RID: 14858 RVA: 0x005FB158 File Offset: 0x005F9358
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

		// Token: 0x040066E8 RID: 26344
		private object _entryCreationLock = new object();

		// Token: 0x040066E9 RID: 26345
		private HashSet<string> _wasNearPlayer;

		// Token: 0x040066EA RID: 26346
		private List<Rectangle> _playerHitboxesForBestiary;

		// Token: 0x040066EB RID: 26347
		private List<int> _wasSeenNearPlayerByNetId;
	}
}
