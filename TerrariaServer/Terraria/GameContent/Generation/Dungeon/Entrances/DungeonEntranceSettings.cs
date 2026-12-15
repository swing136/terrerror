using System;

namespace Terraria.GameContent.Generation.Dungeon.Entrances
{
	// Token: 0x020008D8 RID: 2264
	public abstract class DungeonEntranceSettings
	{
		// Token: 0x040070C0 RID: 28864
		public DungeonEntranceType EntranceType;

		// Token: 0x040070C1 RID: 28865
		public int RandomSeed;

		// Token: 0x040070C2 RID: 28866
		public DungeonGenerationStyleData StyleData;

		// Token: 0x040070C3 RID: 28867
		public bool PrecalculateEntrancePosition;
	}
}
