using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009D8 RID: 2520
	public abstract class GlobalDungeonFeature : IDungeonFeature
	{
		// Token: 0x06004BA4 RID: 19364 RVA: 0x006B6DFE File Offset: 0x006B4FFE
		public GlobalDungeonFeature(DungeonFeatureSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004BA5 RID: 19365
		public abstract bool GenerateFeature(DungeonData data);

		// Token: 0x040074C4 RID: 29892
		public DungeonFeatureSettings settings;

		// Token: 0x040074C5 RID: 29893
		public bool generated;
	}
}
