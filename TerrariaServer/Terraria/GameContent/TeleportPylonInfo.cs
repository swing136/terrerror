using System;
using Terraria.DataStructures;

namespace Terraria.GameContent
{
	// Token: 0x0200055E RID: 1374
	public struct TeleportPylonInfo : IEquatable<TeleportPylonInfo>
	{
		// Token: 0x06003162 RID: 12642 RVA: 0x005C5A5E File Offset: 0x005C3C5E
		public bool Equals(TeleportPylonInfo other)
		{
			return this.PositionInTiles == other.PositionInTiles && this.TypeOfPylon == other.TypeOfPylon;
		}

		// Token: 0x040060C0 RID: 24768
		public Point16 PositionInTiles;

		// Token: 0x040060C1 RID: 24769
		public TeleportPylonType TypeOfPylon;
	}
}
