using System;

namespace Terraria
{
	// Token: 0x0200008C RID: 140
	public struct GetItemSettings
	{
		// Token: 0x0600095E RID: 2398 RVA: 0x002E769C File Offset: 0x002E589C
		public GetItemSettings(bool LongText = false, bool NoText = false, bool CanGoIntoVoidVault = false, bool NoSound = false, Action<Item> StepAfterHandlingSlotNormally = null, bool NoCoinMerge = false)
		{
			this.LongText = LongText;
			this.NoText = NoText;
			this.CanGoIntoVoidVault = CanGoIntoVoidVault;
			this.NoSound = NoSound;
			this.StepAfterHandlingSlotNormally = StepAfterHandlingSlotNormally;
			this.NoCoinMerge = NoCoinMerge;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x002E76CB File Offset: 0x002E58CB
		public void HandlePostAction(Item item)
		{
			if (this.StepAfterHandlingSlotNormally != null)
			{
				this.StepAfterHandlingSlotNormally(item);
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x002E76E1 File Offset: 0x002E58E1
		private static void MakeNewAndShiny(Item item)
		{
			item.newAndShiny = true;
		}

		// Token: 0x040006E4 RID: 1764
		public static GetItemSettings GiftRecieved = new GetItemSettings(true, false, false, false, null, false);

		// Token: 0x040006E5 RID: 1765
		public static GetItemSettings LootAllFromBank = default(GetItemSettings);

		// Token: 0x040006E6 RID: 1766
		public static GetItemSettings LootAllFromChest = new GetItemSettings(false, false, true, false, null, false);

		// Token: 0x040006E7 RID: 1767
		public static GetItemSettings PickupItemFromWorld = new GetItemSettings(false, false, true, false, null, false);

		// Token: 0x040006E8 RID: 1768
		public static GetItemSettings QuickTransferFromSlot = new GetItemSettings(false, true, false, false, null, false);

		// Token: 0x040006E9 RID: 1769
		public static GetItemSettings ReturnItemFromSlot = new GetItemSettings(false, true, false, false, null, false);

		// Token: 0x040006EA RID: 1770
		public static GetItemSettings ReturnItemShowAsNew = new GetItemSettings(false, true, false, false, new Action<Item>(GetItemSettings.MakeNewAndShiny), false);

		// Token: 0x040006EB RID: 1771
		public static GetItemSettings ItemCreatedFromItemUsage = default(GetItemSettings);

		// Token: 0x040006EC RID: 1772
		public static GetItemSettings RefundConsumedItem = new GetItemSettings(false, true, true, true, null, false);

		// Token: 0x040006ED RID: 1773
		public static GetItemSettings ReturnItemShowAsNewNoCoinMerge = new GetItemSettings(false, true, false, false, new Action<Item>(GetItemSettings.MakeNewAndShiny), true);

		// Token: 0x040006EE RID: 1774
		public readonly bool LongText;

		// Token: 0x040006EF RID: 1775
		public readonly bool NoText;

		// Token: 0x040006F0 RID: 1776
		public readonly bool CanGoIntoVoidVault;

		// Token: 0x040006F1 RID: 1777
		public readonly bool NoSound;

		// Token: 0x040006F2 RID: 1778
		public readonly bool NoCoinMerge;

		// Token: 0x040006F3 RID: 1779
		public readonly Action<Item> StepAfterHandlingSlotNormally;
	}
}
