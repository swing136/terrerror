using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation.Dungeon.Features;

namespace Terraria.GameContent.Generation.Dungeon.Entrances
{
	// Token: 0x020009E0 RID: 2528
	public abstract class DungeonEntrance
	{
		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06004BB9 RID: 19385 RVA: 0x006B8FA4 File Offset: 0x006B71A4
		public bool Processed
		{
			get
			{
				return this.calculated || this.generated;
			}
		}

		// Token: 0x06004BBA RID: 19386 RVA: 0x006B8FB6 File Offset: 0x006B71B6
		public DungeonEntrance(DungeonEntranceSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004BBB RID: 19387
		public abstract void CalculateEntrance(DungeonData data, int x, int y);

		// Token: 0x06004BBC RID: 19388
		public abstract bool GenerateEntrance(DungeonData data, int x, int y);

		// Token: 0x06004BBD RID: 19389 RVA: 0x006B8FD0 File Offset: 0x006B71D0
		public virtual bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return !(feature is DungeonGlobalBiomeChests);
		}

		// Token: 0x040074DB RID: 29915
		public DungeonEntranceSettings settings;

		// Token: 0x040074DC RID: 29916
		public bool calculated;

		// Token: 0x040074DD RID: 29917
		public bool generated;

		// Token: 0x040074DE RID: 29918
		public DungeonBounds Bounds = new DungeonBounds();

		// Token: 0x040074DF RID: 29919
		public Point OldManSpawn;
	}
}
