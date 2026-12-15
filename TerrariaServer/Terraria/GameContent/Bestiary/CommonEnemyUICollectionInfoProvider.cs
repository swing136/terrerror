using System;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009C5 RID: 2501
	public class CommonEnemyUICollectionInfoProvider : IBestiaryUICollectionInfoProvider
	{
		// Token: 0x06004BBB RID: 19387 RVA: 0x006BC134 File Offset: 0x006BA334
		public CommonEnemyUICollectionInfoProvider(string persistentId, bool quickUnlock)
		{
			this._persistentIdentifierToCheck = persistentId;
			this._quickUnlock = quickUnlock;
			this._killCountNeededToFullyUnlock = CommonEnemyUICollectionInfoProvider.GetKillCountNeeded(persistentId);
		}

		// Token: 0x06004BBC RID: 19388 RVA: 0x006BC158 File Offset: 0x006BA358
		public static int GetKillCountNeeded(string persistentId)
		{
			int defaultKillsForBannerNeeded = ItemID.Sets.DefaultKillsForBannerNeeded;
			int key;
			if (!ContentSamples.NpcNetIdsByPersistentIds.TryGetValue(persistentId, out key))
			{
				return defaultKillsForBannerNeeded;
			}
			NPC npc;
			if (!ContentSamples.NpcsByNetId.TryGetValue(key, out npc))
			{
				return defaultKillsForBannerNeeded;
			}
			int num = BannerSystem.BannerToItem(BannerSystem.NPCtoBanner(npc.BannerID()));
			return ItemID.Sets.KillsToBanner[num];
		}

		// Token: 0x06004BBD RID: 19389 RVA: 0x006BC1A8 File Offset: 0x006BA3A8
		public BestiaryUICollectionInfo GetEntryUICollectionInfo()
		{
			int killCount = Main.BestiaryTracker.Kills.GetKillCount(this._persistentIdentifierToCheck);
			BestiaryEntryUnlockState unlockStateByKillCount = this.GetUnlockStateByKillCount(killCount, this._quickUnlock);
			return new BestiaryUICollectionInfo
			{
				UnlockState = unlockStateByKillCount
			};
		}

		// Token: 0x06004BBE RID: 19390 RVA: 0x006BC1EC File Offset: 0x006BA3EC
		public BestiaryEntryUnlockState GetUnlockStateByKillCount(int killCount, bool quickUnlock)
		{
			int killCountNeededToFullyUnlock = this._killCountNeededToFullyUnlock;
			return CommonEnemyUICollectionInfoProvider.GetUnlockStateByKillCount(killCount, quickUnlock, killCountNeededToFullyUnlock);
		}

		// Token: 0x06004BBF RID: 19391 RVA: 0x006BC208 File Offset: 0x006BA408
		public static BestiaryEntryUnlockState GetUnlockStateByKillCount(int killCount, bool quickUnlock, int fullKillCountNeeded)
		{
			int num = fullKillCountNeeded / 2;
			int num2 = fullKillCountNeeded / 5;
			BestiaryEntryUnlockState result;
			if (quickUnlock && killCount > 0)
			{
				result = BestiaryEntryUnlockState.CanShowDropsWithDropRates_4;
			}
			else if (killCount >= fullKillCountNeeded)
			{
				result = BestiaryEntryUnlockState.CanShowDropsWithDropRates_4;
			}
			else if (killCount >= num)
			{
				result = BestiaryEntryUnlockState.CanShowDropsWithoutDropRates_3;
			}
			else if (killCount >= num2)
			{
				result = BestiaryEntryUnlockState.CanShowStats_2;
			}
			else if (killCount >= 1)
			{
				result = BestiaryEntryUnlockState.CanShowPortraitOnly_1;
			}
			else
			{
				result = BestiaryEntryUnlockState.NotKnownAtAll_0;
			}
			return result;
		}

		// Token: 0x06004BC0 RID: 19392 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x0400740A RID: 29706
		private string _persistentIdentifierToCheck;

		// Token: 0x0400740B RID: 29707
		private bool _quickUnlock;

		// Token: 0x0400740C RID: 29708
		private int _killCountNeededToFullyUnlock;
	}
}
