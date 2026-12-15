using System;
using Terraria.DataStructures;

namespace Terraria.GameContent
{
	// Token: 0x02000576 RID: 1398
	public struct TeleportPylonInfo : IEquatable<TeleportPylonInfo>
	{
		// Token: 0x060031B6 RID: 12726 RVA: 0x005CA292 File Offset: 0x005C8492
		public bool Equals(TeleportPylonInfo other)
		{
			return this.PositionInTiles == other.PositionInTiles && this.TypeOfPylon == other.TypeOfPylon;
		}

		// Token: 0x04006140 RID: 24896
		public Point16 PositionInTiles;

		// Token: 0x04006141 RID: 24897
		public TeleportPylonType TypeOfPylon;
	}
}
