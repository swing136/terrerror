using System;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008B5 RID: 2229
	public class DungeonGlobalBasicChests : GlobalDungeonFeature
	{
		// Token: 0x0600453F RID: 17727 RVA: 0x0065E883 File Offset: 0x0065CA83
		public DungeonGlobalBasicChests(DungeonFeatureSettings settings) : base(settings)
		{
			DungeonCrawler.CurrentDungeonData.dungeonFeatures.Add(this);
		}

		// Token: 0x06004540 RID: 17728 RVA: 0x0065E89C File Offset: 0x0065CA9C
		public override bool GenerateFeature(DungeonData data)
		{
			this.generated = false;
			this.BasicChests(data);
			this.generated = true;
			return true;
		}

		// Token: 0x06004541 RID: 17729 RVA: 0x0065E8B4 File Offset: 0x0065CAB4
		private void BasicChests(DungeonData data)
		{
			for (int i = 0; i < data.dungeonRooms.Count; i++)
			{
				DungeonRoom dungeonRoom = data.dungeonRooms[i];
				int num = 0;
				while (num < 1000 && !dungeonRoom.TryGenerateChestInRoom(data, this))
				{
					num++;
				}
			}
		}
	}
}
