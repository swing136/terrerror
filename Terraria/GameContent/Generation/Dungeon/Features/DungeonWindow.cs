using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009C0 RID: 2496
	public abstract class DungeonWindow : DungeonFeature
	{
		// Token: 0x06004B59 RID: 19289 RVA: 0x006ADE36 File Offset: 0x006AC036
		public DungeonWindow(DungeonFeatureSettings settings) : base(settings)
		{
			DungeonCrawler.CurrentDungeonData.dungeonFeatures.Add(this);
		}

		// Token: 0x06004B5A RID: 19290 RVA: 0x006ADE4F File Offset: 0x006AC04F
		public override bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return feature is DungeonGlobalWallVariants;
		}
	}
}
