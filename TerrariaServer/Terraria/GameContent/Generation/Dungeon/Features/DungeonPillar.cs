using System;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Features
{
	// Token: 0x020008BC RID: 2236
	public class DungeonPillar : DungeonFeature
	{
		// Token: 0x06004553 RID: 17747 RVA: 0x00661743 File Offset: 0x0065F943
		public DungeonPillar(DungeonFeatureSettings settings) : base(settings)
		{
			DungeonCrawler.CurrentDungeonData.dungeonFeatures.Add(this);
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x0066175C File Offset: 0x0065F95C
		public override bool GenerateFeature(DungeonData data, int x, int y)
		{
			this.generated = false;
			DungeonGenerationStyleData style = ((DungeonPillarSettings)this.settings).Style;
			if (this.Pillar(data, x, y, style, true))
			{
				this.generated = true;
				return true;
			}
			return false;
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x0012871C File Offset: 0x0012691C
		public override bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return true;
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x00661798 File Offset: 0x0065F998
		public bool Pillar(DungeonData data, int i, int j, DungeonGenerationStyleData styleData, bool generating = false)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			DungeonPillarSettings dungeonPillarSettings = (DungeonPillarSettings)this.settings;
			int width = dungeonPillarSettings.Width;
			int height = dungeonPillarSettings.Height;
			bool crowningOnTop = dungeonPillarSettings.CrowningOnTop;
			bool crowningOnBottom = dungeonPillarSettings.CrowningOnBottom;
			bool crowningStopsAtPillar = dungeonPillarSettings.CrowningStopsAtPillar;
			int num = 3;
			int num2 = 0;
			this.Bounds.SetBounds(i, j, i, j);
			int num3 = width / 2;
			for (int k = 0; k < width; k++)
			{
				int num4 = i + k - width / 2;
				int num5 = j;
				int num6 = j;
				DungeonPillar.GenerateTileStrip(dungeonPillarSettings, true, out num5, out num6, num4, j, height, styleData, false, false);
				this.Bounds.UpdateBounds(num4, num5, num4, num6);
				if (crowningOnTop)
				{
					int pillarHeight = crowningStopsAtPillar ? (num + 1) : 0;
					if (k == 0)
					{
						DungeonPillar.GenerateTileStrip(dungeonPillarSettings, true, out num2, out num2, num4 - 1, num5 + num, pillarHeight, styleData, false, true);
					}
					else if (k == width - 1)
					{
						DungeonPillar.GenerateTileStrip(dungeonPillarSettings, true, out num2, out num2, num4 + 1, num5 + num, pillarHeight, styleData, false, true);
					}
				}
				if (crowningOnBottom)
				{
					int pillarHeight2 = crowningStopsAtPillar ? (num + 1) : 0;
					if (k == 0)
					{
						DungeonPillar.GenerateTileStrip(dungeonPillarSettings, false, out num2, out num2, num4 - 1, num6 - num, pillarHeight2, styleData, true, false);
					}
					else if (k == width - 1)
					{
						DungeonPillar.GenerateTileStrip(dungeonPillarSettings, false, out num2, out num2, num4 + 1, num6 - num, pillarHeight2, styleData, true, false);
					}
				}
			}
			this.Bounds.CalculateHitbox();
			return true;
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x006618F4 File Offset: 0x0065FAF4
		public static void GenerateTileStrip(DungeonPillarSettings pillarSettings, bool upwards, out int topY, out int bottomY, int placeX, int placeY, int pillarHeight, DungeonGenerationStyleData styleData, bool smoothTop, bool smoothBottom)
		{
			ushort brickTileType = styleData.BrickTileType;
			ushort brickWallType = styleData.BrickWallType;
			byte? tilePaintColor = styleData.TilePaintColor;
			byte? wallPaintColor = styleData.WallPaintColor;
			PillarType pillarType = pillarSettings.PillarType;
			ushort num = (pillarType == PillarType.Wall) ? brickWallType : brickTileType;
			bool flag = pillarType == PillarType.Wall;
			byte? b = flag ? wallPaintColor : tilePaintColor;
			if (flag && pillarSettings.OverridePaintWall >= 0)
			{
				b = new byte?((byte)pillarSettings.OverridePaintWall);
			}
			if (!flag && pillarSettings.OverridePaintTile >= 0)
			{
				b = new byte?((byte)pillarSettings.OverridePaintTile);
			}
			bool flag2 = pillarType == PillarType.BlockActuatedSolidTop || pillarType == PillarType.BlockActuatedSolidTopAndBottom;
			bool flag3 = pillarType == PillarType.BlockActuatedSolidBottom || pillarType == PillarType.BlockActuatedSolidTopAndBottom;
			bool flag4 = pillarType == PillarType.BlockActuated || pillarType == PillarType.BlockActuatedSolidTop || pillarType == PillarType.BlockActuatedSolidBottom || pillarType == PillarType.BlockActuatedSolidTopAndBottom;
			int num2 = pillarHeight;
			if (num2 == 0)
			{
				int num3 = 0;
				if (upwards)
				{
					while (num3 > -100 && WorldGen.InWorld(placeX, placeY + num3, 10) && !Main.tile[placeX, placeY + num3].active())
					{
						num3--;
					}
					num2 = -num3;
				}
				else
				{
					while (num3 < 100 && WorldGen.InWorld(placeX, placeY + num3, 10) && !Main.tile[placeX, placeY + num3].active())
					{
						num3++;
					}
					num2 = num3;
					placeY += num2 - 1;
				}
			}
			topY = placeY;
			bottomY = placeY;
			if (num2 == 0)
			{
				return;
			}
			int num4 = -num2 + 1;
			int num5 = 0;
			if (upwards)
			{
				for (int i = num4; i <= num5; i++)
				{
					int num6 = placeY + i;
					if (num6 <= 10)
					{
						return;
					}
					Tile tile = Main.tile[placeX, num6];
					if (!pillarSettings.AlwaysPlaceEntirePillar && tile.active())
					{
						return;
					}
					if (flag)
					{
						tile.wall = num;
						if (b != null && b.Value >= 0)
						{
							tile.wallColor(b.Value);
						}
					}
					else
					{
						tile.ClearTile();
						tile.active(true);
						tile.type = num;
						if (b != null && b.Value >= 0)
						{
							tile.color(b.Value);
						}
						if ((i == num4 && smoothTop) || (i == num5 && smoothBottom))
						{
							Tile.SmoothSlope(placeX, num6, false, false);
						}
						if ((!flag2 || i >= num4 + 2) && (!flag3 || i <= num5 - 2) && flag4)
						{
							tile.inActive(true);
						}
					}
					if (num6 < topY)
					{
						topY = num6;
					}
					if (num6 > bottomY)
					{
						bottomY = num6;
					}
				}
				return;
			}
			for (int j = num5; j >= num4; j--)
			{
				int num7 = placeY + j;
				if (num7 >= Main.maxTilesY - 10)
				{
					break;
				}
				Tile tile2 = Main.tile[placeX, num7];
				if (!pillarSettings.AlwaysPlaceEntirePillar && tile2.active())
				{
					break;
				}
				if (flag)
				{
					tile2.wall = num;
					if (b != null && b.Value >= 0)
					{
						tile2.wallColor(b.Value);
					}
				}
				else
				{
					tile2.ClearTile();
					tile2.active(true);
					tile2.type = num;
					if (b != null && b.Value >= 0)
					{
						tile2.color(b.Value);
					}
					if ((j == num4 && smoothTop) || (j == num5 && smoothBottom))
					{
						Tile.SmoothSlope(placeX, num7, false, false);
					}
					if ((!flag2 || j >= num4 + 2) && (!flag3 || j <= num5 - 2) && flag4)
					{
						tile2.inActive(true);
					}
				}
				if (num7 < topY)
				{
					topY = num7;
				}
				if (num7 > bottomY)
				{
					bottomY = num7;
				}
			}
		}
	}
}
