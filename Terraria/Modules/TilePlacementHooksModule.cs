using System;
using Terraria.DataStructures;

namespace Terraria.Modules
{
	// Token: 0x02000109 RID: 265
	public class TilePlacementHooksModule
	{
		// Token: 0x06001899 RID: 6297 RVA: 0x004FE474 File Offset: 0x004FC674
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

		// Token: 0x040014DD RID: 5341
		public PlacementHook check;

		// Token: 0x040014DE RID: 5342
		public PlacementHook postPlaceEveryone;

		// Token: 0x040014DF RID: 5343
		public PlacementHook postPlaceMyPlayer;

		// Token: 0x040014E0 RID: 5344
		public PlacementHook placeOverride;

		// Token: 0x040014E1 RID: 5345
		public GetStyleMethod getStyleMethod;
	}
}
