using System;

namespace Terraria.GameContent.Generation.Dungeon.Entrances
{
	// Token: 0x020009DF RID: 2527
	public abstract class DungeonEntranceSettings
	{
		// Token: 0x040074D7 RID: 29911
		public DungeonEntranceType EntranceType;

		// Token: 0x040074D8 RID: 29912
		public int RandomSeed;

		// Token: 0x040074D9 RID: 29913
		public DungeonGenerationStyleData StyleData;

		// Token: 0x040074DA RID: 29914
		public bool PrecalculateEntrancePosition;
	}
}
