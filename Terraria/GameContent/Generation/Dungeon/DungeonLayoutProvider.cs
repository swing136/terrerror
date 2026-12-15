using System;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200098B RID: 2443
	public abstract class DungeonLayoutProvider
	{
		// Token: 0x06004A70 RID: 19056 RVA: 0x006A1D86 File Offset: 0x0069FF86
		public DungeonLayoutProvider(DungeonLayoutProviderSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004A71 RID: 19057
		public abstract void ProvideLayout(DungeonData data, GenerationProgress progress, UnifiedRandom genRand, ref int roomDelay);

		// Token: 0x040073E2 RID: 29666
		public DungeonLayoutProviderSettings settings;
	}
}
