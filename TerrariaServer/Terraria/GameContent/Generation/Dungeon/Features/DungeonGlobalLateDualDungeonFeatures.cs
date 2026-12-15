using System;
using System.Collections.Generic;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008B8 RID: 2232
	public class DungeonGlobalLateDualDungeonFeatures : GlobalDungeonFeature
	{
		// Token: 0x06004548 RID: 17736 RVA: 0x0065E883 File Offset: 0x0065CA83
		public DungeonGlobalLateDualDungeonFeatures(DungeonFeatureSettings settings) : base(settings)
		{
			DungeonCrawler.CurrentDungeonData.dungeonFeatures.Add(this);
		}

		// Token: 0x06004549 RID: 17737 RVA: 0x00660C4F File Offset: 0x0065EE4F
		public override bool GenerateFeature(DungeonData data)
		{
			this.generated = false;
			this.LateDualDungeonFeatures(data);
			this.generated = true;
			return true;
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x00660C68 File Offset: 0x0065EE68
		public void LateDualDungeonFeatures(DungeonData data)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			int i = 0;
			while (i < data.genVars.dungeonGenerationStyles.Count)
			{
				DungeonGenerationStyleData dungeonGenerationStyleData = data.genVars.dungeonGenerationStyles[i];
				byte style = dungeonGenerationStyleData.Style;
				DungeonBounds dungeonBounds = data.outerProgressionBounds[i];
				if (style != 8 && style != 7)
				{
					goto IL_C8;
				}
				if (dungeonGenerationStyleData.BrickGrassTileType != null)
				{
					ushort value = dungeonGenerationStyleData.BrickGrassTileType.Value;
					for (int j = dungeonBounds.Left; j <= dungeonBounds.Right; j++)
					{
						for (int k = dungeonBounds.Top; k <= dungeonBounds.Bottom; k++)
						{
							Tile tile = Main.tile[j, k];
							if (tile.active() && tile.type == 59 && WorldGen.TileIsExposedToAir(j, k))
							{
								tile.type = value;
							}
						}
					}
					goto IL_C8;
				}
				IL_18E:
				i++;
				continue;
				IL_C8:
				if (style == 0)
				{
					for (int l = dungeonBounds.Left; l <= dungeonBounds.Right; l++)
					{
						for (int m = dungeonBounds.Top; m <= dungeonBounds.Bottom; m++)
						{
							Tile tile2 = Main.tile[l, m];
							Tile tile3 = Main.tile[l, m + 1];
							if (tile2.active() && tile2.type == 10 && (!tile3.active() || tile3.type != 10))
							{
								ushort wall = tile2.wall;
								if (wall >= 94 && wall <= 105)
								{
									WorldGen.KillTile(l, m, false, false, false);
									WorldGen.PlaceTile(l, m, 10, true, false, -1, 53);
								}
							}
						}
					}
					goto IL_18E;
				}
				goto IL_18E;
			}
			List<BiomeDungeonRoom> list = new List<BiomeDungeonRoom>();
			for (int n = 0; n < data.dungeonRooms.Count; n++)
			{
				DungeonRoom dungeonRoom = data.dungeonRooms[n];
				if (dungeonRoom is BiomeDungeonRoom)
				{
					list.Add((BiomeDungeonRoom)dungeonRoom);
				}
			}
			while (list.Count > 0)
			{
				BiomeDungeonRoom biomeDungeonRoom = list[0];
				this.LateDualDungeonFeatures_CleanOutEntrancesOfLiquids(biomeDungeonRoom);
				if (biomeDungeonRoom.settings.StyleData.Style == 8)
				{
					this.LateDualDungeonFeatures_GrowGrass(biomeDungeonRoom);
				}
				list.Remove(biomeDungeonRoom);
			}
			for (int num = 0; num < data.dungeonRooms.Count; num++)
			{
				data.dungeonRooms[num].GenerateLateDungeonFeaturesInRoom(data);
			}
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x00660ED0 File Offset: 0x0065F0D0
		private void LateDualDungeonFeatures_CleanOutEntrancesOfLiquids(BiomeDungeonRoom room)
		{
			DungeonBounds innerBounds = room.InnerBounds;
			int num = innerBounds.Left - 1;
			int num2 = innerBounds.Right + 1;
			int num3 = innerBounds.Top - 1;
			int num4 = innerBounds.Bottom + 1;
			int num5 = -1;
			for (int i = 0; i < 2; i++)
			{
				int num6 = (i == 0) ? num : num2;
				for (int j = num3; j <= num4; j++)
				{
					if (!innerBounds.Contains(num6, j))
					{
						if (Main.tile[num6, j].active())
						{
							if (num5 != -1)
							{
								this.LateDualDungeonFeatures_CleanOutEntrancesOfLiquids_ActuallyClearArea(num6, (num5 + j - 1) / 2);
							}
							num5 = -1;
						}
						else if (num5 == -1)
						{
							num5 = j;
						}
					}
				}
			}
			int num7 = -1;
			for (int k = 0; k < 2; k++)
			{
				int num8 = (k == 0) ? num3 : num4;
				for (int l = num; l <= num2; l++)
				{
					if (!innerBounds.Contains(l, num8))
					{
						if (Main.tile[l, num8].active())
						{
							if (num7 != -1)
							{
								this.LateDualDungeonFeatures_CleanOutEntrancesOfLiquids_ActuallyClearArea((num7 + l - 1) / 2, num8);
							}
							num7 = -1;
						}
						else if (num7 == -1)
						{
							num7 = l;
						}
					}
				}
			}
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x00660FF0 File Offset: 0x0065F1F0
		private void LateDualDungeonFeatures_CleanOutEntrancesOfLiquids_ActuallyClearArea(int x, int y)
		{
			int num = 30;
			for (int i = -num; i <= num; i++)
			{
				for (int j = -num; j <= num; j++)
				{
					Tile tile = Main.tile[x + i, y + j];
					if (tile.liquid > 0)
					{
						tile.liquid = 0;
						tile.liquidType(0);
					}
				}
			}
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x00661044 File Offset: 0x0065F244
		private void LateDualDungeonFeatures_GrowGrass(DungeonRoom room)
		{
			if (room == null || room.settings.StyleData.BrickGrassTileType == null)
			{
				return;
			}
			this.LateDualDungeonFeatures_GrowGrass(room, room.settings.StyleData.BrickTileType, room.settings.StyleData.BrickGrassTileType.Value);
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x00661098 File Offset: 0x0065F298
		private void LateDualDungeonFeatures_GrowGrass(DungeonRoom room, ushort dirtType, ushort grassType)
		{
			if (room == null)
			{
				return;
			}
			DungeonBounds outerBounds = room.OuterBounds;
			for (int i = outerBounds.Left; i <= outerBounds.Right; i++)
			{
				for (int j = outerBounds.Top; j <= outerBounds.Bottom; j++)
				{
					Tile tile = Main.tile[i, j];
					if (tile.active() && tile.type == dirtType && WorldGen.TileIsExposedToAir(i, j))
					{
						tile.type = grassType;
					}
				}
			}
		}
	}
}
