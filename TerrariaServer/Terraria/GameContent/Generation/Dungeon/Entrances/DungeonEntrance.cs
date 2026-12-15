using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation.Dungeon.Features;

namespace Terraria.GameContent.Generation.Dungeon.Entrances
{
	// Token: 0x020008D9 RID: 2265
	public abstract class DungeonEntrance
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060045AE RID: 17838 RVA: 0x0066A5C0 File Offset: 0x006687C0
		public bool Processed
		{
			get
			{
				return this.calculated || this.generated;
			}
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x0066A5D2 File Offset: 0x006687D2
		public DungeonEntrance(DungeonEntranceSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x060045B0 RID: 17840
		public abstract void CalculateEntrance(DungeonData data, int x, int y);

		// Token: 0x060045B1 RID: 17841
		public abstract bool GenerateEntrance(DungeonData data, int x, int y);

		// Token: 0x060045B2 RID: 17842 RVA: 0x0066A5EC File Offset: 0x006687EC
		public virtual bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return !(feature is DungeonGlobalBiomeChests);
		}

		// Token: 0x040070C4 RID: 28868
		public DungeonEntranceSettings settings;

		// Token: 0x040070C5 RID: 28869
		public bool calculated;

		// Token: 0x040070C6 RID: 28870
		public bool generated;

		// Token: 0x040070C7 RID: 28871
		public DungeonBounds Bounds = new DungeonBounds();

		// Token: 0x040070C8 RID: 28872
		public Point OldManSpawn;
	}
}
