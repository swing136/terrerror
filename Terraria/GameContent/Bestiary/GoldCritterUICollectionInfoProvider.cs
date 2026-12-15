using System;
using Terraria.ID;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000746 RID: 1862
	public class GoldCritterUICollectionInfoProvider : IBestiaryUICollectionInfoProvider
	{
		// Token: 0x06003A4A RID: 14922 RVA: 0x005FC238 File Offset: 0x005FA438
		public GoldCritterUICollectionInfoProvider(int[] normalCritterPersistentId, string goldCritterPersistentId)
		{
			this._normalCritterPersistentId = new string[normalCritterPersistentId.Length];
			for (int i = 0; i < normalCritterPersistentId.Length; i++)
			{
				this._normalCritterPersistentId[i] = ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[normalCritterPersistentId[i]];
			}
			this._goldCritterPersistentId = goldCritterPersistentId;
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x005FC284 File Offset: 0x005FA484
		public BestiaryUICollectionInfo GetEntryUICollectionInfo()
		{
			BestiaryEntryUnlockState unlockStateForCritter = this.GetUnlockStateForCritter(this._goldCritterPersistentId);
			BestiaryEntryUnlockState bestiaryEntryUnlockState = BestiaryEntryUnlockState.NotKnownAtAll_0;
			if (unlockStateForCritter > bestiaryEntryUnlockState)
			{
				bestiaryEntryUnlockState = unlockStateForCritter;
			}
			foreach (string persistentId in this._normalCritterPersistentId)
			{
				BestiaryEntryUnlockState unlockStateForCritter2 = this.GetUnlockStateForCritter(persistentId);
				if (unlockStateForCritter2 > bestiaryEntryUnlockState)
				{
					bestiaryEntryUnlockState = unlockStateForCritter2;
				}
			}
			BestiaryUICollectionInfo result = new BestiaryUICollectionInfo
			{
				UnlockState = bestiaryEntryUnlockState
			};
			if (bestiaryEntryUnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0)
			{
				return result;
			}
			if (!this.TryFindingOneGoldCritterThatIsAlreadyUnlocked())
			{
				return new BestiaryUICollectionInfo
				{
					UnlockState = BestiaryEntryUnlockState.NotKnownAtAll_0
				};
			}
			return result;
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x005FC30C File Offset: 0x005FA50C
		private bool TryFindingOneGoldCritterThatIsAlreadyUnlocked()
		{
			foreach (int key in NPCID.Sets.GoldCrittersCollection)
			{
				string persistentId = ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[key];
				if (this.GetUnlockStateForCritter(persistentId) > BestiaryEntryUnlockState.NotKnownAtAll_0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x005FC374 File Offset: 0x005FA574
		private BestiaryEntryUnlockState GetUnlockStateForCritter(string persistentId)
		{
			if (!Main.BestiaryTracker.Sights.GetWasNearbyBefore(persistentId))
			{
				return BestiaryEntryUnlockState.NotKnownAtAll_0;
			}
			return BestiaryEntryUnlockState.CanShowDropsWithDropRates_4;
		}

		// Token: 0x0400670D RID: 26381
		private string[] _normalCritterPersistentId;

		// Token: 0x0400670E RID: 26382
		private string _goldCritterPersistentId;
	}
}
