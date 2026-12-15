using System;
using Newtonsoft.Json;

namespace Terraria.GameContent.Metadata
{
	// Token: 0x020005BC RID: 1468
	public class TileMaterial
	{
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x005D4EFD File Offset: 0x005D30FD
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x005D4F05 File Offset: 0x005D3105
		[JsonProperty]
		public TileGolfPhysics GolfPhysics { get; private set; }
	}
}
