using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009C4 RID: 2500
	public class TownNPCUICollectionInfoProvider : IBestiaryUICollectionInfoProvider
	{
		// Token: 0x06004BB8 RID: 19384 RVA: 0x006BC0EC File Offset: 0x006BA2EC
		public TownNPCUICollectionInfoProvider(string persistentId)
		{
			this._persistentIdentifierToCheck = persistentId;
		}

		// Token: 0x06004BB9 RID: 19385 RVA: 0x006BC0FC File Offset: 0x006BA2FC
		public BestiaryUICollectionInfo GetEntryUICollectionInfo()
		{
			return new BestiaryUICollectionInfo
			{
				UnlockState = (Main.BestiaryTracker.Chats.GetWasChatWith(this._persistentIdentifierToCheck) ? BestiaryEntryUnlockState.CanShowDropsWithDropRates_4 : BestiaryEntryUnlockState.NotKnownAtAll_0)
			};
		}

		// Token: 0x06004BBA RID: 19386 RVA: 0x00323B1B File Offset: 0x00321D1B
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x04007409 RID: 29705
		private string _persistentIdentifierToCheck;
	}
}
