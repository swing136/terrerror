using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008D1 RID: 2257
	public abstract class GlobalDungeonFeature : IDungeonFeature
	{
		// Token: 0x06004599 RID: 17817 RVA: 0x0066841A File Offset: 0x0066661A
		public GlobalDungeonFeature(DungeonFeatureSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x0600459A RID: 17818
		public abstract bool GenerateFeature(DungeonData data);

		// Token: 0x040070AD RID: 28845
		public DungeonFeatureSettings settings;

		// Token: 0x040070AE RID: 28846
		public bool generated;
	}
}
