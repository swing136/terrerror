using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009D7 RID: 2519
	public abstract class DungeonFeature : IDungeonFeature
	{
		// Token: 0x06004BA1 RID: 19361 RVA: 0x006B6DE4 File Offset: 0x006B4FE4
		public DungeonFeature(DungeonFeatureSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004BA2 RID: 19362
		public abstract bool GenerateFeature(DungeonData data, int x, int y);

		// Token: 0x06004BA3 RID: 19363 RVA: 0x0003AE5D File Offset: 0x0003905D
		public virtual bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return true;
		}

		// Token: 0x040074C1 RID: 29889
		public DungeonFeatureSettings settings;

		// Token: 0x040074C2 RID: 29890
		public DungeonBounds Bounds = new DungeonBounds();

		// Token: 0x040074C3 RID: 29891
		public bool generated;
	}
}
