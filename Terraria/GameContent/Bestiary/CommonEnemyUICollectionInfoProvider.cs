using System;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000744 RID: 1860
	public class CommonEnemyUICollectionInfoProvider : IBestiaryUICollectionInfoProvider
	{
		// Token: 0x06003A41 RID: 14913 RVA: 0x005FC0A4 File Offset: 0x005FA2A4
		public CommonEnemyUICollectionInfoProvider(string persistentId, bool quickUnlock)
		{
			this._persistentIdentifierToCheck = persistentId;
			this._quickUnlock = quickUnlock;
			this._killCountNeededToFullyUnlock = CommonEnemyUICollectionInfoProvider.GetKillCountNeeded(persistentId);
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x005FC0C8 File Offset: 0x005FA2C8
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

		// Token: 0x06003A43 RID: 14915 RVA: 0x005FC118 File Offset: 0x005FA318
		public BestiaryUICollectionInfo GetEntryUICollectionInfo()
		{
			int killCount = Main.BestiaryTracker.Kills.GetKillCount(this._persistentIdentifierToCheck);
			BestiaryEntryUnlockState unlockStateByKillCount = this.GetUnlockStateByKillCount(killCount, this._quickUnlock);
			return new BestiaryUICollectionInfo
			{
				UnlockState = unlockStateByKillCount
			};
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x005FC15C File Offset: 0x005FA35C
		public BestiaryEntryUnlockState GetUnlockStateByKillCount(int killCount, bool quickUnlock)
		{
			int killCountNeededToFullyUnlock = this._killCountNeededToFullyUnlock;
			return CommonEnemyUICollectionInfoProvider.GetUnlockStateByKillCount(killCount, quickUnlock, killCountNeededToFullyUnlock);
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x005FC178 File Offset: 0x005FA378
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

		// Token: 0x06003A46 RID: 14918 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x04006708 RID: 26376
		private string _persistentIdentifierToCheck;

		// Token: 0x04006709 RID: 26377
		private bool _quickUnlock;

		// Token: 0x0400670A RID: 26378
		private int _killCountNeededToFullyUnlock;
	}
}
