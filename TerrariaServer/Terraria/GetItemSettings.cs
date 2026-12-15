using System;

namespace Terraria
{
	// Token: 0x02000093 RID: 147
	public struct GetItemSettings
	{
		// Token: 0x06000B6C RID: 2924 RVA: 0x00279AC8 File Offset: 0x00277CC8
		public GetItemSettings(bool LongText = false, bool NoText = false, bool CanGoIntoVoidVault = false, bool NoSound = false, Action<Item> StepAfterHandlingSlotNormally = null, bool NoCoinMerge = false)
		{
			this.LongText = LongText;
			this.NoText = NoText;
			this.CanGoIntoVoidVault = CanGoIntoVoidVault;
			this.NoSound = NoSound;
			this.StepAfterHandlingSlotNormally = StepAfterHandlingSlotNormally;
			this.NoCoinMerge = NoCoinMerge;
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00279AF7 File Offset: 0x00277CF7
		public void HandlePostAction(Item item)
		{
			if (this.StepAfterHandlingSlotNormally != null)
			{
				this.StepAfterHandlingSlotNormally(item);
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00279B0D File Offset: 0x00277D0D
		private static void MakeNewAndShiny(Item item)
		{
			item.newAndShiny = true;
		}

		// Token: 0x04000BA2 RID: 2978
		public static GetItemSettings GiftRecieved = new GetItemSettings(true, false, false, false, null, false);

		// Token: 0x04000BA3 RID: 2979
		public static GetItemSettings LootAllFromBank = default(GetItemSettings);

		// Token: 0x04000BA4 RID: 2980
		public static GetItemSettings LootAllFromChest = new GetItemSettings(false, false, true, false, null, false);

		// Token: 0x04000BA5 RID: 2981
		public static GetItemSettings PickupItemFromWorld = new GetItemSettings(false, false, true, false, null, false);

		// Token: 0x04000BA6 RID: 2982
		public static GetItemSettings QuickTransferFromSlot = new GetItemSettings(false, true, false, false, null, false);

		// Token: 0x04000BA7 RID: 2983
		public static GetItemSettings ReturnItemFromSlot = new GetItemSettings(false, true, false, false, null, false);

		// Token: 0x04000BA8 RID: 2984
		public static GetItemSettings ReturnItemShowAsNew = new GetItemSettings(false, true, false, false, new Action<Item>(GetItemSettings.MakeNewAndShiny), false);

		// Token: 0x04000BA9 RID: 2985
		public static GetItemSettings ItemCreatedFromItemUsage = default(GetItemSettings);

		// Token: 0x04000BAA RID: 2986
		public static GetItemSettings RefundConsumedItem = new GetItemSettings(false, true, true, true, null, false);

		// Token: 0x04000BAB RID: 2987
		public static GetItemSettings ReturnItemShowAsNewNoCoinMerge = new GetItemSettings(false, true, false, false, new Action<Item>(GetItemSettings.MakeNewAndShiny), true);

		// Token: 0x04000BAC RID: 2988
		public readonly bool LongText;

		// Token: 0x04000BAD RID: 2989
		public readonly bool NoText;

		// Token: 0x04000BAE RID: 2990
		public readonly bool CanGoIntoVoidVault;

		// Token: 0x04000BAF RID: 2991
		public readonly bool NoSound;

		// Token: 0x04000BB0 RID: 2992
		public readonly bool NoCoinMerge;

		// Token: 0x04000BB1 RID: 2993
		public readonly Action<Item> StepAfterHandlingSlotNormally;
	}
}
