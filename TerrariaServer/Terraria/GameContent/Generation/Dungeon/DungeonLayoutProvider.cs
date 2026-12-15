using System;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000867 RID: 2151
	public abstract class DungeonLayoutProvider
	{
		// Token: 0x060043B3 RID: 17331 RVA: 0x0064A0D4 File Offset: 0x006482D4
		public DungeonLayoutProvider(DungeonLayoutProviderSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x060043B4 RID: 17332
		public abstract void ProvideLayout(DungeonData data, GenerationProgress progress, UnifiedRandom genRand, ref int roomDelay);

		// Token: 0x04006ED0 RID: 28368
		public DungeonLayoutProviderSettings settings;
	}
}
