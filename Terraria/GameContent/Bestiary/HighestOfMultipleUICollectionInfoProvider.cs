using System;
using Terraria.UI;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000745 RID: 1861
	public class HighestOfMultipleUICollectionInfoProvider : IBestiaryUICollectionInfoProvider
	{
		// Token: 0x06003A47 RID: 14919 RVA: 0x005FC1BD File Offset: 0x005FA3BD
		public HighestOfMultipleUICollectionInfoProvider(params IBestiaryUICollectionInfoProvider[] providers)
		{
			this._providers = providers;
			this._mainProviderIndex = 0;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x005FC1D4 File Offset: 0x005FA3D4
		public BestiaryUICollectionInfo GetEntryUICollectionInfo()
		{
			BestiaryUICollectionInfo entryUICollectionInfo = this._providers[this._mainProviderIndex].GetEntryUICollectionInfo();
			BestiaryEntryUnlockState unlockState = entryUICollectionInfo.UnlockState;
			for (int i = 0; i < this._providers.Length; i++)
			{
				BestiaryUICollectionInfo entryUICollectionInfo2 = this._providers[i].GetEntryUICollectionInfo();
				if (unlockState < entryUICollectionInfo2.UnlockState)
				{
					unlockState = entryUICollectionInfo2.UnlockState;
				}
			}
			entryUICollectionInfo.UnlockState = unlockState;
			return entryUICollectionInfo;
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public UIElement ProvideUIElement(BestiaryUICollectionInfo info)
		{
			return null;
		}

		// Token: 0x0400670B RID: 26379
		private IBestiaryUICollectionInfoProvider[] _providers;

		// Token: 0x0400670C RID: 26380
		private int _mainProviderIndex;
	}
}
