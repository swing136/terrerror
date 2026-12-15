using System;
using Terraria.ID;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000747 RID: 1863
	public class SalamanderShellyDadUICollectionInfoProvider : IBestiaryUICollectionInfoProvider
	{
		// Token: 0x06003A4E RID: 14926 RVA: 0x005FC38B File Offset: 0x005FA58B
		public SalamanderShellyDadUICollectionInfoProvider(string persistentId)
		{
			this._persistentIdentifierToCheck = persistentId;
			this._killCountNeededToFullyUnlock = CommonEnemyUICollectionInfoProvider.GetKillCountNeeded(persistentId);
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x005FC3A8 File Offset: 0x005FA5A8
		public BestiaryUICollectionInfo GetEntryUICollectionInfo()
		{
			BestiaryEntryUnlockState bestiaryEntryUnlockState = CommonEnemyUICollectionInfoProvider.GetUnlockStateByKillCount(Main.BestiaryTracker.Kills.GetKillCount(this._persistentIdentifierToCheck), false, this._killCountNeededToFullyUnlock);
			if (!this.IsIncludedInCurrentWorld())
			{
				bestiaryEntryUnlockState = this.GetLowestAvailableUnlockStateFromEntriesThatAreInWorld(bestiaryEntryUnlockState);
			}
			return new BestiaryUICollectionInfo
			{
				UnlockState = bestiaryEntryUnlockState
			};
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x005FC3F8 File Offset: 0x005FA5F8
		private BestiaryEntryUnlockState GetLowestAvailableUnlockStateFromEntriesThatAreInWorld(BestiaryEntryUnlockState unlockstatus)
		{
			BestiaryEntryUnlockState bestiaryEntryUnlockState = BestiaryEntryUnlockState.CanShowDropsWithDropRates_4;
			int[,] cavernMonsterType = NPC.cavernMonsterType;
			for (int i = 0; i < cavernMonsterType.GetLength(0); i++)
			{
				for (int j = 0; j < cavernMonsterType.GetLength(1); j++)
				{
					string persistentId = ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[cavernMonsterType[i, j]];
					BestiaryEntryUnlockState unlockStateByKillCount = CommonEnemyUICollectionInfoProvider.GetUnlockStateByKillCount(Main.BestiaryTracker.Kills.GetKillCount(persistentId), false, this._killCountNeededToFullyUnlock);
					if (bestiaryEntryUnlockState > unlockStateByKillCount)
					{
						bestiaryEntryUnlockState = unlockStateByKillCount;
					}
				}
			}
			return bestiaryEntryUnlockState;
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x005FC470 File Offset: 0x005FA670
		private bool IsIncludedInCurrentWorld()
		{
			int num = ContentSamples.NpcNetIdsByPersistentIds[this._persistentIdentifierToCheck];
			int[,] cavernMonsterType = NPC.cavernMonsterType;
			for (int i = 0; i < cavernMonsterType.GetLength(0); i++)
			{
				for (int j = 0; j < cavernMonsterType.GetLength(1); j++)
				{
					if (ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[cavernMonsterType[i, j]] == this._persistentIdentifierToCheck)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x0400670F RID: 26383
		private string _persistentIdentifierToCheck;

		// Token: 0x04006710 RID: 26384
		private int _killCountNeededToFullyUnlock;
	}
}
