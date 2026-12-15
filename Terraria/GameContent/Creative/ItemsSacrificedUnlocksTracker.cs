using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using Terraria.ID;

namespace Terraria.GameContent.Creative
{
	// Token: 0x0200070A RID: 1802
	public class ItemsSacrificedUnlocksTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600394B RID: 14667 RVA: 0x005F10AC File Offset: 0x005EF2AC
		// (set) Token: 0x0600394C RID: 14668 RVA: 0x005F10B4 File Offset: 0x005EF2B4
		public int LastEditId { get; private set; }

		// Token: 0x0600394D RID: 14669 RVA: 0x005F10BD File Offset: 0x005EF2BD
		public void DismissNewlyUnlockedFromTeamMatesIcon()
		{
			this.AnyNewUnlocksFromTeammates = false;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x005F10C6 File Offset: 0x005EF2C6
		public ItemsSacrificedUnlocksTracker()
		{
			this._sacrificeCountByItemPersistentId = new ConcurrentDictionary<string, int>();
			this._sacrificesCountByItemIdCache = new Dictionary<int, int>();
			this._unlockedByTeammate = new Dictionary<int, string>();
			this._newlyUnlocked = new HashSet<int>();
			this.LastEditId = 0;
		}

		// Token: 0x0600394F RID: 14671 RVA: 0x005F1104 File Offset: 0x005EF304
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

		// Token: 0x06003950 RID: 14672 RVA: 0x005F1134 File Offset: 0x005EF334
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

		// Token: 0x06003951 RID: 14673 RVA: 0x005F1198 File Offset: 0x005EF398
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

		// Token: 0x06003952 RID: 14674 RVA: 0x005F11D8 File Offset: 0x005EF3D8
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

		// Token: 0x06003953 RID: 14675 RVA: 0x005F1220 File Offset: 0x005EF420
		public bool IsFullyResearched(int itemId)
		{
			int num;
			int num2;
			return this.TryGetSacrificeNumbers(itemId, out num, out num2) && num >= num2;
		}

		// Token: 0x06003954 RID: 14676 RVA: 0x005F1243 File Offset: 0x005EF443
		public bool IsNewlyResearched(int itemId)
		{
			return this._newlyUnlocked.Contains(itemId);
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x005F1251 File Offset: 0x005EF451
		public void ClearNewlyResearchedStatus(int itemId)
		{
			this._newlyUnlocked.Remove(itemId);
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x005F1260 File Offset: 0x005EF460
		public bool TryGetTeammateUnlockCredit(int itemId, out string teammateName)
		{
			return this._unlockedByTeammate.TryGetValue(itemId, out teammateName);
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x005F1270 File Offset: 0x005EF470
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

		// Token: 0x06003958 RID: 14680 RVA: 0x005F1318 File Offset: 0x005EF518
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

		// Token: 0x06003959 RID: 14681 RVA: 0x005F1364 File Offset: 0x005EF564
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

		// Token: 0x0600395A RID: 14682 RVA: 0x005F13C0 File Offset: 0x005EF5C0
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

		// Token: 0x0600395B RID: 14683 RVA: 0x005F1450 File Offset: 0x005EF650
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.ReadString();
				reader.ReadInt32();
			}
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x005F147E File Offset: 0x005EF67E
		public void Reset()
		{
			this._sacrificeCountByItemPersistentId.Clear();
			this._sacrificesCountByItemIdCache.Clear();
			this.AnyNewUnlocksFromTeammates = false;
			this._unlockedByTeammate.Clear();
			this._newlyUnlocked.Clear();
			this.MarkContentsDirty();
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void OnPlayerJoining(int playerIndex)
		{
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x005F14BC File Offset: 0x005EF6BC
		public void MarkContentsDirty()
		{
			int lastEditId = this.LastEditId;
			this.LastEditId = lastEditId + 1;
		}

		// Token: 0x04006636 RID: 26166
		public const int POSITIVE_SACRIFICE_COUNT_CAP = 9999;

		// Token: 0x04006637 RID: 26167
		private ConcurrentDictionary<string, int> _sacrificeCountByItemPersistentId;

		// Token: 0x04006638 RID: 26168
		private Dictionary<int, int> _sacrificesCountByItemIdCache;

		// Token: 0x04006639 RID: 26169
		private Dictionary<int, string> _unlockedByTeammate;

		// Token: 0x0400663A RID: 26170
		private HashSet<int> _newlyUnlocked;

		// Token: 0x0400663B RID: 26171
		public bool AnyNewUnlocksFromTeammates;
	}
}
