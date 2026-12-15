using System;
using System.Collections.Generic;
using System.IO;
using Terraria.UI;

namespace Terraria.GameContent.Creative
{
	// Token: 0x02000938 RID: 2360
	public interface ICreativePower
	{
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600488F RID: 18575
		// (set) Token: 0x06004890 RID: 18576
		ushort PowerId { get; set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06004891 RID: 18577
		// (set) Token: 0x06004892 RID: 18578
		string ServerConfigName { get; set; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06004893 RID: 18579
		// (set) Token: 0x06004894 RID: 18580
		PowerPermissionLevel CurrentPermissionLevel { get; set; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06004895 RID: 18581
		// (set) Token: 0x06004896 RID: 18582
		PowerPermissionLevel DefaultPermissionLevel { get; set; }

		// Token: 0x06004897 RID: 18583
		void DeserializeNetMessage(BinaryReader reader, int userId);

		// Token: 0x06004898 RID: 18584
		void ProvidePowerButtons(CreativePowerUIElementRequestInfo info, List<UIElement> elements);

		// Token: 0x06004899 RID: 18585
		bool GetIsUnlocked();
	}
}
