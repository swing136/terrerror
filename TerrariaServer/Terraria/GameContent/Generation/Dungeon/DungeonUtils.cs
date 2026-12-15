using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.ID;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200087D RID: 2173
	public class DungeonUtils
	{
		// Token: 0x06004415 RID: 17429 RVA: 0x0064F144 File Offset: 0x0064D344
		public static void CalculatePlatformsAndDoorsOnEdgesOfRoom(DungeonData dungeonData, DungeonBounds innerBounds, DungeonGenerationStyleData styleData, int? doorFluff = null, int? platformFluff = null)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			if (styleData == null)
			{
				if (!WorldGen.InWorld(innerBounds.Center.X, innerBounds.Center.Y, 5))
				{
					return;
				}
				Tile tile = Main.tile[innerBounds.Center.X, innerBounds.Center.Y];
				styleData = DungeonGenerationStyles.GetStyleForWall(dungeonData.genVars.dungeonGenerationStyles, (int)tile.wall);
				if (styleData == null && tile.active())
				{
					styleData = DungeonGenerationStyles.GetStyleForTile(dungeonData.genVars.dungeonGenerationStyles, (int)tile.type);
				}
				if (styleData == null)
				{
					styleData = dungeonData.genVars.dungeonStyle;
				}
			}
			bool flag = styleData.Style == 0;
			int num = Math.Max(5, innerBounds.Left);
			int num2 = Math.Min(Main.maxTilesX - 5, innerBounds.Right);
			int num3 = Math.Max(5, innerBounds.Top);
			int num4 = Math.Min(Main.maxTilesY - 5, innerBounds.Bottom);
			bool flag2 = false;
			bool flag3 = false;
			for (int i = num; i <= num2; i++)
			{
				if (!flag2 && !Main.tile[i, num3 - 1].active())
				{
					DungeonPlatformData item = new DungeonPlatformData
					{
						Position = new Point(i, num3 - 1),
						InAHallway = false,
						OverrideStyle = new int?(styleData.GetPlatformStyle(genRand))
					};
					if (platformFluff != null)
					{
						item.OverrideHeightFluff = new int?(platformFluff.Value);
					}
					dungeonData.dungeonPlatformData.Add(item);
					flag2 = true;
				}
				if (!flag3 && !Main.tile[i, num4 + 1].active())
				{
					DungeonPlatformData item2 = new DungeonPlatformData
					{
						Position = new Point(i, num4 + 1),
						InAHallway = false,
						OverrideStyle = new int?(styleData.GetPlatformStyle(genRand))
					};
					if (platformFluff != null)
					{
						item2.OverrideHeightFluff = new int?(platformFluff.Value);
					}
					dungeonData.dungeonPlatformData.Add(item2);
					flag3 = true;
				}
				if (flag2 && flag3)
				{
					break;
				}
			}
			if (styleData.DoorItemTypes != null)
			{
				int num5 = (flag || styleData.DoorItemTypes.Length == 0) ? -1 : styleData.DoorItemTypes[genRand.Next(styleData.DoorItemTypes.Length)];
				bool flag4 = false;
				bool flag5 = false;
				for (int j = num3; j <= num4; j++)
				{
					if (!flag4 && !Main.tile[num - 1, j].active())
					{
						bool flag6 = doorFluff != null && doorFluff.Value == 0;
						DungeonDoorData item3 = new DungeonDoorData
						{
							OverrideGenerationStyle = styleData,
							Position = new Point(num - 1, j),
							Direction = -1,
							InAHallway = false,
							SkipOtherDoorsCheck = flag6,
							SkipSpaceCheck = flag6,
							AlwaysClearArea = true
						};
						if (doorFluff != null)
						{
							item3.OverrideWidthFluff = new int?(doorFluff.Value);
						}
						if (num5 >= 0)
						{
							PlacementDetails placementDetails = ItemID.Sets.DerivedPlacementDetails[num5];
							item3.OverrideStyle = new int?((int)placementDetails.tileStyle);
						}
						dungeonData.dungeonDoorData.Add(item3);
						flag4 = true;
					}
					if (!flag5 && !Main.tile[num2 + 1, j].active())
					{
						bool flag7 = doorFluff != null && doorFluff.Value == 0;
						DungeonDoorData item4 = new DungeonDoorData
						{
							OverrideGenerationStyle = styleData,
							Position = new Point(num2 + 1, j),
							Direction = 1,
							InAHallway = false,
							SkipOtherDoorsCheck = flag7,
							SkipSpaceCheck = flag7,
							AlwaysClearArea = true
						};
						if (doorFluff != null)
						{
							item4.OverrideWidthFluff = new int?(doorFluff.Value);
						}
						if (num5 >= 0)
						{
							PlacementDetails placementDetails2 = ItemID.Sets.DerivedPlacementDetails[num5];
							item4.OverrideStyle = new int?((int)placementDetails2.tileStyle);
						}
						dungeonData.dungeonDoorData.Add(item4);
						flag5 = true;
					}
					if (flag4 && flag5)
					{
						break;
					}
				}
			}
		}

		// Token: 0x06004416 RID: 17430 RVA: 0x0064F564 File Offset: 0x0064D764
		public static void CalculatePlatformAndDoorsOnHallway(DungeonData dungeonData, Vector2D hallwayPoint, double hallwayDirectionY, DungeonGenerationStyleData styleData, double doorVariance = 0.1)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			if (styleData == null)
			{
				if (!WorldGen.InWorld((int)hallwayPoint.X, (int)hallwayPoint.Y, 5))
				{
					return;
				}
				Tile tile = Main.tile[(int)hallwayPoint.X, (int)hallwayPoint.Y];
				styleData = DungeonGenerationStyles.GetStyleForWall(dungeonData.genVars.dungeonGenerationStyles, (int)tile.wall);
				if (styleData == null && tile.active())
				{
					styleData = DungeonGenerationStyles.GetStyleForTile(dungeonData.genVars.dungeonGenerationStyles, (int)tile.type);
				}
				if (styleData == null)
				{
					styleData = dungeonData.genVars.dungeonStyle;
				}
			}
			bool flag = styleData.Style == 0;
			if (Math.Abs(hallwayDirectionY) <= doorVariance)
			{
				if (styleData.DoorItemTypes != null)
				{
					int num = (flag || styleData.DoorItemTypes.Length == 0) ? -1 : styleData.DoorItemTypes[genRand.Next(styleData.DoorItemTypes.Length)];
					DungeonDoorData item = new DungeonDoorData
					{
						OverrideGenerationStyle = styleData,
						Position = hallwayPoint.ToPoint(),
						Direction = 0,
						InAHallway = true,
						AlwaysClearArea = true
					};
					if (num >= 0)
					{
						PlacementDetails placementDetails = ItemID.Sets.DerivedPlacementDetails[num];
						item.OverrideStyle = new int?((int)placementDetails.tileStyle);
					}
					dungeonData.dungeonDoorData.Add(item);
					return;
				}
			}
			else
			{
				DungeonPlatformData item2 = new DungeonPlatformData
				{
					Position = hallwayPoint.ToPoint(),
					InAHallway = true,
					OverrideStyle = new int?(styleData.GetPlatformStyle(genRand))
				};
				dungeonData.dungeonPlatformData.Add(item2);
			}
		}

		// Token: 0x06004417 RID: 17431 RVA: 0x0064F6E8 File Offset: 0x0064D8E8
		public static void GenerateShimmerPool(int x, int y, int outerShapeSize = 15)
		{
			int num = 5;
			int num2 = Math.Max(1, outerShapeSize - num);
			Shapes.HalfCircle shape = new Shapes.HalfCircle(outerShapeSize, true);
			Shapes.HalfCircle shape2 = new Shapes.HalfCircle(num2, true);
			Point point = new Point(x, y + num2);
			WorldUtils.Gen(point, shape, Actions.Chain(new GenAction[]
			{
				new Actions.SetTile(667, false, false, false)
			}));
			WorldUtils.Gen(new Point(point.X, point.Y - num), shape2, Actions.Chain(new GenAction[]
			{
				new Actions.ClearTile(false),
				new Actions.SetLiquid(3, byte.MaxValue)
			}));
		}

		// Token: 0x06004418 RID: 17432 RVA: 0x0064F780 File Offset: 0x0064D980
		public static bool GenerateDungeonBiomeChest(DungeonData data, DungeonGlobalBiomeChests feature, DungeonGenerationStyleData styleData, DungeonBounds innerBounds, bool locked = true)
		{
			int left = innerBounds.Left;
			int right = innerBounds.Right;
			int y = innerBounds.Center.Y;
			int bottom = innerBounds.Bottom;
			return DungeonUtils.GenerateDungeonBiomeChest(data, feature, styleData, left, y, right, bottom, locked);
		}

		// Token: 0x06004419 RID: 17433 RVA: 0x0064F7BC File Offset: 0x0064D9BC
		public static bool GenerateDungeonBiomeChest(DungeonData data, DungeonGlobalBiomeChests feature, DungeonGenerationStyleData styleData, int minX, int minY, int maxX, int maxY, bool locked = true)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			int num = (int)Utils.Lerp((double)minX, (double)maxX, genRand.NextDouble());
			int num2 = (int)Utils.Lerp((double)minY, (double)maxY, genRand.NextDouble());
			if (!data.CanGenerateFeatureInArea(feature, num, num2, 1))
			{
				return false;
			}
			int num3 = 0;
			ushort chestTileType = 21;
			int chestStyle = 2;
			if (styleData.BiomeChestLootItemType >= 0)
			{
				num3 = styleData.BiomeChestLootItemType;
			}
			if (styleData.BiomeChestItemType >= 0)
			{
				PlacementDetails placementDetails = ItemID.Sets.DerivedPlacementDetails[styleData.BiomeChestItemType];
				chestTileType = (ushort)placementDetails.tileType;
				chestStyle = (int)placementDetails.tileStyle;
			}
			if (locked && styleData.LockedBiomeChestStyle >= 0)
			{
				chestStyle = styleData.LockedBiomeChestStyle;
			}
			if (num3 == 0)
			{
				return false;
			}
			Point zero = Point.Zero;
			return WorldGen.AddBuriedChest(num, num2, out zero, num3, false, chestStyle, false, chestTileType);
		}

		// Token: 0x0600441A RID: 17434 RVA: 0x0064F878 File Offset: 0x0064DA78
		public static bool GenerateDungeonRegularChest(DungeonData data, DungeonGlobalBasicChests feature, DungeonGenerationStyleData styleData, DungeonBounds innerBounds)
		{
			int left = innerBounds.Left;
			int right = innerBounds.Right;
			int y = innerBounds.Center.Y;
			int bottom = innerBounds.Bottom;
			return DungeonUtils.GenerateDungeonRegularChest(data, feature, styleData, left, y, right, bottom);
		}

		// Token: 0x0600441B RID: 17435 RVA: 0x0064F8B4 File Offset: 0x0064DAB4
		public static bool GenerateDungeonRegularChest(DungeonData data, DungeonGlobalBasicChests feature, DungeonGenerationStyleData styleData, int minX, int minY, int maxX, int maxY)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			int num = (int)Utils.Lerp((double)minX, (double)maxX, genRand.NextDouble());
			int num2 = (int)Utils.Lerp((double)minY, (double)maxY, genRand.NextDouble());
			if (!data.CanGenerateFeatureInArea(feature, num, num2, 1))
			{
				return false;
			}
			int num3 = -1;
			ushort chestTileType = 21;
			int chestStyle = 2;
			bool flag = false;
			byte style = styleData.Style;
			if (style != 0)
			{
				switch (style)
				{
				case 8:
				case 9:
				case 14:
					num3 = WorldGen.GetNextJungleChestItem();
					break;
				case 10:
					num3 = 1293;
					break;
				case 13:
					num3 = 832;
					if (genRand.Next(3) == 0)
					{
						num3 = 4281;
					}
					break;
				}
			}
			else
			{
				WorldGen.GetDungeonLootAndChestStyle(num, num2, ref num3, ref chestStyle);
				flag = true;
			}
			if (!flag && styleData.ChestItemTypes.Length != 0)
			{
				PlacementDetails placementDetails = ItemID.Sets.DerivedPlacementDetails[styleData.ChestItemTypes[genRand.Next(styleData.ChestItemTypes.Length)]];
				chestTileType = (ushort)placementDetails.tileType;
				chestStyle = (int)placementDetails.tileStyle;
			}
			if (num3 == 0 && genRand.Next(2) == 0)
			{
				return true;
			}
			bool flag2 = WorldGen.AddBuriedChest(num, num2, num3, false, chestStyle, false, chestTileType);
			if (flag2 && styleData.Style == 0)
			{
				GenVars.CurrentDungeonGenVars.dungeonLootStyle++;
			}
			return flag2;
		}

		// Token: 0x0600441C RID: 17436 RVA: 0x0064F9E3 File Offset: 0x0064DBE3
		public static void GenerateDungeonWaterCandle(int placeX, int placeY)
		{
			WorldGen.PlaceTile(placeX, placeY, 49, true, false, -1, 0);
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x0064F9F4 File Offset: 0x0064DBF4
		public static void GenerateDungeonPotionBottle(int placeX, int placeY)
		{
			WorldGen.PlaceTile(placeX, placeY, 13, true, false, -1, 0);
			if (Main.tile[placeX, placeY].type == 13)
			{
				if (WorldGen.genRand.Next(2) == 0)
				{
					Main.tile[placeX, placeY].frameX = 18;
					return;
				}
				Main.tile[placeX, placeY].frameX = 36;
			}
		}

		// Token: 0x0600441E RID: 17438 RVA: 0x0064FA58 File Offset: 0x0064DC58
		public static void GenerateDungeonPot(int placeX, int placeY)
		{
			int style = WorldGen.genRand.Next(10, 13);
			WorldGen.PlacePot(placeX, placeY, 28, style);
			WorldGen.SquareTileFrame(placeX, placeY, true);
		}

		// Token: 0x0600441F RID: 17439 RVA: 0x0064FA87 File Offset: 0x0064DC87
		public static void GenerateDungeonBook(int placeX, int placeY)
		{
			DungeonUtils.GenerateDungeonBook(placeX, placeY, WorldGen.genRand.Next(50) == 0);
		}

		// Token: 0x06004420 RID: 17440 RVA: 0x0064FAA0 File Offset: 0x0064DCA0
		public static void GenerateDungeonBook(int placeX, int placeY, bool waterbolt)
		{
			short frameX = 90;
			WorldGen.PlaceTile(placeX, placeY, 50, true, false, -1, 0);
			if (waterbolt && (double)placeY > (Main.worldSurface + Main.rockLayer) / 2.0 && Main.tile[placeY, placeY].type == 50)
			{
				Main.tile[placeX, placeY].frameX = frameX;
			}
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x0064FB04 File Offset: 0x0064DD04
		public static void GenerateBottomWedge(int placeX, int placeY, int pillarWidth, ushort pillarType, bool left = true, bool wall = false, bool actuated = false, bool crowningBottom = false, int? paint = -1)
		{
			if (crowningBottom)
			{
				pillarWidth += 2;
			}
			int num = 0;
			for (int i = 0; i <= pillarWidth; i++)
			{
				int placeX2 = placeX + i - pillarWidth / 2;
				int pillarHeight = left ? (i + 1) : (pillarWidth - (i - 1));
				DungeonUtils.GenerateTileStrip(false, out num, out num, placeX2, placeY, pillarHeight, pillarType, wall, actuated, paint, false, false, false);
			}
			for (int j = 0; j <= pillarWidth; j++)
			{
				int num2 = pillarWidth / 2;
				int num3 = left ? (j + 1) : (pillarWidth - (j - 1));
				Tile.SmoothSlope(placeX, placeY + num3, false, false);
			}
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x0064FB88 File Offset: 0x0064DD88
		private static void GenerateTileStrip(bool upwards, out int topY, out int bottomY, int placeX, int placeY, int pillarHeight, ushort pillarType, bool wall = false, bool actuated = false, int? paint = -1, bool smoothTop = false, bool smoothBottom = false, bool solidTop = false)
		{
			topY = placeY;
			bottomY = placeY;
			int num = pillarHeight;
			if (num == -1)
			{
				int num2 = 0;
				if (upwards)
				{
					while (num2 > -100 && WorldGen.InWorld(placeX, placeY + num2, 10) && !Main.tile[placeX, placeY + num2].active())
					{
						num2--;
					}
					num = -num2;
				}
				else
				{
					while (num2 < 100 && WorldGen.InWorld(placeX, placeY + num2, 10) && !Main.tile[placeX, placeY + num2].active())
					{
						num2++;
					}
					num = num2;
				}
			}
			if (num == 0)
			{
				return;
			}
			int num3 = -num + 1;
			int num4 = 0;
			if (!upwards)
			{
				num3 = 0;
				num4 = num - 1;
			}
			for (int i = num3; i <= num4; i++)
			{
				int num5 = placeY + i;
				if (WorldGen.InWorld(placeX, num5, 10))
				{
					Tile tile = Main.tile[placeX, num5];
					if (wall)
					{
						tile.wall = pillarType;
						if (paint != null && paint.Value >= 0)
						{
							tile.wallColor((byte)paint.Value);
						}
					}
					else
					{
						tile.ClearTile();
						tile.active(true);
						tile.type = pillarType;
						if (paint != null && paint.Value >= 0)
						{
							tile.color((byte)paint.Value);
						}
						if ((i == num3 && smoothTop) || (i == num4 && smoothBottom))
						{
							Tile.SmoothSlope(placeX, num5, false, false);
						}
						if ((!solidTop || i >= num3 + 2) && actuated)
						{
							tile.inActive(true);
						}
					}
					if (num5 < topY)
					{
						topY = num5;
					}
					if (num5 > bottomY)
					{
						bottomY = num5;
					}
				}
			}
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x0064FD18 File Offset: 0x0064DF18
		public static Point FirstSolid(bool ceiling, Point currentPoint, DungeonBounds bounds)
		{
			int num = Main.maxTilesX * 5;
			for (;;)
			{
				num--;
				if (num <= 0)
				{
					return currentPoint;
				}
				if (ceiling && WorldGen.SolidTileAllowTopSlope(currentPoint.X, currentPoint.Y))
				{
					break;
				}
				if (!ceiling && WorldGen.SolidTileAllowBottomSlope(currentPoint.X, currentPoint.Y))
				{
					return currentPoint;
				}
				if (ceiling)
				{
					currentPoint.Y--;
				}
				else
				{
					currentPoint.Y++;
				}
				if (currentPoint.Y <= 10 || currentPoint.Y >= Main.maxTilesY - 10 || (bounds != null && !bounds.Contains(currentPoint)))
				{
					return currentPoint;
				}
			}
			return currentPoint;
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x0064FDAC File Offset: 0x0064DFAC
		public static void GenerateHangingLeafCluster(DungeonData data, UnifiedRandom genRand, DungeonBounds bounds, Point startPoint, int growthLength, int branchDensity, int leafDensity, ushort leafType, ushort woodType, int? leafPaintColor = 0, int? woodPaintColor = 0, bool goDown = true, bool includeVines = true)
		{
			Point point = new Point(startPoint.X, startPoint.Y);
			int num = goDown ? 1 : -1;
			point = DungeonUtils.FirstSolid(goDown, point, bounds);
			Point point2 = point;
			Point? point3 = null;
			int num2 = growthLength;
			while (growthLength > 0)
			{
				int y = point.Y;
				float num3 = (float)growthLength / (float)num2;
				if (point3 == null && num3 > 0.65f)
				{
					point3 = new Point?(point);
				}
				int num4 = (int)Utils.Lerp(0.0, (double)((float)branchDensity), (double)num3);
				for (int i = -num4; i <= num4; i++)
				{
					int num5 = point.X + i;
					DungeonUtils.ChangeTileType(Main.tile[num5, y], woodType, false, woodPaintColor);
				}
				point.Y += num;
				growthLength--;
			}
			int num6 = genRand.Next(3);
			if (!goDown)
			{
				num6 *= -1;
			}
			if (point3 != null)
			{
				point = new Point(point3.Value.X, point3.Value.Y + num6);
			}
			else
			{
				point = new Point(point2.X, point2.Y + (int)((float)num2 * 0.65f) + num6);
			}
			int j = leafDensity * 2 + 3;
			int num7 = j;
			while (j > 0)
			{
				int y2 = point.Y;
				float percent = (float)j / (float)num7;
				int num8 = (int)Utils.WrappedLerp(1f, (float)leafDensity, percent);
				for (int k = -num8; k <= num8; k++)
				{
					int num9 = point.X + k;
					Tile tile = Main.tile[num9, y2];
					if (!tile.active())
					{
						DungeonUtils.ChangeTileType(tile, leafType, false, leafPaintColor);
					}
				}
				point.Y += num;
				j--;
			}
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x0064FF74 File Offset: 0x0064E174
		public static void GenerateDungeonTree(DungeonData data, int x, int y, int attachmentY, bool generateRoots = true)
		{
			if (!WorldGen.InWorld(x, y, 20))
			{
				return;
			}
			int num = y;
			while (Main.tile[x, num].active() || Main.tile[x, num].wall > 0 || Main.tile[x, num - 1].active() || Main.tile[x, num - 1].wall > 0 || Main.tile[x, num - 2].active() || Main.tile[x, num - 2].wall > 0 || Main.tile[x, num - 3].active() || Main.tile[x, num - 3].wall > 0 || Main.tile[x, num - 4].active() || Main.tile[x, num - 4].wall > 0)
			{
				num--;
				if (num < 50)
				{
					break;
				}
			}
			if (num > 50)
			{
				DungeonUtils.GrowDungeonTree(data, x, num, attachmentY, false, generateRoots);
			}
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x00650094 File Offset: 0x0064E294
		private static bool GrowDungeonTree(DungeonData data, int i, int j, int attachmentY, bool patch = false, bool generateRoots = true)
		{
			byte b = 28;
			byte b2 = 28;
			if (WorldGen.notTheBees)
			{
				b = 0;
				b2 = 0;
			}
			UnifiedRandom genRand = WorldGen.genRand;
			int num = 0;
			int[] array = new int[1000];
			int[] array2 = new int[1000];
			int[] array3 = new int[1000];
			int[] array4 = new int[1000];
			int num2 = 0;
			int[] array5 = new int[2000];
			int[] array6 = new int[2000];
			bool[] array7 = new bool[2000];
			int num3 = i - genRand.Next(2, 3);
			int num4 = i + genRand.Next(2, 3);
			if (genRand.Next(5) == 0)
			{
				if (genRand.Next(2) == 0)
				{
					num3--;
				}
				else
				{
					num4++;
				}
			}
			int num5 = num4 - num3;
			int num6 = num3;
			int num7 = num4;
			int num8 = num3;
			int num9 = num4;
			bool flag = true;
			int num10 = genRand.Next(-8, -4);
			int num11 = genRand.Next(2);
			int num12 = j;
			int num13 = genRand.Next(5, 15);
			Main.tileSolid[48] = false;
			while (flag)
			{
				num10++;
				if (num10 > num13)
				{
					num13 = genRand.Next(5, 15);
					num10 = 0;
					array2[num] = num12 + genRand.Next(5);
					if (genRand.Next(5) == 0)
					{
						if (num11 == 0)
						{
							num11 = 1;
						}
						else
						{
							num11 = 0;
						}
					}
					if (num11 == 0)
					{
						array3[num] = -1;
						array[num] = num3;
						array4[num] = num4 - num3;
						if (genRand.Next(2) == 0)
						{
							num3++;
						}
						num6++;
						num11 = 1;
					}
					else
					{
						array3[num] = 1;
						array[num] = num4;
						array4[num] = num4 - num3;
						if (genRand.Next(2) == 0)
						{
							num4--;
						}
						num7--;
						num11 = 0;
					}
					if (num6 == num7)
					{
						flag = false;
					}
					num++;
				}
				for (int k = num3; k <= num4; k++)
				{
					Main.tile[k, num12].type = 191;
					Main.tile[k, num12].active(true);
					Main.tile[k, num12].Clear(TileDataType.Slope);
					if (b != 0)
					{
						Main.tile[k, num12].color(b);
					}
				}
				num12--;
			}
			for (int l = 0; l < num - 1; l++)
			{
				int num14 = array[l] + array3[l];
				int num15 = array2[l];
				int m = (int)((double)array4[l] * (1.0 + (double)genRand.Next(20, 30) * 0.1));
				Main.tile[num14, num15 + 1].type = 191;
				Main.tile[num14, num15 + 1].active(true);
				Main.tile[num14, num15 + 1].Clear(TileDataType.Slope);
				if (b != 0)
				{
					Main.tile[num14, num15 + 1].color(b);
				}
				int num16 = genRand.Next(3, 5);
				while (m > 0)
				{
					m--;
					Main.tile[num14, num15].type = 191;
					Main.tile[num14, num15].active(true);
					Main.tile[num14, num15].Clear(TileDataType.Slope);
					if (b != 0)
					{
						Main.tile[num14, num15].color(b);
					}
					if (genRand.Next(10) == 0)
					{
						if (genRand.Next(2) == 0)
						{
							num15--;
						}
						else
						{
							num15++;
						}
					}
					else
					{
						num14 += array3[l];
					}
					if (num16 > 0)
					{
						num16--;
					}
					else if (genRand.Next(2) == 0)
					{
						num16 = genRand.Next(2, 5);
						if (genRand.Next(2) == 0)
						{
							Main.tile[num14, num15].type = 191;
							Main.tile[num14, num15].active(true);
							Main.tile[num14, num15].Clear(TileDataType.Slope);
							if (b != 0)
							{
								Main.tile[num14, num15].color(b);
							}
							Main.tile[num14, num15 - 1].type = 191;
							Main.tile[num14, num15 - 1].Clear(TileDataType.Slope);
							if (b != 0)
							{
								Main.tile[num14, num15 - 1].color(b);
							}
							array5[num2] = num14;
							array6[num2] = num15;
							num2++;
						}
						else
						{
							Main.tile[num14, num15].type = 191;
							Main.tile[num14, num15].active(true);
							Main.tile[num14, num15].Clear(TileDataType.Slope);
							if (b != 0)
							{
								Main.tile[num14, num15].color(b);
							}
							Main.tile[num14, num15 + 1].type = 191;
							Main.tile[num14, num15 + 1].active(true);
							Main.tile[num14, num15 + 1].Clear(TileDataType.Slope);
							if (b != 0)
							{
								Main.tile[num14, num15 + 1].color(b);
							}
							array5[num2] = num14;
							array6[num2] = num15;
							num2++;
						}
					}
					if (m == 0)
					{
						array5[num2] = num14;
						array6[num2] = num15;
						num2++;
					}
				}
			}
			int num17 = (num3 + num4) / 2;
			int num18 = num12;
			int n = genRand.Next(num5 * 3, num5 * 5);
			int num19 = 0;
			int num20 = 0;
			while (n > 0)
			{
				Main.tile[num17, num18].type = 191;
				Main.tile[num17, num18].active(true);
				Main.tile[num17, num18].Clear(TileDataType.Slope);
				if (b != 0)
				{
					Main.tile[num17, num18].color(b);
				}
				if (num19 > 0)
				{
					num19--;
				}
				if (num20 > 0)
				{
					num20--;
				}
				for (int num21 = -1; num21 < 2; num21++)
				{
					if (num21 != 0 && ((num21 < 0 && num19 == 0) || (num21 > 0 && num20 == 0)) && genRand.Next(2) == 0)
					{
						int num22 = num17;
						int num23 = num18;
						int num24 = genRand.Next(num5, num5 * 3);
						if (num21 < 0)
						{
							num19 = genRand.Next(3, 5);
						}
						if (num21 > 0)
						{
							num20 = genRand.Next(3, 5);
						}
						int num25 = 0;
						while (num24 > 0)
						{
							num24--;
							num22 += num21;
							Main.tile[num22, num23].type = 191;
							Main.tile[num22, num23].active(true);
							Main.tile[num22, num23].Clear(TileDataType.Slope);
							if (b != 0)
							{
								Main.tile[num22, num23].color(b);
							}
							if (num24 == 0)
							{
								array5[num2] = num22;
								array6[num2] = num23;
								array7[num2] = true;
								num2++;
							}
							if (genRand.Next(5) == 0)
							{
								if (genRand.Next(2) == 0)
								{
									num23--;
								}
								else
								{
									num23++;
								}
								Main.tile[num22, num23].type = 191;
								Main.tile[num22, num23].active(true);
								Main.tile[num22, num23].Clear(TileDataType.Slope);
								if (b != 0)
								{
									Main.tile[num22, num23].color(b);
								}
							}
							if (num25 > 0)
							{
								num25--;
							}
							else if (genRand.Next(3) == 0)
							{
								num25 = genRand.Next(2, 4);
								int num26 = num22;
								int num27 = num23;
								if (genRand.Next(2) == 0)
								{
									num27--;
								}
								else
								{
									num27++;
								}
								Main.tile[num26, num27].type = 191;
								Main.tile[num26, num27].active(true);
								Main.tile[num26, num27].Clear(TileDataType.Slope);
								if (b != 0)
								{
									Main.tile[num26, num27].color(b);
								}
								array5[num2] = num26;
								array6[num2] = num27;
								array7[num2] = true;
								num2++;
								array5[num2] = num26 + genRand.Next(-5, 6);
								array6[num2] = num27 + genRand.Next(-5, 6);
								array7[num2] = true;
								num2++;
							}
						}
					}
				}
				array5[num2] = num17;
				array6[num2] = num18;
				num2++;
				if (genRand.Next(4) == 0)
				{
					if (genRand.Next(2) == 0)
					{
						num17--;
					}
					else
					{
						num17++;
					}
					Main.tile[num17, num18].type = 191;
					Main.tile[num17, num18].active(true);
					Main.tile[num17, num18].Clear(TileDataType.Slope);
					if (b != 0)
					{
						Main.tile[num17, num18].color(b);
					}
				}
				num18--;
				n--;
			}
			if (generateRoots)
			{
				for (int num28 = num8; num28 <= num9; num28++)
				{
					int num29 = genRand.Next(1, 6);
					int num30 = j + 1;
					while (num29 > 0)
					{
						if (WorldGen.SolidTile(num28, num30, false))
						{
							num29--;
						}
						Main.tile[num28, num30].type = 191;
						Main.tile[num28, num30].active(true);
						Main.tile[num28, num30].Clear(TileDataType.Slope);
						num30++;
					}
					int num31 = num30;
					int num32 = genRand.Next(2, num5 + 1);
					for (int num33 = 0; num33 < num32; num33++)
					{
						num30 = num31;
						int num34 = (num8 + num9) / 2;
						int num35 = 1;
						int num36;
						if (num28 < num34)
						{
							num36 = -1;
						}
						else
						{
							num36 = 1;
						}
						if (num28 == num34 || (num5 > 6 && (num28 == num34 - 1 || num28 == num34 + 1)))
						{
							num36 = 0;
						}
						int num37 = num36;
						int num38 = num28;
						num29 = genRand.Next((int)((double)num5 * 3.5), num5 * 6);
						while (num29 > 0)
						{
							num29--;
							num38 += num36;
							if (Main.tile[num38, num30].wall != 244)
							{
								Main.tile[num38, num30].type = 191;
								Main.tile[num38, num30].active(true);
								Main.tile[num38, num30].Clear(TileDataType.Slope);
							}
							num30 += num35;
							if (Main.tile[num38, num30].wall != 244)
							{
								Main.tile[num38, num30].type = 191;
								Main.tile[num38, num30].active(true);
								Main.tile[num38, num30].Clear(TileDataType.Slope);
							}
							if (!Main.tile[num38, num30 + 1].active())
							{
								num36 = 0;
								num35 = 1;
							}
							if (genRand.Next(3) == 0)
							{
								if (num37 < 0)
								{
									if (num36 == 0)
									{
										num36 = -1;
									}
									else
									{
										num36 = 0;
									}
								}
								else if (num37 > 0)
								{
									if (num36 == 0)
									{
										num36 = 1;
									}
									else
									{
										num36 = 0;
									}
								}
								else
								{
									num36 = genRand.Next(-1, 2);
								}
							}
							if (genRand.Next(3) == 0)
							{
								if (num35 == 0)
								{
									num35 = 1;
								}
								else
								{
									num35 = 0;
								}
							}
						}
					}
				}
			}
			if (!WorldGen.remixWorldGen)
			{
				for (int num39 = 0; num39 < num2; num39++)
				{
					int num40 = genRand.Next(5, 8);
					num40 = (int)((double)num40 * (1.0 + (double)num5 * 0.05));
					if (array7[num39])
					{
						num40 = genRand.Next(6, 12) + num5;
					}
					int num41 = array5[num39] - num40 * 2;
					int num42 = array5[num39] + num40 * 2;
					int num43 = array6[num39] - num40 * 2;
					int num44 = array6[num39] + num40 * 2;
					double num45 = 2.0 - (double)genRand.Next(5) * 0.1;
					for (int num46 = num41; num46 <= num42; num46++)
					{
						for (int num47 = num43; num47 <= num44; num47++)
						{
							if (Main.tile[num46, num47].type != 191)
							{
								if (array7[num39])
								{
									if ((new Vector2D((double)array5[num39], (double)array6[num39]) - new Vector2D((double)num46, (double)num47)).Length() < (double)num40 * 0.9)
									{
										Main.tile[num46, num47].type = 192;
										Main.tile[num46, num47].active(true);
										Main.tile[num46, num47].Clear(TileDataType.Slope);
										if (b2 != 0)
										{
											Main.tile[num46, num47].color(b2);
										}
									}
								}
								else if ((double)Math.Abs(array5[num39] - num46) + (double)Math.Abs(array6[num39] - num47) * num45 < (double)num40)
								{
									Main.tile[num46, num47].type = 192;
									Main.tile[num46, num47].active(true);
									Main.tile[num46, num47].Clear(TileDataType.Slope);
									if (b2 != 0)
									{
										Main.tile[num46, num47].color(b2);
									}
								}
							}
						}
					}
				}
			}
			DungeonUtils.GrowDungeonTree_MakePassage(data, j, attachmentY, num5, ref num8, ref num9, patch);
			Main.tileSolid[48] = true;
			return true;
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x00650E38 File Offset: 0x0064F038
		private static void GrowDungeonTree_MakePassage(DungeonData data, int j, int attachmentY, int width, ref int minimumLeft, ref int minimumRight, bool noSecretRoom = false)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			int num = minimumLeft;
			int num2 = minimumRight;
			int num3 = (minimumLeft + minimumRight) / 2;
			int num4 = 5;
			int num5 = j - 6;
			int num6 = 0;
			bool flag = true;
			genRand.Next(5, 16);
			PlacementDetails placementDetails = ItemID.Sets.DerivedPlacementDetails[data.platformItemType];
			int tileType = placementDetails.tileType;
			short tileStyle = placementDetails.tileStyle;
			for (;;)
			{
				num5++;
				if (num5 > attachmentY)
				{
					break;
				}
				int num7 = (minimumLeft + minimumRight) / 2;
				int num8 = 1;
				if (num5 > j && width <= 4)
				{
					num8++;
				}
				for (int i = minimumLeft - num8; i <= minimumRight + num8; i++)
				{
					if (i > num7 - 2 && i <= num7 + 1)
					{
						if (num5 > j - 4)
						{
							if (Main.tile[i, num5].type != 19 && Main.tile[i, num5].type != 15 && Main.tile[i, num5].type != 304 && Main.tile[i, num5].type != 21 && Main.tile[i, num5].type != 10 && Main.tile[i, num5 - 1].type != 15 && Main.tile[i, num5 - 1].type != 304 && Main.tile[i, num5 - 1].type != 21 && Main.tile[i, num5 - 1].type != 10 && Main.tile[i, num5 + 1].type != 10)
							{
								Main.tile[i, num5].ClearTileAndPaint();
							}
							if (!DungeonUtils.IsConsideredDungeonWall((int)Main.tile[i, num5].wall, false))
							{
								Main.tile[i, num5].wall = 244;
							}
							if (!DungeonUtils.IsConsideredDungeonWall((int)Main.tile[i - 1, num5].wall, false) && (Main.tile[i - 1, num5].wall > 0 || (double)num5 >= Main.worldSurface))
							{
								Main.tile[i - 1, num5].wall = 244;
							}
							if (!DungeonUtils.IsConsideredDungeonWall((int)Main.tile[i + 1, num5].wall, false) && (Main.tile[i + 1, num5].wall > 0 || (double)num5 >= Main.worldSurface))
							{
								Main.tile[i + 1, num5].wall = 244;
							}
							if (num5 == j && i > num7 - 2 && i <= num7 + 1)
							{
								Main.tile[i, num5 + 1].ClearTileAndPaint();
								WorldGen.PlaceTile(i, num5 + 1, 19, true, false, -1, 23);
							}
						}
					}
					else
					{
						if (Main.tile[i, num5].type != 15 && Main.tile[i, num5].type != 304 && Main.tile[i, num5].type != 21 && Main.tile[i, num5].type != 10 && Main.tile[i - 1, num5].type != 10 && Main.tile[i + 1, num5].type != 10)
						{
							if (!DungeonUtils.IsConsideredDungeonWall((int)Main.tile[i, num5].wall, false))
							{
								Main.tile[i, num5].type = 191;
								Main.tile[i, num5].active(true);
								Main.tile[i, num5].Clear(TileDataType.Slope);
							}
							if (Main.tile[i - 1, num5].type == 40)
							{
								Main.tile[i - 1, num5].type = 0;
							}
							if (Main.tile[i + 1, num5].type == 40)
							{
								Main.tile[i + 1, num5].type = 0;
							}
						}
						if (num5 <= j && num5 > j - 4 && i > minimumLeft - num8 && i <= minimumRight + num8 - 1)
						{
							Main.tile[i, num5].wall = 244;
						}
					}
					if (!WorldGen.isGeneratingOrLoadingWorld)
					{
						WorldGen.SquareTileFrame(i, num5, true);
						WorldGen.SquareWallFrame(i, num5, true);
					}
				}
				num6++;
				if (num6 >= 6)
				{
					num6 = 0;
					int num9 = genRand.Next(3);
					if (num9 == 0)
					{
						num9 = -1;
					}
					if (flag)
					{
						num9 = 2;
					}
					if (num9 == -1 && Main.tile[minimumLeft - num4, num5].wall == 244)
					{
						num9 = 1;
					}
					else if (num9 == 1 && Main.tile[minimumRight + num4, num5].wall == 244)
					{
						num9 = -1;
					}
					if (num9 == 2)
					{
						flag = false;
						ushort type = 19;
						int style = 23;
						bool flag2 = false;
						if (DungeonUtils.IsConsideredDungeonWall((int)Main.tile[minimumLeft, num5 + 1].wall, false) || DungeonUtils.IsConsideredDungeonWall((int)Main.tile[minimumLeft + 1, num5 + 1].wall, false) || DungeonUtils.IsConsideredDungeonWall((int)Main.tile[minimumLeft + 2, num5 + 1].wall, false))
						{
							flag2 = true;
							type = (ushort)tileType;
							style = (int)tileStyle;
						}
						if (WorldGen.SolidTile(minimumLeft - 1, num5 + 1, false) || WorldGen.SolidTile(minimumRight + 1, num5 + 1, false) || !flag2)
						{
							for (int k = minimumLeft; k <= minimumRight; k++)
							{
								if (k > num7 - 2 && k <= num7 + 1)
								{
									Main.tile[k, num5 + 1].ClearTileAndPaint();
									WorldGen.PlaceTile(k, num5 + 1, (int)type, true, false, -1, style);
								}
							}
						}
					}
					else
					{
						minimumLeft += num9;
						minimumRight += num9;
					}
				}
			}
			minimumLeft = num;
			minimumRight = num2;
			for (int l = minimumLeft; l <= minimumRight; l++)
			{
				for (int m = j - 3; m <= j; m++)
				{
					Tile tile = Main.tile[l, m];
					tile.ClearTileAndPaint();
					if (!DungeonUtils.IsConsideredDungeonWall((int)tile.wall, false) && !DungeonUtils.IsConsideredDungeonWallGlass((int)tile.wall, false))
					{
						tile.wall = 244;
					}
				}
			}
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x006514F4 File Offset: 0x0064F6F4
		public static void GenerateDungeonStairs(DungeonData data, int i, int j, int direction, DungeonGenerationStyleData styleData, int depth = 100)
		{
			if (!WorldGen.InWorld(i, j, 20))
			{
				return;
			}
			ushort brickTileType = styleData.BrickTileType;
			ushort brickWallType = styleData.BrickWallType;
			byte? tilePaintColor = styleData.TilePaintColor;
			byte? wallPaintColor = styleData.WallPaintColor;
			int num = depth;
			int num2 = depth;
			int num3 = (direction == 1) ? 1 : -1;
			int num4 = 0;
			int num5 = i;
			while ((direction == 1) ? (num5 < i + num2) : (num5 > i - num2))
			{
				num4++;
				for (int k = j + num4; k < j + num; k++)
				{
					if (WorldGen.InWorld(num5, k, 10) && !DungeonUtils.GenerateDungeonStairs_CanPlaceTile(num5, k + 5) && num > k)
					{
						num = k;
						break;
					}
				}
				num5 += num3;
			}
			num2 = num;
			depth = num;
			num4 = 0;
			int num6 = i;
			while ((direction == 1) ? (num6 < i + num2) : (num6 > i - num2))
			{
				num4++;
				for (int l = j + num4; l < j + depth; l++)
				{
					if (WorldGen.InWorld(num6, l, 10) && l < DungeonCrawler.CurrentDungeonData.genVars.outerPotentialDungeonBounds.Top - 5)
					{
						Tile tile = Main.tile[num6, l];
						tile.liquid = 0;
						Main.tile[num6, l - 1].liquid = 0;
						Main.tile[num6, l - 2].liquid = 0;
						Main.tile[num6, l - 3].liquid = 0;
						if (DungeonUtils.GenerateDungeonStairs_CanPlaceTile(num6, l))
						{
							bool flag = data.genVars.dungeonStyle.WallIsInStyle((int)tile.wall, false, false);
							if (!flag)
							{
								using (List<DungeonGenerationStyleData>.Enumerator enumerator = data.genVars.dungeonGenerationStyles.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										if (enumerator.Current.WallIsInStyle((int)tile.wall, false, false))
										{
											flag = true;
											break;
										}
									}
								}
							}
							if (flag)
							{
								if (tile.active())
								{
									tile.active(true);
									tile.type = brickTileType;
									tile.Clear(TileDataType.Slope);
									if (tilePaintColor != null)
									{
										tile.color(tilePaintColor.Value);
									}
								}
								tile.wall = brickWallType;
								if (wallPaintColor != null)
								{
									tile.wallColor(wallPaintColor.Value);
								}
							}
							else
							{
								tile.active(true);
								tile.type = brickTileType;
								tile.Clear(TileDataType.Slope);
								if (tilePaintColor != null)
								{
									tile.color(tilePaintColor.Value);
								}
								if (l != j + num4)
								{
									tile.wall = brickWallType;
									if (wallPaintColor != null)
									{
										tile.wallColor(wallPaintColor.Value);
									}
								}
							}
						}
					}
				}
				num6 += num3;
			}
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x006517C8 File Offset: 0x0064F9C8
		private static bool GenerateDungeonStairs_CanPlaceTile(int x, int y)
		{
			if (y >= DungeonCrawler.CurrentDungeonData.genVars.outerPotentialDungeonBounds.Top - 5)
			{
				return false;
			}
			Tile tile = Main.tile[x, y];
			if (tile.active())
			{
				if (!WorldGen.CanKillTile(x, y))
				{
					return false;
				}
				if (tile.type >= 0 && Main.tileFrameImportant[(int)tile.type])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x0065182C File Offset: 0x0064FA2C
		public static void GenerateFloatingRocksInArea(DungeonData data, DungeonGenerationStyleData styleData, DungeonBounds bounds, ushort tileType, bool includePlatform = true, int? paint = -1)
		{
			DungeonUtils.GenerateFloatingRocksInArea(data, styleData, bounds.Left, bounds.Top, bounds.Width, bounds.Height, tileType, includePlatform, paint);
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x00651860 File Offset: 0x0064FA60
		public static void GenerateFloatingRocksInArea(DungeonData data, DungeonGenerationStyleData styleData, int x, int y, int width, int height, ushort tileType, bool includePlatform = true, int? paint = -1)
		{
			int platformStyle = -1;
			if (includePlatform)
			{
				UnifiedRandom genRand = WorldGen.genRand;
				platformStyle = styleData.GetPlatformStyle(genRand);
			}
			DungeonUtils.GenerateFloatingRocksInArea(data, x, y, width, height, tileType, includePlatform, platformStyle, paint, 7);
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x00651898 File Offset: 0x0064FA98
		public static void GenerateFloatingRocksInArea(DungeonData data, DungeonBounds bounds, ushort tileType, bool includePlatform = true, int platformStyle = -1, int? paint = -1, int platformDistance = 7)
		{
			DungeonUtils.GenerateFloatingRocksInArea(data, bounds.Left, bounds.Top, bounds.Width, bounds.Height, tileType, includePlatform, platformStyle, paint, platformDistance);
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x006518CC File Offset: 0x0064FACC
		public static void GenerateFloatingRocksInArea(DungeonData data, int x, int y, int width, int height, ushort tileType, bool includePlatform = true, int platformStyle = -1, int? paint = -1, int platformDistance = 7)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			int num = Math.Max(2, (width + height) / 2 / platformDistance);
			int i = 0;
			int num2 = 100;
			int num3 = x + width / 2;
			int num4 = 8;
			bool flag = true;
			Func<DungeonData, int, int, bool> <>9__0;
			while (i < num)
			{
				num2--;
				if (num2 <= 0)
				{
					break;
				}
				int width2 = 4 + genRand.Next(3);
				int num5 = x;
				int y2 = y;
				if (i % 2 == 0)
				{
					int num6 = width / 2;
					if (flag)
					{
						num5 = x + num4 + genRand.Next(Math.Max(1, num6 - num4));
					}
					else
					{
						num5 = x + num4 + num6 + genRand.Next(Math.Max(1, num6 - num4 * 2));
					}
					flag = !flag;
				}
				else
				{
					num5 = x + num4 + genRand.Next(width - num4 * 2);
				}
				y2 = y + num4 + (int)((float)(height - num4 * 2) * ((float)i / (float)num));
				DungeonUtils.GenerateRockPlatform(genRand, num5, y2, width2, tileType, paint);
				if (includePlatform)
				{
					int x2 = (num5 < num3) ? (num5 - 5) : (num5 + 5);
					int num7 = (num5 < num3) ? (num5 - x) : (x + width - num5);
					DungeonPlatformData dungeonPlatformData = default(DungeonPlatformData);
					dungeonPlatformData.Position = new Point(x2, y2);
					dungeonPlatformData.InAHallway = false;
					dungeonPlatformData.OverrideHeightFluff = new int?(0);
					dungeonPlatformData.ForcePlacement = true;
					dungeonPlatformData.OverrideMaxLengthAllowed = 5 + num7;
					Func<DungeonData, int, int, bool> canPlaceHereCallback;
					if ((canPlaceHereCallback = <>9__0) == null)
					{
						canPlaceHereCallback = (<>9__0 = ((DungeonData dungeonData, int platformX, int platformY) => platformX >= x && platformX <= x + width && platformY >= y && platformY <= y + height));
					}
					dungeonPlatformData.canPlaceHereCallback = canPlaceHereCallback;
					DungeonPlatformData item = dungeonPlatformData;
					if (platformStyle > -1)
					{
						item.OverrideStyle = new int?(platformStyle);
					}
					data.dungeonPlatformData.Add(item);
				}
				i++;
			}
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x00651AE4 File Offset: 0x0064FCE4
		public static void GenerateRockPlatform(UnifiedRandom genRand, int x, int y, int width, ushort tileType, int? paint = -1)
		{
			int num = width / 2;
			int num2 = Math.Max(2, num + genRand.Next(2));
			for (int i = 0; i < width; i++)
			{
				int num3 = x + i - num;
				int num4 = num2;
				if (i == 0 || i == width - 1)
				{
					num4 = Math.Max(1, num4 / 2);
				}
				else if (i == 1 || i == width - 2)
				{
					num4 = Math.Max(2, (int)((float)num4 * 0.66f));
				}
				for (int j = 0; j < num4; j++)
				{
					int num5 = y + j;
					DungeonUtils.ChangeTileType(Main.tile[num3, num5], tileType, false, paint);
				}
			}
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x00651B7C File Offset: 0x0064FD7C
		public static void GenerateSpeleothemsInArea(DungeonData data, DungeonGenerationStyleData styleData, DungeonBounds bounds, int maxSpeleothems, ushort tileType, int? paint = -1, int speleothemWidth = -1, int speleothemHeight = -1)
		{
			DungeonUtils.GenerateSpeleothemsInArea(data, styleData, bounds.Left, bounds.Top, bounds.Width, bounds.Height, maxSpeleothems, tileType, paint, -1, -1);
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x00651BB0 File Offset: 0x0064FDB0
		public static void GenerateSpeleothemsInArea(DungeonData data, DungeonGenerationStyleData styleData, int x, int y, int width, int height, int maxSpeleothems, ushort tileType, int? paint = -1, int speleothemWidth = -1, int speleothemHeight = -1)
		{
			DungeonUtils.GenerateSpeleothemsInArea(data, x, y, width, height, maxSpeleothems, tileType, paint, -1, -1);
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x00651BD4 File Offset: 0x0064FDD4
		public static void GenerateSpeleothemsInArea(DungeonData data, int x, int y, int width, int height, int maxSpeleothems, ushort tileType, int? paint = -1, int speleothemWidth = -1, int speleothemHeight = -1)
		{
			UnifiedRandom genRand = WorldGen.genRand;
			int i = 1;
			int num = maxSpeleothems - 1;
			int num2 = 100;
			int num3 = width / 2;
			int num4 = y + height;
			int num5 = y + height / 2;
			int num6 = genRand.Next(2);
			if (speleothemWidth <= -1)
			{
				speleothemWidth = (int)Math.Max(5f, (float)width / (float)num);
			}
			if (speleothemHeight <= -1)
			{
				speleothemHeight = height / 4;
			}
			while (i < num)
			{
				num2--;
				if (num2 <= 0)
				{
					break;
				}
				int width2 = speleothemWidth + genRand.Next(3);
				int num7 = x + (int)((float)width * ((float)i / (float)(num - 1)));
				int num8 = num5;
				int num9 = num7;
				int num10 = num8;
				bool flag = (i + num6) % 2 == 0;
				if (genRand.Next(3) == 0)
				{
					flag = !flag;
				}
				if (flag)
				{
					Tile tile = Main.tile[num7, num8];
					int num11 = Math.Max((int)((float)width * 1.5f), (int)((float)height * 1.5f));
					while (!tile.active())
					{
						if (num8 >= num4)
						{
							break;
						}
						num11--;
						if (num11 <= 0)
						{
							break;
						}
						num8++;
						tile = Main.tile[num7, num8];
					}
				}
				else
				{
					Tile tile2 = Main.tile[num7, num8];
					int num12 = Math.Max((int)((float)width * 1.5f), (int)((float)height * 1.5f));
					while (!tile2.active() && num8 > y)
					{
						num12--;
						if (num12 <= 0)
						{
							break;
						}
						num8--;
						tile2 = Main.tile[num7, num8];
					}
				}
				bool flag2 = true;
				if (flag2 && Math.Abs(num5 - num8) < 10)
				{
					flag2 = false;
				}
				if (flag2)
				{
					DungeonUtils.GenerateSpeleothem(data, genRand, num7, num8, width2, speleothemHeight + genRand.Next(3), tileType, paint);
				}
				if (genRand.Next(3) == 0)
				{
					width2 = speleothemWidth + genRand.Next(3);
					num7 = num9;
					num8 = num10;
					if (!flag)
					{
						Tile tile3 = Main.tile[num7, num8];
						int num13 = Math.Max((int)((float)width * 1.5f), (int)((float)height * 1.5f));
						while (!tile3.active())
						{
							if (num8 >= num4)
							{
								break;
							}
							num13--;
							if (num13 <= 0)
							{
								break;
							}
							num8++;
							tile3 = Main.tile[num7, num8];
						}
					}
					else
					{
						Tile tile4 = Main.tile[num7, num8];
						int num14 = Math.Max((int)((float)width * 1.5f), (int)((float)height * 1.5f));
						while (!tile4.active() && num8 > y)
						{
							num14--;
							if (num14 <= 0)
							{
								break;
							}
							num8--;
							tile4 = Main.tile[num7, num8];
						}
					}
					flag2 = true;
					if (flag2 && Math.Abs(num5 - num8) < 10)
					{
						flag2 = false;
					}
					if (flag2)
					{
						DungeonUtils.GenerateSpeleothem(data, genRand, num7, num8, width2, speleothemHeight + genRand.Next(3), tileType, paint);
					}
				}
				i++;
			}
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x00651EA4 File Offset: 0x006500A4
		public static void GenerateSpeleothem(DungeonData data, UnifiedRandom genRand, int x, int y, int width, int height = -1, ushort tileType = 1, int? paint = -1)
		{
			if (width % 2 == 1)
			{
				width++;
			}
			int num = width / 2;
			if (height <= -1)
			{
				height = width * 2 + genRand.Next(2);
			}
			int num2 = height / 2;
			y -= num2;
			if (!Main.tile[x, y].active())
			{
				y++;
			}
			for (int i = 0; i < data.dungeonDoorData.Count; i++)
			{
				if (data.dungeonDoorData[i].Position.ToVector2().Distance(new Vector2((float)x, (float)y)) <= 5f)
				{
					return;
				}
			}
			for (int j = 0; j <= width; j++)
			{
				int num3 = x + j - num;
				int num4 = (int)Utils.WrappedLerp(1f, (float)height, (float)j / (float)width);
				if (genRand.Next(2) == 0)
				{
					num4 += 2;
				}
				int num5 = (height - num4) / 2;
				for (int k = 0; k < num4; k++)
				{
					int num6 = y + k + num5;
					DungeonUtils.ChangeTileType(Main.tile[num3, num6], tileType, false, paint);
				}
			}
		}

		// Token: 0x06004433 RID: 17459 RVA: 0x00651FB0 File Offset: 0x006501B0
		public static void ChangeTileType(Tile tile, ushort tileType, bool resetTile, int? paint = -1)
		{
			if (resetTile)
			{
				tile.ClearEverything();
			}
			tile.active(true);
			tile.Clear(TileDataType.Slope);
			tile.type = tileType;
			if (paint != null && paint.Value >= 0)
			{
				tile.color((byte)paint.Value);
			}
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x00652000 File Offset: 0x00650200
		public static void ChangeWallType(Tile tile, ushort wallType, bool resetTile, int? paint = -1)
		{
			if (resetTile)
			{
				tile.ClearEverything();
			}
			tile.wall = wallType;
			if (paint != null && paint.Value >= 0)
			{
				tile.wallColor((byte)paint.Value);
			}
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x00652033 File Offset: 0x00650233
		public static int GetDualDungeonBrickSupportCutoffY(DungeonData data)
		{
			if (SpecialSeedFeatures.DungeonEntranceIsUnderground)
			{
				return data.genVars.outerPotentialDungeonBounds.Top - 5;
			}
			return data.genVars.outerPotentialDungeonBounds.Top - 10;
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x00652062 File Offset: 0x00650262
		public static void UpdateDungeonProgress(GenerationProgress progress, float percentile, string debugString, bool noFormatting = false)
		{
			Main.statusText = debugString;
			if (progress == null)
			{
				return;
			}
			if (noFormatting)
			{
				progress.MessageNoFormatting = debugString;
			}
			else
			{
				progress.Message = debugString;
			}
			progress.Set((double)percentile);
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x0065208C File Offset: 0x0065028C
		public static Point SetOldManSpawnAndSpawnOldManIfDefaultDungeon(int x, int y, bool generating = false)
		{
			Point point = new Point(x, y);
			if (GenVars.CurrentDungeon == 0)
			{
				Main.dungeonX = point.X;
				Main.dungeonY = point.Y;
				if (generating)
				{
					int num = NPC.NewNPC(new EntitySource_WorldGen(), Main.dungeonX * 16 + 8, Main.dungeonY * 16, 37, 0, 0f, 0f, 0f, 0f, 255);
					Main.npc[num].homeless = false;
					Main.npc[num].homeTileX = Main.dungeonX;
					Main.npc[num].homeTileY = Main.dungeonY;
					if (Main.onlyShimmerOceanWorldsGeneration)
					{
						Main.npc[num].GivenName = "Old Man James";
					}
				}
			}
			return point;
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x0065214C File Offset: 0x0065034C
		public static bool IsPointOfProtectionType(int i2, int j2, List<DungeonRoom> roomsInArea, ProtectionType protectionToCheck)
		{
			ProtectionType highestProtectionTypeFromPoint = DungeonUtils.GetHighestProtectionTypeFromPoint(i2, j2, roomsInArea);
			switch (protectionToCheck)
			{
			default:
				return highestProtectionTypeFromPoint == protectionToCheck;
			case ProtectionType.Tiles:
			case ProtectionType.Walls:
				return highestProtectionTypeFromPoint == protectionToCheck || highestProtectionTypeFromPoint == ProtectionType.TilesAndWalls;
			case ProtectionType.TilesAndWalls:
				return highestProtectionTypeFromPoint == protectionToCheck || highestProtectionTypeFromPoint == ProtectionType.Tiles || highestProtectionTypeFromPoint == ProtectionType.Walls;
			}
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x00652198 File Offset: 0x00650398
		public static ProtectionType GetHighestProtectionTypeFromPoint(int i2, int j2, List<DungeonRoom> roomsInArea)
		{
			ProtectionType protectionType = ProtectionType.None;
			for (int k = 0; k < roomsInArea.Count; k++)
			{
				switch (roomsInArea[k].GetProtectionTypeFromPoint(i2, j2))
				{
				case ProtectionType.Tiles:
					if (protectionType == ProtectionType.Walls)
					{
						protectionType = ProtectionType.TilesAndWalls;
					}
					else
					{
						protectionType = ProtectionType.Tiles;
					}
					break;
				case ProtectionType.Walls:
					if (protectionType == ProtectionType.Tiles)
					{
						protectionType = ProtectionType.TilesAndWalls;
					}
					else
					{
						protectionType = ProtectionType.Walls;
					}
					break;
				case ProtectionType.TilesAndWalls:
					protectionType = ProtectionType.TilesAndWalls;
					break;
				}
				if (protectionType == ProtectionType.TilesAndWalls)
				{
					break;
				}
			}
			return protectionType;
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x006521FE File Offset: 0x006503FE
		public static DungeonRoom GetClosestRoomTo(List<DungeonRoom> roomsToCheck, Point point, DungeonRoomSearchSettings settings)
		{
			return DungeonUtils.GetClosestRoomTo(roomsToCheck, point.X, point.Y, settings);
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x00652214 File Offset: 0x00650414
		public static DungeonRoom GetClosestRoomTo(List<DungeonRoom> roomsToCheck, int x, int y, DungeonRoomSearchSettings settings)
		{
			Vector2 value = new Vector2((float)x, (float)y);
			DungeonRoom result = null;
			float num = 999999f;
			for (int i = 0; i < roomsToCheck.Count; i++)
			{
				DungeonRoom dungeonRoom = roomsToCheck[i];
				if (DungeonUtils.RoomCanBeChosen(dungeonRoom, settings))
				{
					if (dungeonRoom.OuterBounds.ContainsWithFluff(x, y, settings.Fluff))
					{
						return dungeonRoom;
					}
					float num2 = Vector2.Distance(value, dungeonRoom.Center.ToVector2());
					if (num2 < num)
					{
						result = dungeonRoom;
						num = num2;
					}
				}
			}
			return result;
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x00652294 File Offset: 0x00650494
		public static List<DungeonRoom> GetAllRoomsNearSpot(List<DungeonRoom> roomsToCheck, int x, int y, DungeonRoomSearchSettings settings)
		{
			List<DungeonRoom> list = new List<DungeonRoom>();
			for (int i = 0; i < roomsToCheck.Count; i++)
			{
				DungeonRoom dungeonRoom = roomsToCheck[i];
				if (DungeonUtils.RoomCanBeChosen(dungeonRoom, settings) && dungeonRoom.OuterBounds.ContainsWithFluff(x, y, settings.Fluff))
				{
					list.Add(dungeonRoom);
				}
			}
			return list;
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x006522E8 File Offset: 0x006504E8
		public static List<DungeonRoom> GetAllRoomsInSpots(List<DungeonRoom> roomsToCheck, Vector2D startPos, Vector2D endPos, DungeonRoomSearchSettings settings)
		{
			Point point = startPos.ToPoint();
			Point point2 = ((endPos - startPos) / 2.0).ToPoint();
			Point point3 = endPos.ToPoint();
			List<DungeonRoom> list = new List<DungeonRoom>();
			for (int i = 0; i < roomsToCheck.Count; i++)
			{
				DungeonRoom dungeonRoom = roomsToCheck[i];
				if (DungeonUtils.RoomCanBeChosen(dungeonRoom, settings) && (dungeonRoom.OuterBounds.ContainsWithFluff(point, settings.Fluff) || dungeonRoom.OuterBounds.ContainsWithFluff(point2, settings.Fluff) || dungeonRoom.OuterBounds.ContainsWithFluff(point3, settings.Fluff)))
				{
					list.Add(dungeonRoom);
				}
			}
			return list;
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x00652398 File Offset: 0x00650598
		public static bool RoomCanBeChosen(DungeonRoom room, DungeonRoomSearchSettings settings)
		{
			if (room == null)
			{
				return false;
			}
			if (settings.ProgressionStage != null)
			{
				int progressionStage = room.settings.ProgressionStage;
				int value = settings.ProgressionStage.Value;
				switch (settings.ProgressionStageCheck)
				{
				case ProgressionStageCheck.Equals:
					if (progressionStage != value)
					{
						return false;
					}
					break;
				case ProgressionStageCheck.GreaterThenOrEqualTo:
					if (progressionStage < value)
					{
						return false;
					}
					break;
				case ProgressionStageCheck.LesserThenOrEqualTo:
					if (progressionStage > value)
					{
						return false;
					}
					break;
				}
			}
			DungeonRoom excludedRoom = settings.ExcludedRoom;
			if (excludedRoom != null)
			{
				if (excludedRoom == room)
				{
					return false;
				}
				if (settings.MaximumDistance != null && room.Center.ToVector2().Distance(excludedRoom.Center.ToVector2()) >= (float)settings.MaximumDistance.Value)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x0065244C File Offset: 0x0065064C
		public static bool IsConsideredDungeonTile(int tileType, bool allDungeons = false)
		{
			if (tileType > 0 && Main.tileDungeon[tileType])
			{
				return true;
			}
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					if (GenVars.dungeonGenVars[i].isDungeonTile[tileType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isDungeonTile[tileType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x006524AC File Offset: 0x006506AC
		public static bool IsConsideredCrackedDungeonTile(int tileType, bool allDungeons = false)
		{
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					if (GenVars.dungeonGenVars[i].isCrackedBrick[tileType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isCrackedBrick[tileType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004441 RID: 17473 RVA: 0x006524FC File Offset: 0x006506FC
		public static bool IsConsideredPitTrapTile(int tileType, bool allDungeons = false)
		{
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					if (GenVars.dungeonGenVars[i].isPitTrapTile[tileType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isPitTrapTile[tileType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004442 RID: 17474 RVA: 0x0065254C File Offset: 0x0065074C
		public static bool IsConsideredAnyDungeonWall(int wallType, bool allDungeons = false)
		{
			if (wallType > 0 && Main.wallDungeon[wallType])
			{
				return true;
			}
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					DungeonGenVars dungeonGenVars = GenVars.dungeonGenVars[i];
					if (dungeonGenVars.isDungeonWall[wallType] || dungeonGenVars.isDungeonWallEdge[wallType] || dungeonGenVars.isDungeonWallGlass[wallType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isDungeonWall[wallType] || GenVars.CurrentDungeonGenVars.isDungeonWallEdge[wallType] || GenVars.CurrentDungeonGenVars.isDungeonWallGlass[wallType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x006525DC File Offset: 0x006507DC
		public static bool IsConsideredDungeonWall(int wallType, bool allDungeons = false)
		{
			if (wallType > 0 && Main.wallDungeon[wallType])
			{
				return true;
			}
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					if (GenVars.dungeonGenVars[i].isDungeonWall[wallType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isDungeonWall[wallType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x0065263C File Offset: 0x0065083C
		public static bool IsConsideredDungeonWallEdge(int wallType, bool allDungeons = false)
		{
			if (wallType > 0 && Main.wallDungeon[wallType])
			{
				return true;
			}
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					if (GenVars.dungeonGenVars[i].isDungeonWallEdge[wallType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isDungeonWallEdge[wallType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x0065269C File Offset: 0x0065089C
		public static bool IsConsideredDungeonWallGlass(int wallType, bool allDungeons = false)
		{
			if (allDungeons)
			{
				for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
				{
					if (GenVars.dungeonGenVars[i].isDungeonWallGlass[wallType])
					{
						return true;
					}
				}
			}
			else if (GenVars.CurrentDungeonGenVars.isDungeonWallGlass[wallType])
			{
				return true;
			}
			return false;
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x006526EC File Offset: 0x006508EC
		public static bool IsHigherOrEqualTieredDungeonTile(DungeonData data, int currentTileType, int newTileType, int currentStyleID, int newStyleID, bool includeCracked = false, bool includeExtras = false)
		{
			double tierForDungeonTile = DungeonUtils.GetTierForDungeonTile(data.genVars, currentTileType, currentStyleID, includeCracked, includeExtras);
			double tierForDungeonTile2 = DungeonUtils.GetTierForDungeonTile(data.genVars, newTileType, newStyleID, includeCracked, includeExtras);
			return tierForDungeonTile >= tierForDungeonTile2;
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x00652724 File Offset: 0x00650924
		public static bool IsHigherOrEqualTieredDungeonWall(DungeonData data, int currentWallType, int newWallType, int currentStyleID, int newStyleID, bool includeWindows = false, bool includeExtras = false)
		{
			double tierForDungeonWall = DungeonUtils.GetTierForDungeonWall(data.genVars, currentWallType, currentStyleID, includeWindows, includeExtras);
			double tierForDungeonWall2 = DungeonUtils.GetTierForDungeonWall(data.genVars, newWallType, newStyleID, includeWindows, includeExtras);
			return tierForDungeonWall >= tierForDungeonWall2;
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x0065275C File Offset: 0x0065095C
		public static double GetTierForDungeonTile(DungeonGenVars genVars, int tileType, int genStyleID, bool includeCracked = false, bool includeExtras = false)
		{
			if (!WorldGen.SecretSeed.dualDungeons.Enabled)
			{
				return (double)((tileType > 0 && Main.tileDungeon[tileType]) ? 1f : -1f);
			}
			for (int i = 0; i < genVars.dungeonGenerationStyles.Count; i++)
			{
				DungeonGenerationStyleData dungeonGenerationStyleData = genVars.dungeonGenerationStyles[i];
				if (dungeonGenerationStyleData.Style == 1 && DungeonGenerationStyles.Spider.TileIsInStyle(tileType, includeCracked, includeExtras))
				{
					return (double)i + 0.25;
				}
				if (dungeonGenerationStyleData.Style == 1 && (genStyleID == -1 || genStyleID == 13) && DungeonGenerationStyles.LivingWood.TileIsInStyle(tileType, includeCracked, includeExtras))
				{
					return (double)i + 0.5;
				}
				if (dungeonGenerationStyleData.Style == 1 && DungeonGenerationStyles.Shimmer.TileIsInStyle(tileType, includeCracked, includeExtras))
				{
					return (double)i + 0.75;
				}
				if (dungeonGenerationStyleData.Style == 8 && (genStyleID == -1 || genStyleID == 14) && DungeonGenerationStyles.LivingMahogany.TileIsInStyle(tileType, includeCracked, includeExtras))
				{
					return (double)i + 0.33;
				}
				if (dungeonGenerationStyleData.Style == 8 && DungeonGenerationStyles.Beehive.TileIsInStyle(tileType, includeCracked, includeExtras))
				{
					return (double)i + 0.66;
				}
				if (dungeonGenerationStyleData.Style == 6 && DungeonGenerationStyles.Crystal.TileIsInStyle(tileType, includeCracked, includeExtras))
				{
					return (double)i + 0.5;
				}
				if (dungeonGenerationStyleData.Style == 0 && Main.tileDungeon[tileType])
				{
					return (double)i;
				}
				if (dungeonGenerationStyleData.TileIsInStyle(tileType, true, false))
				{
					return (double)i;
				}
			}
			if (Main.tileDungeon[tileType])
			{
				return -0.5;
			}
			return -1.0;
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x006528F0 File Offset: 0x00650AF0
		public static double GetTierForDungeonWall(DungeonGenVars genVars, int wallType, int genStyleID, bool includeWindows = false, bool includeExtras = false)
		{
			if (!WorldGen.SecretSeed.dualDungeons.Enabled)
			{
				return (double)((wallType > 0 && Main.wallDungeon[wallType]) ? 1f : -1f);
			}
			for (int i = 0; i < genVars.dungeonGenerationStyles.Count; i++)
			{
				DungeonGenerationStyleData dungeonGenerationStyleData = genVars.dungeonGenerationStyles[i];
				if (dungeonGenerationStyleData.Style == 1 && DungeonGenerationStyles.Spider.WallIsInStyle(wallType, includeWindows, includeExtras))
				{
					return (double)i + 0.25;
				}
				if (dungeonGenerationStyleData.Style == 1 && (genStyleID == -1 || genStyleID == 13) && DungeonGenerationStyles.LivingWood.WallIsInStyle(wallType, includeWindows, includeExtras))
				{
					return (double)i + 0.5;
				}
				if (dungeonGenerationStyleData.Style == 1 && DungeonGenerationStyles.Shimmer.WallIsInStyle(wallType, includeWindows, includeExtras))
				{
					return (double)i + 0.75;
				}
				if (dungeonGenerationStyleData.Style == 8 && (genStyleID == -1 || genStyleID == 14) && DungeonGenerationStyles.LivingMahogany.WallIsInStyle(wallType, includeWindows, includeExtras))
				{
					return (double)i + 0.33;
				}
				if (dungeonGenerationStyleData.Style == 8 && DungeonGenerationStyles.Beehive.WallIsInStyle(wallType, includeWindows, includeExtras))
				{
					return (double)i + 0.66;
				}
				if (dungeonGenerationStyleData.Style == 6 && DungeonGenerationStyles.Crystal.WallIsInStyle(wallType, includeWindows, includeExtras))
				{
					return (double)i + 0.5;
				}
				if (dungeonGenerationStyleData.Style == 0 && Main.wallDungeon[wallType])
				{
					return (double)i;
				}
				if (dungeonGenerationStyleData.WallIsInStyle(wallType, false, false))
				{
					return (double)i;
				}
			}
			if (Main.wallDungeon[wallType])
			{
				return -0.5;
			}
			return -1.0;
		}

		// Token: 0x0600444A RID: 17482 RVA: 0x00652A84 File Offset: 0x00650C84
		public static void CreatePotentialDungeonBounds(out DungeonBounds innerBounds, out DungeonBounds outerBounds, bool leftDungeon, double percentInMiddle = 0.02, double percentOnEdges = 0.02, double percentOnTop = -1.0, double percentOnBottom = -1.0, int innerBuffer = 10)
		{
			if (percentOnTop == -1.0)
			{
				if (SpecialSeedFeatures.DungeonEntranceIsUnderground)
				{
					percentOnTop = (GenVars.worldSurfaceHigh + 10.0) / (double)Main.maxTilesY;
				}
				else
				{
					percentOnTop = (Main.worldSurface + 10.0) / (double)Main.maxTilesY;
				}
			}
			if (percentOnBottom == -1.0)
			{
				percentOnBottom = ((double)Main.UnderworldLayer - 10.0) / (double)Main.maxTilesY;
			}
			double num = percentInMiddle / 2.0;
			double num2 = (double)Main.maxTilesX / 4200.0;
			int num3 = leftDungeon ? ((int)((double)Main.maxTilesX * percentOnEdges)) : ((int)((double)Main.maxTilesX * (0.5 + num)));
			int num4 = leftDungeon ? ((int)((double)Main.maxTilesX * (0.5 - num))) : (Main.maxTilesX - (int)((double)Main.maxTilesX * percentOnEdges));
			int num5 = (int)((double)Main.maxTilesY * percentOnTop);
			int num6 = (int)((double)Main.maxTilesY * percentOnBottom);
			outerBounds = new DungeonBounds();
			outerBounds.SetBounds(num3, num5, num4, num6);
			innerBounds = new DungeonBounds();
			innerBounds.SetBounds(num3 + innerBuffer, num5 + innerBuffer, num4 - innerBuffer, num6 - innerBuffer);
		}

		// Token: 0x0600444B RID: 17483 RVA: 0x00652BB4 File Offset: 0x00650DB4
		public static bool InAnyPotentialDungeonBounds(int x, int y, int fluff = 0, bool inner = false)
		{
			int num;
			return DungeonUtils.InAnyPotentialDungeonBounds(out num, x, y, fluff, inner);
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x00652BCC File Offset: 0x00650DCC
		public static bool InAnyPotentialDungeonBounds(out int iteration, int x, int y, int fluff = 0, bool inner = false)
		{
			iteration = -1;
			for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
			{
				DungeonGenVars dungeonGenVars = GenVars.dungeonGenVars[i];
				if ((inner && dungeonGenVars.innerPotentialDungeonBounds.ContainsWithFluff(x, y, fluff)) || (!inner && dungeonGenVars.outerPotentialDungeonBounds.ContainsWithFluff(x, y, fluff)))
				{
					iteration = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x00652C2C File Offset: 0x00650E2C
		public static bool IntersectsAnyPotentialDungeonBounds(Rectangle rect, bool inner = false)
		{
			int num;
			return DungeonUtils.IntersectsAnyPotentialDungeonBounds(out num, rect, inner);
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x00652C44 File Offset: 0x00650E44
		public static bool IntersectsAnyPotentialDungeonBounds(out int iteration, Rectangle rect, bool inner = false)
		{
			iteration = -1;
			for (int i = 0; i < GenVars.dungeonGenVars.Count; i++)
			{
				DungeonGenVars dungeonGenVars = GenVars.dungeonGenVars[i];
				if ((inner && dungeonGenVars.innerPotentialDungeonBounds.Intersects(rect)) || (!inner && dungeonGenVars.outerPotentialDungeonBounds.Intersects(rect)))
				{
					iteration = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600444F RID: 17487 RVA: 0x00652CA0 File Offset: 0x00650EA0
		public static Rectangle GetExpandedDungeonAreaFromPoint(int x, int y)
		{
			int num;
			int num2;
			int num3;
			int num4;
			for (int i = 0; i < 2; i++)
			{
				num = x;
				num2 = x;
				while (!Main.tile[num, y].active() && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num, y].wall, false))
				{
					num--;
				}
				num++;
				while (!Main.tile[num2, y].active() && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num2, y].wall, false))
				{
					num2++;
				}
				num2--;
				x = (num + num2) / 2;
				num3 = y;
				num4 = y;
				while (!Main.tile[x, num3].active() && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[x, num3].wall, false))
				{
					num3--;
				}
				num3++;
				while (!Main.tile[x, num4].active() && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[x, num4].wall, false))
				{
					num4++;
				}
				num4--;
				y = (num3 + num4) / 2;
			}
			num = x;
			num2 = x;
			while (!Main.tile[num, y].active() && !Main.tile[num, y - 1].active() && !Main.tile[num, y + 1].active())
			{
				num--;
			}
			num++;
			while (!Main.tile[num2, y].active() && !Main.tile[num2, y - 1].active() && !Main.tile[num2, y + 1].active())
			{
				num2++;
			}
			num2--;
			num3 = y;
			num4 = y;
			while (!Main.tile[x, num3].active() && !Main.tile[x - 1, num3].active() && !Main.tile[x + 1, num3].active())
			{
				num3--;
			}
			num3++;
			while (!Main.tile[x, num4].active() && !Main.tile[x - 1, num4].active() && !Main.tile[x + 1, num4].active())
			{
				num4++;
			}
			num4--;
			return new Rectangle(num, num3, num4 - num3, num2 - num);
		}

		// Token: 0x06004450 RID: 17488 RVA: 0x00652EEC File Offset: 0x006510EC
		public static int CalculateFloodedTileCountFromShapeData(DungeonBounds innerBounds, ShapeData data)
		{
			Point16[] array = data.GetData().ToArray<Point16>();
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if ((int)array[i].Y > innerBounds.Center.Y)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04006F9F RID: 28575
		public const int DOORSTYLE_WOODEN = 13;

		// Token: 0x04006FA0 RID: 28576
		public const int DOORSTYLE_BLUEBRICK = 16;

		// Token: 0x04006FA1 RID: 28577
		public const int DOORSTYLE_GREENBRICK = 17;

		// Token: 0x04006FA2 RID: 28578
		public const int DOORSTYLE_PINKBRICK = 18;

		// Token: 0x04006FA3 RID: 28579
		public const int DOORSTYLE_GOTHIC = 53;

		// Token: 0x04006FA4 RID: 28580
		public const int POTSTYLE_NORMAL_1 = 0;

		// Token: 0x04006FA5 RID: 28581
		public const int POTSTYLE_NORMAL_2 = 1;

		// Token: 0x04006FA6 RID: 28582
		public const int POTSTYLE_NORMAL_3 = 2;

		// Token: 0x04006FA7 RID: 28583
		public const int POTSTYLE_NORMAL_4 = 3;

		// Token: 0x04006FA8 RID: 28584
		public const int POTSTYLE_SKULL_1 = 10;

		// Token: 0x04006FA9 RID: 28585
		public const int POTSTYLE_SKULL_2 = 11;

		// Token: 0x04006FAA RID: 28586
		public const int POTSTYLE_SKULL_3 = 12;

		// Token: 0x04006FAB RID: 28587
		public const int PLATFORMSTYLE_BLUEBRICK = 6;

		// Token: 0x04006FAC RID: 28588
		public const int PLATFORMSTYLE_GREENBRICK = 8;

		// Token: 0x04006FAD RID: 28589
		public const int PLATFORMSTYLE_PINKBRICK = 7;

		// Token: 0x04006FAE RID: 28590
		public const int PLATFORMSTYLE_METALSHELF = 9;

		// Token: 0x04006FAF RID: 28591
		public const int PLATFORMSTYLE_BRASSSHELF = 10;

		// Token: 0x04006FB0 RID: 28592
		public const int PLATFORMSTYLE_WOODSHELF = 11;

		// Token: 0x04006FB1 RID: 28593
		public const int PLATFORMSTYLE_DUNGEONSHELF = 12;

		// Token: 0x04006FB2 RID: 28594
		public const int PLATFORMSTYLE_GOTHIC = 54;

		// Token: 0x04006FB3 RID: 28595
		public const int BANNERSTYLE_BRICK_MARCHINGBONES = 10;

		// Token: 0x04006FB4 RID: 28596
		public const int BANNERSTYLE_BRICK_NECROMANTICSIGN = 11;

		// Token: 0x04006FB5 RID: 28597
		public const int BANNERSTYLE_SLAB_RUGGEDCOMPANY = 12;

		// Token: 0x04006FB6 RID: 28598
		public const int BANNERSTYLE_SLAB_RAGGEDBROTHERHOOD = 13;

		// Token: 0x04006FB7 RID: 28599
		public const int BANNERSTYLE_TILES_MOLTENLEGION = 14;

		// Token: 0x04006FB8 RID: 28600
		public const int BANNERSTYLE_TILES_DIABOLICSIGIL = 15;

		// Token: 0x04006FB9 RID: 28601
		public const int TRAPTYPE_DART = 0;

		// Token: 0x04006FBA RID: 28602
		public const int DUNGEONHALL_DEFAULT_INNER_AREA_DEPTH = 3;

		// Token: 0x04006FBB RID: 28603
		public const int DUNGEONHALL_DEFAULT_OUTER_WALL_DEPTH = 8;

		// Token: 0x04006FBC RID: 28604
		public const int DUNGEONROOM_DEFAULT_INNER_AREA_DEPTH = 6;

		// Token: 0x04006FBD RID: 28605
		public const int DUNGEONROOM_DEFAULT_OUTER_WALL_DEPTH = 8;

		// Token: 0x0200087E RID: 2174
		// (Invoke) Token: 0x06004453 RID: 17491
		public delegate ConnectionPointQuality GetHallwayConnectionPoint(DungeonRoom room, Vector2D otherRoomPos, out Vector2D connectionPoint);
	}
}
