using System;
using System.Collections.Generic;
using System.IO;
using Terraria.UI;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006F0 RID: 1776
	public interface ICreativePower
	{
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600383C RID: 14396
		// (set) Token: 0x0600383D RID: 14397
		ushort PowerId { get; set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600383E RID: 14398
		// (set) Token: 0x0600383F RID: 14399
		string ServerConfigName { get; set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06003840 RID: 14400
		// (set) Token: 0x06003841 RID: 14401
		PowerPermissionLevel CurrentPermissionLevel { get; set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06003842 RID: 14402
		// (set) Token: 0x06003843 RID: 14403
		PowerPermissionLevel DefaultPermissionLevel { get; set; }

		// Token: 0x06003844 RID: 14404
		void DeserializeNetMessage(BinaryReader reader, int userId);

		// Token: 0x06003845 RID: 14405
		void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements);

		// Token: 0x06003846 RID: 14406
		bool GetIsUnlocked();
	}
}
