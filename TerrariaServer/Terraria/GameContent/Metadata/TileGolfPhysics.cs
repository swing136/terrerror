using System;
using Newtonsoft.Json;

namespace Terraria.GameContent.Metadata
{
	// Token: 0x020005AE RID: 1454
	public class TileGolfPhysics
	{
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x005D31A4 File Offset: 0x005D13A4
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x005D31AC File Offset: 0x005D13AC
		[JsonProperty]
		public float DirectImpactDampening { get; private set; }

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06003337 RID: 13111 RVA: 0x005D31B5 File Offset: 0x005D13B5
		// (set) Token: 0x06003338 RID: 13112 RVA: 0x005D31BD File Offset: 0x005D13BD
		[JsonProperty]
		public float SideImpactDampening { get; private set; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x005D31C6 File Offset: 0x005D13C6
		// (set) Token: 0x0600333A RID: 13114 RVA: 0x005D31CE File Offset: 0x005D13CE
		[JsonProperty]
		public float ClubImpactDampening { get; private set; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600333B RID: 13115 RVA: 0x005D31D7 File Offset: 0x005D13D7
		// (set) Token: 0x0600333C RID: 13116 RVA: 0x005D31DF File Offset: 0x005D13DF
		[JsonProperty]
		public float PassThroughDampening { get; private set; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600333D RID: 13117 RVA: 0x005D31E8 File Offset: 0x005D13E8
		// (set) Token: 0x0600333E RID: 13118 RVA: 0x005D31F0 File Offset: 0x005D13F0
		[JsonProperty]
		public float ImpactDampeningResistanceEfficiency { get; private set; }
	}
}
