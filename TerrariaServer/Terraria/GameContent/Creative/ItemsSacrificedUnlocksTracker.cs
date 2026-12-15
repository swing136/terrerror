using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using Terraria.ID;

namespace Terraria.GameContent.Creative
{
	// Token: 0x02000918 RID: 2328
	public class ItemsSacrificedUnlocksTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06004826 RID: 18470 RVA: 0x0069F0EC File Offset: 0x0069D2EC
		// (set) Token: 0x06004827 RID: 18471 RVA: 0x0069F0F4 File Offset: 0x0069D2F4
		public int LastEditId { get; private set; }

		// Token: 0x06004828 RID: 18472 RVA: 0x0069F0FD File Offset: 0x0069D2FD
		public void DismissNewlyUnlockedFromTeamMatesIcon()
		{
			this.AnyNewUnlocksFromTeammates = false;
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x0069F106 File Offset: 0x0069D306
		public ItemsSacrificedUnlocksTracker()
		{
			this._sacrificeCountByItemPersistentId = new ConcurrentDictionary<string, int>();
			this._sacrificesCountByItemIdCache = new Dictionary<int, int>();
			this._unlockedByTeammate = new Dictionary<int, string>();
			this._newlyUnlocked = new HashSet<int>();
			this.LastEditId = 0;
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x0069F144 File Offset: 0x0069D344
		public int GetSacrificeCount(int itemId)
		{
			int num;
			if (ContentSamples.CreativeResearchItemPersistentIdOverride.TryGetValue(itemId, out num))
			{
				itemId = num;
			}
			int result;
			this._sacrificesCountByItemIdCache.TryGetValue(itemId, out result);
			return result;
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x0069F174 File Offset: 0x0069D374
		public void ForEachItemWithResearchProgress(Action<int> action)
		{
			foreach (KeyValuePair<int, int> keyValuePair in this._sacrificesCountByItemIdCache)
			{
				if (keyValuePair.Value > 0)
				{
					action(keyValuePair.Key);
				}
			}
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x0069F1D8 File Offset: 0x0069D3D8
		public void CountFullyResearchedItems(out int fullyResearchedItems, out int allItems)
		{
			fullyResearchedItems = 0;
			allItems = 0;
			for (int i = 0; i < (int)ItemID.Count; i++)
			{
				int num;
				int num2;
				if (this.TryGetSacrificeNumbers(i, out num, out num2))
				{
					allItems++;
					if (num >= num2)
					{
						fullyResearchedItems++;
					}
				}
			}
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x0069F218 File Offset: 0x0069D418
		public bool TryGetSacrificeNumbers(int itemId, out int amountWeHave, out int amountNeededTotal)
		{
			int num;
			if (ContentSamples.CreativeResearchItemPersistentIdOverride.TryGetValue(itemId, out num))
			{
				itemId = num;
			}
			amountWeHave = (amountNeededTotal = 0);
			if (!CreativeItemSacrificesCatalog.Instance.TryGetSacrificeCountCapToUnlockInfiniteItems(itemId, out amountNeededTotal))
			{
				return false;
			}
			this._sacrificesCountByItemIdCache.TryGetValue(itemId, out amountWeHave);
			return true;
		}

		// Token: 0x0600482E RID: 18478 RVA: 0x0069F260 File Offset: 0x0069D460
		public bool IsFullyResearched(int itemId)
		{
			int num;
			int num2;
			return this.TryGetSacrificeNumbers(itemId, out num, out num2) && num >= num2;
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x0069F283 File Offset: 0x0069D483
		public bool IsNewlyResearched(int itemId)
		{
			return this._newlyUnlocked.Contains(itemId);
		}

		// Token: 0x06004830 RID: 18480 RVA: 0x0069F291 File Offset: 0x0069D491
		public void ClearNewlyResearchedStatus(int itemId)
		{
			this._newlyUnlocked.Remove(itemId);
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x0069F2A0 File Offset: 0x0069D4A0
		public bool TryGetTeammateUnlockCredit(int itemId, out string teammateName)
		{
			return this._unlockedByTeammate.TryGetValue(itemId, out teammateName);
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x0069F2B0 File Offset: 0x0069D4B0
		public void RegisterItemSacrifice(int itemId, int amount, string teammateName = null)
		{
			int num;
			if (ContentSamples.CreativeResearchItemPersistentIdOverride.TryGetValue(itemId, out num))
			{
				itemId = num;
			}
			string key;
			if (!ContentSamples.ItemPersistentIdsByNetIds.TryGetValue(itemId, out key))
			{
				return;
			}
			int num2;
			if (!CreativeItemSacrificesCatalog.Instance.TryGetSacrificeCountCapToUnlockInfiniteItems(itemId, out num2))
			{
				return;
			}
			int num3;
			this._sacrificeCountByItemPersistentId.TryGetValue(key, out num3);
			if (num3 >= num2)
			{
				return;
			}
			num3 = Math.Min(num3 + amount, num2);
			this._sacrificeCountByItemPersistentId[key] = num3;
			this._sacrificesCountByItemIdCache[itemId] = num3;
			this.MarkContentsDirty();
			if (num3 >= num2)
			{
				this._newlyUnlocked.Add(itemId);
				if (teammateName != null)
				{
					this.AnyNewUnlocksFromTeammates = true;
					this._unlockedByTeammate[itemId] = teammateName;
				}
			}
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x0069F358 File Offset: 0x0069D558
		public void SetSacrificeCountDirectly(string persistentId, int sacrificeCount)
		{
			int value = Utils.Clamp<int>(sacrificeCount, 0, 9999);
			this._sacrificeCountByItemPersistentId[persistentId] = value;
			int key;
			if (!ContentSamples.ItemNetIdsByPersistentIds.TryGetValue(persistentId, out key))
			{
				return;
			}
			this._sacrificesCountByItemIdCache[key] = value;
			this.MarkContentsDirty();
		}

		// Token: 0x06004834 RID: 18484 RVA: 0x0069F3A4 File Offset: 0x0069D5A4
		public void Save(BinaryWriter writer)
		{
			writer.Write(false);
			KeyValuePair<string, int>[] array = this._sacrificeCountByItemPersistentId.ToArray();
			writer.Write(array.Length);
			foreach (KeyValuePair<string, int> keyValuePair in array)
			{
				writer.Write(keyValuePair.Key);
				writer.Write(keyValuePair.Value);
			}
		}

		// Token: 0x06004835 RID: 18485 RVA: 0x0069F400 File Offset: 0x0069D600
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			if (gameVersionSaveWasMadeOn >= 282)
			{
				reader.ReadBoolean();
			}
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string key = reader.ReadString();
				int value = reader.ReadInt32();
				int key2;
				if (ContentSamples.ItemNetIdsByPersistentIds.TryGetValue(key, out key2))
				{
					int num2;
					if (ContentSamples.CreativeResearchItemPersistentIdOverride.TryGetValue(key2, out num2))
					{
						key2 = num2;
					}
					this._sacrificesCountByItemIdCache[key2] = value;
					string text;
					if (ContentSamples.ItemPersistentIdsByNetIds.TryGetValue(key2, out text))
					{
						key = text;
					}
				}
				this._sacrificeCountByItemPersistentId[key] = value;
			}
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x0069F490 File Offset: 0x0069D690
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
				reader.ReadInt32();
			}
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x0069F4BE File Offset: 0x0069D6BE
		public void Reset()
		{
			this._sacrificeCountByItemPersistentId.Clear();
			this._sacrificesCountByItemIdCache.Clear();
			this.AnyNewUnlocksFromTeammates = false;
			this._unlockedByTeammate.Clear();
			this._newlyUnlocked.Clear();
			this.MarkContentsDirty();
		}

		// Token: 0x06004838 RID: 18488 RVA: 0x0001997E File Offset: 0x00017B7E
		public void OnPlayerJoining(int playerIndex)
		{
		}

		// Token: 0x06004839 RID: 18489 RVA: 0x0069F4FC File Offset: 0x0069D6FC
		public void MarkContentsDirty()
		{
			int lastEditId = this.LastEditId;
			this.LastEditId = lastEditId + 1;
		}

		// Token: 0x0400725B RID: 29275
		public const int POSITIVE_SACRIFICE_COUNT_CAP = 9999;

		// Token: 0x0400725C RID: 29276
		private ConcurrentDictionary<string, int> _sacrificeCountByItemPersistentId;

		// Token: 0x0400725D RID: 29277
		private Dictionary<int, int> _sacrificesCountByItemIdCache;

		// Token: 0x0400725E RID: 29278
		private Dictionary<int, string> _unlockedByTeammate;

		// Token: 0x0400725F RID: 29279
		private HashSet<int> _newlyUnlocked;

		// Token: 0x04007260 RID: 29280
		public bool AnyNewUnlocksFromTeammates;
	}
}
