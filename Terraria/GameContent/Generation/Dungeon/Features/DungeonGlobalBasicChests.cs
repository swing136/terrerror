using System;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020009C4 RID: 2500
	public class DungeonGlobalBasicChests : GlobalDungeonFeature
	{
		// Token: 0x06004B61 RID: 19297 RVA: 0x006AE3B0 File Offset: 0x006AC5B0
		public DungeonGlobalBasicChests(DungeonFeatureSettings settings) : base(settings)
		{
			DungeonCrawler.CurrentDungeonData.dungeonFeatures.Add(this);
		}

		// Token: 0x06004B62 RID: 19298 RVA: 0x006AE3C9 File Offset: 0x006AC5C9
		public override bool GenerateFeature(DungeonData data)
		{
			this.generated = false;
			this.BasicChests(data);
			this.generated = true;
			return true;
		}

		// Token: 0x06004B63 RID: 19299 RVA: 0x006AE3E4 File Offset: 0x006AC5E4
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
