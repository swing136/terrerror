using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008D0 RID: 2256
	public abstract class DungeonFeature : IDungeonFeature
	{
		// Token: 0x06004596 RID: 17814 RVA: 0x00668400 File Offset: 0x00666600
		public DungeonFeature(DungeonFeatureSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004597 RID: 17815
		public abstract bool GenerateFeature(DungeonData data, int x, int y);

		// Token: 0x06004598 RID: 17816 RVA: 0x0012871C File Offset: 0x0012691C
		public virtual bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return true;
		}

		// Token: 0x040070AA RID: 28842
		public DungeonFeatureSettings settings;

		// Token: 0x040070AB RID: 28843
		public DungeonBounds Bounds = new DungeonBounds();

		// Token: 0x040070AC RID: 28844
		public bool generated;
	}
}
