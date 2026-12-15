using System;
using Newtonsoft.Json;

namespace Terraria.GameContent.Metadata
{
	// Token: 0x020005AF RID: 1455
	public class TileMaterial
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x005D31F9 File Offset: 0x005D13F9
		// (set) Token: 0x06003341 RID: 13121 RVA: 0x005D3201 File Offset: 0x005D1401
		[JsonProperty]
		public TileGolfPhysics GolfPhysics { get; private set; }
	}
}
