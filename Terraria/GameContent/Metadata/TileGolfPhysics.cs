using System;
using Newtonsoft.Json;

namespace Terraria.GameContent.Metadata
{
	// Token: 0x020005BB RID: 1467
	public class TileGolfPhysics
	{
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x005D4EA8 File Offset: 0x005D30A8
		// (set) Token: 0x0600333F RID: 13119 RVA: 0x005D4EB0 File Offset: 0x005D30B0
		[JsonProperty]
		public float DirectImpactDampening { get; private set; }

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x005D4EB9 File Offset: 0x005D30B9
		// (set) Token: 0x06003341 RID: 13121 RVA: 0x005D4EC1 File Offset: 0x005D30C1
		[JsonProperty]
		public float SideImpactDampening { get; private set; }

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x005D4ECA File Offset: 0x005D30CA
		// (set) Token: 0x06003343 RID: 13123 RVA: 0x005D4ED2 File Offset: 0x005D30D2
		[JsonProperty]
		public float ClubImpactDampening { get; private set; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x005D4EDB File Offset: 0x005D30DB
		// (set) Token: 0x06003345 RID: 13125 RVA: 0x005D4EE3 File Offset: 0x005D30E3
		[JsonProperty]
		public float PassThroughDampening { get; private set; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x005D4EEC File Offset: 0x005D30EC
		// (set) Token: 0x06003347 RID: 13127 RVA: 0x005D4EF4 File Offset: 0x005D30F4
		[JsonProperty]
		public float ImpactDampeningResistanceEfficiency { get; private set; }
	}
}
