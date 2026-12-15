using System;
using Terraria.DataStructures;

namespace Terraria.Modules
{
	// Token: 0x020001CE RID: 462
	public class TilePlacementHooksModule
	{
		// Token: 0x06001BB8 RID: 7096 RVA: 0x00508144 File Offset: 0x00506344
		public TilePlacementHooksModule(TilePlacementHooksModule copyFrom = null)
		{
			if (copyFrom == null)
			{
				this.check = default(PlacementHook);
				this.postPlaceEveryone = default(PlacementHook);
				this.postPlaceMyPlayer = default(PlacementHook);
				this.placeOverride = default(PlacementHook);
				this.getStyleMethod = null;
				return;
			}
			this.check = copyFrom.check;
			this.postPlaceEveryone = copyFrom.postPlaceEveryone;
			this.postPlaceMyPlayer = copyFrom.postPlaceMyPlayer;
			this.placeOverride = copyFrom.placeOverride;
			this.getStyleMethod = copyFrom.getStyleMethod;
		}

		// Token: 0x04001713 RID: 5907
		public PlacementHook check;

		// Token: 0x04001714 RID: 5908
		public PlacementHook postPlaceEveryone;

		// Token: 0x04001715 RID: 5909
		public PlacementHook postPlaceMyPlayer;

		// Token: 0x04001716 RID: 5910
		public PlacementHook placeOverride;

		// Token: 0x04001717 RID: 5911
		public GetStyleMethod getStyleMethod;
	}
}
