using System;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008C0 RID: 2240
	public abstract class DungeonWindow : DungeonFeature
	{
		// Token: 0x0600455D RID: 17757 RVA: 0x00661743 File Offset: 0x0065F943
		public DungeonWindow(DungeonFeatureSettings settings) : base(settings)
		{
			DungeonCrawler.CurrentDungeonData.dungeonFeatures.Add(this);
		}

		// Token: 0x0600455E RID: 17758 RVA: 0x0066207F File Offset: 0x0066027F
		public override bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return feature is DungeonGlobalWallVariants;
		}
	}
}
