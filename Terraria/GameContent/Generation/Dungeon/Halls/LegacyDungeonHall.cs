using System;
using System.Collections.Generic;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020009B8 RID: 2488
	public class LegacyDungeonHall : DungeonHall
	{
		// Token: 0x06004B3F RID: 19263 RVA: 0x006A977E File Offset: 0x006A797E
		public LegacyDungeonHall(DungeonHallSettings settings) : base(settings)
		{
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x006AAFD4 File Offset: 0x006A91D4
		public override void CalculatePlatformsAndDoors(DungeonData data)
		{
			if (!base.Processed)
			{
				return;
			}
			DungeonUtils.CalculatePlatformAndDoorsOnHallway(data, this.StartPosition, this.StartDirection.Y, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, 0.1);
			DungeonUtils.CalculatePlatformAndDoorsOnHallway(data, this.EndPosition, this.EndDirection.Y, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, 0.1);
			base.AddExtraPlatformsIfNeeded(data);
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x006AB067 File Offset: 0x006A9267
		public override void CalculateHall(DungeonData data, Vector2D startPoint, Vector2D endPoint)
		{
			this.calculated = false;
			this.OverrideStartPosition = startPoint;
			this.OverrideEndPosition = endPoint;
			this.LegacyHall(data, 0, 0, false);
			this.calculated = true;
		}

		// Token: 0x06004B42 RID: 19266 RVA: 0x006AB08F File Offset: 0x006A928F
		public override void GenerateHall(DungeonData data)
		{
			this.generated = false;
			this.LegacyHall(data, 0, 0, true);
			this.generated = true;
		}

		// Token: 0x06004B43 RID: 19267 RVA: 0x006AB0A9 File Offset: 0x006A92A9
		public bool GenerateHall(DungeonData data, int x, int y)
		{
			this.generated = false;
			this.LegacyHall(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x006AB0C4 File Offset: 0x006A92C4
		public virtual void LegacyHall(DungeonData dungeonData, int i, int j, bool generating = false)
		{
			LegacyDungeonHallSettings legacyDungeonHallSettings = (LegacyDungeonHallSettings)this.settings;
			UnifiedRandom unifiedRandom = new UnifiedRandom(legacyDungeonHallSettings.RandomSeed);
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickCrackedTileType = this.settings.StyleData.BrickCrackedTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			byte? b2 = (this.settings.OverridePaintWall > -1) ? new byte?((byte)this.settings.OverridePaintWall) : this.settings.StyleData.WallPaintColor;
			Vector2D vector2D;
			vector2D..ctor((double)i, (double)j);
			Vector2D startPosition = vector2D;
			Vector2D vector2D2 = Vector2D.Zero;
			int num = (int)(4.0 * dungeonData.hallStrengthScalar) + unifiedRandom.Next(2);
			Vector2D zero = Vector2D.Zero;
			Vector2D zero2 = Vector2D.Zero;
			double hallStepScalar = dungeonData.hallStepScalar;
			int k = (int)(35.0 * hallStepScalar) + unifiedRandom.Next(45);
			bool flag = false;
			if (legacyDungeonHallSettings.CrackedBrickChance > 0.0)
			{
				flag = (unifiedRandom.NextDouble() <= legacyDungeonHallSettings.CrackedBrickChance);
			}
			if (legacyDungeonHallSettings.ForceHorizontal)
			{
				k += (int)(20.0 * hallStepScalar);
				dungeonData.lastDungeonHall = Vector2D.Zero;
			}
			else
			{
				if (unifiedRandom.Next(5) == 0)
				{
					num *= 2;
					k /= 2;
				}
				if (WorldGen.SecretSeed.errorWorld.Enabled && unifiedRandom.Next(2) == 0)
				{
					num *= 2;
				}
				if (WorldGen.SecretSeed.errorWorld.Enabled && unifiedRandom.Next(2) == 0)
				{
					k *= 2;
				}
			}
			Vector2D lastHall = dungeonData.lastDungeonHall;
			if (this.calculated)
			{
				startPosition = (vector2D = this.StartPosition);
				vector2D2 = (this.EndPosition - this.StartPosition).SafeNormalize(Vector2D.UnitX);
				num = this.Strength;
				k = this.Steps;
				lastHall = this.LastHall;
			}
			int steps = k;
			int num2 = num;
			double num3 = dungeonData.hallInteriorToExteriorRatio;
			if ((float)legacyDungeonHallSettings.OverrideStrength > 0f)
			{
				num2 = (num = legacyDungeonHallSettings.OverrideStrength);
			}
			if (legacyDungeonHallSettings.OverrideSteps > 0)
			{
				steps = (k = legacyDungeonHallSettings.OverrideSteps);
			}
			if (legacyDungeonHallSettings.OverrideInteriorToExteriorRatio > 0.0)
			{
				num3 = legacyDungeonHallSettings.OverrideInteriorToExteriorRatio;
			}
			bool flag2 = false;
			int num4 = Main.UnderworldLayer - (int)(100.0 * ((dungeonData.HallSizeScalar > dungeonData.RoomSizeScalar) ? dungeonData.HallSizeScalar : dungeonData.RoomSizeScalar));
			bool flag3 = false;
			if (this.OverrideStartPosition != default(Vector2D) && this.OverrideEndPosition != default(Vector2D))
			{
				flag3 = true;
				Vector2D overrideStartPosition = this.OverrideStartPosition;
				Vector2D v = this.OverrideEndPosition - overrideStartPosition;
				Vector2D vector2D3 = v.SafeNormalize(Vector2D.UnitX);
				steps = (k = (int)Math.Ceiling(v.Length() / vector2D3.Length()));
				vector2D = overrideStartPosition;
				startPosition = vector2D;
				zero.X = vector2D3.X;
				zero.Y = vector2D3.Y;
				zero2.X = -vector2D3.X;
				zero2.Y = -vector2D3.Y;
				vector2D2 = vector2D3;
			}
			else
			{
				bool flag4 = false;
				bool flag5 = true;
				while (!flag4)
				{
					bool flag6 = false;
					int num9;
					if (flag5 && !legacyDungeonHallSettings.ForceHorizontal)
					{
						bool flag7 = true;
						bool flag8 = true;
						bool flag9 = true;
						bool flag10 = true;
						bool flag11 = false;
						int num5 = k;
						bool flag12 = false;
						for (int l = j; l > j - num5; l--)
						{
							if (!WorldGen.InWorld(i, l, 50))
							{
								flag7 = false;
								break;
							}
							if (DungeonUtils.IsConsideredDungeonWall((int)Main.tile[i, l].wall, false))
							{
								if (flag12)
								{
									flag7 = false;
									break;
								}
							}
							else
							{
								flag12 = true;
							}
						}
						flag12 = false;
						for (int m = j; m < j + num5; m++)
						{
							if (!WorldGen.InWorld(i, m, 50))
							{
								flag8 = false;
								break;
							}
							if (m >= num4)
							{
								flag11 = true;
								flag8 = false;
								break;
							}
							if (DungeonUtils.IsConsideredDungeonWall((int)Main.tile[i, m].wall, false))
							{
								if (flag12)
								{
									flag8 = false;
									break;
								}
							}
							else
							{
								flag12 = true;
							}
						}
						flag12 = false;
						for (int n = i; n > i - num5; n--)
						{
							if (!WorldGen.InWorld(n, j, 50))
							{
								flag9 = false;
								break;
							}
							if (DungeonUtils.IsConsideredDungeonWall((int)Main.tile[n, j].wall, false))
							{
								if (flag12)
								{
									flag9 = false;
									break;
								}
							}
							else
							{
								flag12 = true;
							}
						}
						flag12 = false;
						for (int num6 = i; num6 < i + num5; num6++)
						{
							if (!WorldGen.InWorld(num6, j, 50))
							{
								flag10 = false;
								break;
							}
							if (DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num6, j].wall, false))
							{
								if (flag12)
								{
									flag10 = false;
									break;
								}
							}
							else
							{
								flag12 = true;
							}
						}
						if (flag9 || flag10 || flag7 || flag8)
						{
							int num7 = 100;
							int num8;
							do
							{
								num7--;
								if (num7 <= 0)
								{
									goto Block_41;
								}
								num8 = unifiedRandom.Next(4);
								if (num8 == 1 && flag11)
								{
									num8 = ((unifiedRandom.Next(2) == 0) ? 2 : 3);
								}
							}
							while ((num8 != 0 || !flag7) && (num8 != 1 || !flag8) && (num8 != 2 || !flag9) && (num8 != 3 || !flag10));
							IL_58F:
							if (num8 == 0)
							{
								num9 = -1;
								goto IL_5F0;
							}
							if (num8 == 1)
							{
								num9 = 1;
								goto IL_5F0;
							}
							flag6 = true;
							if (num8 == 2)
							{
								num9 = -1;
								goto IL_5F0;
							}
							num9 = 1;
							goto IL_5F0;
							Block_41:
							num8 = 0;
							goto IL_58F;
						}
						if (unifiedRandom.Next(2) == 0)
						{
							num9 = -1;
						}
						else
						{
							num9 = 1;
						}
						if (unifiedRandom.Next(2) == 0)
						{
							flag6 = true;
						}
						if (num9 == 1 && !flag6 && flag11)
						{
							num9 = ((unifiedRandom.Next(2) == 0) ? 1 : -1);
							flag6 = true;
						}
					}
					else
					{
						if (unifiedRandom.Next(2) == 0)
						{
							num9 = -1;
						}
						else
						{
							num9 = 1;
						}
						if (unifiedRandom.Next(2) == 0)
						{
							flag6 = true;
						}
						if (num9 == 1 && j + k >= num4)
						{
							num9 = ((unifiedRandom.Next(2) == 0) ? -1 : 1);
							flag6 = true;
						}
					}
					IL_5F0:
					flag5 = false;
					if (legacyDungeonHallSettings.ForceHorizontal)
					{
						flag6 = true;
					}
					if (flag6)
					{
						zero.Y = 0.0;
						zero.X = (double)num9;
						zero2.Y = 0.0;
						zero2.X = (double)(-(double)num9);
						vector2D2.Y = 0.0;
						vector2D2.X = (double)num9;
						if (unifiedRandom.Next(3) == 0)
						{
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.Y = -0.20000000298023224 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.Y = 0.20000000298023224 * dungeonData.hallSlantVariantScalar;
							}
						}
					}
					else
					{
						num++;
						vector2D2.Y = (double)num9;
						vector2D2.X = 0.0;
						zero.X = 0.0;
						zero.Y = (double)num9;
						zero2.X = 0.0;
						zero2.Y = (double)(-(double)num9);
						if (legacyDungeonHallSettings.ZigzagChance > 0.0 && unifiedRandom.NextDouble() <= legacyDungeonHallSettings.ZigzagChance)
						{
							flag2 = true;
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.X = (double)unifiedRandom.Next(10, 20) * 0.1 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.X = (double)(-(double)unifiedRandom.Next(10, 20)) * 0.1 * dungeonData.hallSlantVariantScalar;
							}
						}
						else if (unifiedRandom.Next(2) == 0)
						{
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.X = (double)unifiedRandom.Next(20, 40) * 0.01 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.X = (double)(-(double)unifiedRandom.Next(20, 40)) * 0.01 * dungeonData.hallSlantVariantScalar;
							}
						}
						else
						{
							k /= 2;
						}
					}
					if (dungeonData.lastDungeonHall != zero2)
					{
						flag4 = true;
					}
				}
			}
			int num10 = 0;
			float num11 = (float)Main.maxTilesX * 0.25f;
			float num12 = (float)Main.maxTilesX * 0.75f;
			if (WorldGen.SecretSeed.errorWorld.Enabled)
			{
				num11 = (float)Main.maxTilesX * 0.4f;
				num12 = (float)Main.maxTilesX * 0.6f;
			}
			bool flag13 = vector2D.Y < Main.rockLayer + 100.0;
			if (WorldGen.remixWorldGen)
			{
				flag13 = (vector2D.Y < Main.worldSurface + 100.0);
			}
			bool flag14 = vector2D.X < (double)(Main.maxTilesX / 2) && vector2D.X > (double)num11;
			bool flag15 = vector2D.X > (double)(Main.maxTilesX / 2) && vector2D.X < (double)num12;
			if (!flag3 && !legacyDungeonHallSettings.ForceHorizontal)
			{
				if (vector2D.X > (double)(Main.maxTilesX - 200))
				{
					int num9 = -1;
					zero.X = (double)num9;
					zero.Y = 0.0;
					vector2D2.X = (double)num9;
					vector2D2.Y = 0.0;
					if (unifiedRandom.Next(3) == 0)
					{
						if (unifiedRandom.Next(2) == 0)
						{
							vector2D2.Y = -0.20000000298023224 * dungeonData.hallSlantVariantScalar;
						}
						else
						{
							vector2D2.Y = 0.20000000298023224 * dungeonData.hallSlantVariantScalar;
						}
					}
				}
				else if (vector2D.X < 200.0)
				{
					int num9 = 1;
					zero.X = (double)num9;
					zero.Y = 0.0;
					vector2D2.X = (double)num9;
					vector2D2.Y = 0.0;
					if (unifiedRandom.Next(3) == 0)
					{
						if (unifiedRandom.Next(2) == 0)
						{
							vector2D2.Y = -0.20000000298023224 * dungeonData.hallSlantVariantScalar;
						}
						else
						{
							vector2D2.Y = 0.20000000298023224 * dungeonData.hallSlantVariantScalar;
						}
					}
				}
				else if (vector2D.Y >= (double)num4)
				{
					int num9 = -1;
					num++;
					zero.X = 0.0;
					zero.Y = (double)num9;
					vector2D2.X = 0.0;
					vector2D2.Y = (double)num9;
					if (unifiedRandom.Next(2) == 0)
					{
						if (unifiedRandom.Next(2) == 0)
						{
							vector2D2.X = (double)((float)unifiedRandom.Next(20, 50) * 0.01f) * dungeonData.hallSlantVariantScalar;
						}
						else
						{
							vector2D2.X = (double)((float)(-(float)unifiedRandom.Next(20, 50)) * 0.01f) * dungeonData.hallSlantVariantScalar;
						}
					}
				}
				else if (vector2D.Y < 200.0)
				{
					int num9 = 1;
					num++;
					zero.X = 0.0;
					zero.Y = (double)num9;
					vector2D2.X = 0.0;
					vector2D2.Y = (double)num9;
					if (unifiedRandom.Next(2) == 0)
					{
						if (unifiedRandom.Next(2) == 0)
						{
							vector2D2.X = (double)((float)unifiedRandom.Next(20, 50) * 0.01f) * dungeonData.hallSlantVariantScalar;
						}
						else
						{
							vector2D2.X = (double)((float)(-(float)unifiedRandom.Next(20, 50)) * 0.01f) * dungeonData.hallSlantVariantScalar;
						}
					}
				}
				else if (!flag3)
				{
					if (flag13)
					{
						int num9 = 1;
						num++;
						zero.X = 0.0;
						zero.Y = (double)num9;
						vector2D2.X = 0.0;
						vector2D2.Y = (double)num9;
						if (legacyDungeonHallSettings.ZigzagChance > 0.0 && unifiedRandom.NextDouble() <= legacyDungeonHallSettings.ZigzagChance)
						{
							flag2 = true;
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.X = (double)unifiedRandom.Next(10, 20) * 0.1 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.X = (double)(-(double)unifiedRandom.Next(10, 20)) * 0.1 * dungeonData.hallSlantVariantScalar;
							}
						}
						else if (unifiedRandom.Next(2) == 0)
						{
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.X = (double)unifiedRandom.Next(20, 50) * 0.01 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.X = (double)unifiedRandom.Next(20, 50) * 0.01 * dungeonData.hallSlantVariantScalar;
							}
						}
					}
					else if (flag14)
					{
						int num9 = -1;
						zero.Y = 0.0;
						zero.X = (double)num9;
						vector2D2.Y = 0.0;
						vector2D2.X = (double)num9;
						if (unifiedRandom.Next(3) == 0)
						{
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.Y = -0.20000000298023224 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.Y = 0.20000000298023224 * dungeonData.hallSlantVariantScalar;
							}
						}
					}
					else if (flag15)
					{
						int num9 = 1;
						zero.Y = 0.0;
						zero.X = (double)num9;
						vector2D2.Y = 0.0;
						vector2D2.X = (double)num9;
						if (unifiedRandom.Next(3) == 0)
						{
							if (unifiedRandom.Next(2) == 0)
							{
								vector2D2.Y = -0.20000000298023224 * dungeonData.hallSlantVariantScalar;
							}
							else
							{
								vector2D2.Y = 0.20000000298023224 * dungeonData.hallSlantVariantScalar;
							}
						}
					}
				}
			}
			Vector2D startDirection = zero;
			dungeonData.lastDungeonHall = zero;
			if (!this.calculated && !flag3 && Math.Abs(vector2D2.X) > Math.Abs(vector2D2.Y) && unifiedRandom.Next(3) != 0)
			{
				num = (int)((float)num2 * ((float)unifiedRandom.Next(110, 150) * 0.01f));
			}
			if (!base.Processed)
			{
				this.Bounds.SetBounds((int)vector2D.X, (int)vector2D.Y, (int)vector2D.X, (int)vector2D.Y);
			}
			Vector2D startPos = vector2D;
			Vector2D endPos = vector2D + vector2D2 * (double)k;
			DungeonRoomSearchSettings settings = new DungeonRoomSearchSettings
			{
				Fluff = k / 2 + num
			};
			List<DungeonRoom> allRoomsInSpots = DungeonUtils.GetAllRoomsInSpots(dungeonData.dungeonRooms, startPos, endPos, settings);
			while (k > 0)
			{
				num10++;
				if (flag3)
				{
					if (!WorldGen.InWorld((int)(vector2D.X + zero.X), (int)(vector2D.Y + zero.Y), 10))
					{
						k = 0;
					}
				}
				else if (zero.X > 0.0 && vector2D.X > (double)(Main.maxTilesX - 100))
				{
					k = 0;
				}
				else if (zero.X < 0.0 && vector2D.X < 100.0)
				{
					k = 0;
				}
				else if (zero.Y > 0.0 && vector2D.Y >= (double)num4)
				{
					k = 0;
				}
				else if (zero.Y < 0.0 && vector2D.Y < 100.0)
				{
					k = 0;
				}
				else if (WorldGen.remixWorldGen && zero.Y < 0.0 && vector2D.Y < (Main.rockLayer + Main.worldSurface) / 2.0)
				{
					k = 0;
				}
				else if (!WorldGen.remixWorldGen && zero.Y < 0.0 && vector2D.Y < Main.rockLayer + 50.0)
				{
					k = 0;
				}
				k--;
				int num13 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D.X - (double)num - 4.0 - (double)unifiedRandom.Next(6))));
				int num14 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D.X + (double)num + 4.0 + (double)unifiedRandom.Next(6))));
				int num15 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D.Y - (double)num - 4.0 - (double)unifiedRandom.Next(6))));
				int num16 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D.Y + (double)num + 4.0 + (double)unifiedRandom.Next(6))));
				if (!base.Processed)
				{
					dungeonData.dungeonBounds.UpdateBounds(num13, num15, num14, num16);
					this.Bounds.UpdateBounds(num13, num15, num14, num16);
				}
				if (generating && !this.settings.CarveOnly)
				{
					for (int num17 = num13; num17 < num14; num17++)
					{
						for (int num18 = num15; num18 < num16; num18++)
						{
							bool flag16 = true;
							ProtectionType highestProtectionTypeFromPoint = DungeonUtils.GetHighestProtectionTypeFromPoint(num17, num18, allRoomsInSpots);
							if (highestProtectionTypeFromPoint != ProtectionType.TilesAndWalls)
							{
								if (highestProtectionTypeFromPoint == ProtectionType.Tiles)
								{
									flag16 = false;
								}
								Tile tile = Main.tile[num17, num18];
								tile.liquid = 0;
								bool flag17 = num17 >= num13 + 1 && num17 < num14 - 1 && num18 >= num15 + 1 && num18 < num16 - 1;
								if (flag16 && num18 <= Main.UnderworldLayer + 7 && this.CanPlaceTileAt(dungeonData, tile, (int)brickTileType, (int)brickCrackedTileType))
								{
									Tile tile2 = tile;
									ushort tileType = brickTileType;
									bool resetTile = flag17;
									byte? b3 = b;
									DungeonUtils.ChangeTileType(tile2, tileType, resetTile, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
								}
							}
						}
					}
					for (int num19 = num13 + 1; num19 < num14 - 1; num19++)
					{
						for (int num20 = num15 + 1; num20 < num16 - 1; num20++)
						{
							if (num20 < Main.UnderworldLayer + 7)
							{
								bool flag18 = true;
								ProtectionType highestProtectionTypeFromPoint2 = DungeonUtils.GetHighestProtectionTypeFromPoint(num19, num20, allRoomsInSpots);
								if (highestProtectionTypeFromPoint2 != ProtectionType.TilesAndWalls)
								{
									if (highestProtectionTypeFromPoint2 == ProtectionType.Walls && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num19, num20].wall, false))
									{
										flag18 = false;
									}
									if (flag18)
									{
										Tile tile3 = Main.tile[num19, num20];
										ushort wallType = brickWallType;
										bool resetTile2 = false;
										byte? b3 = b2;
										DungeonUtils.ChangeWallType(tile3, wallType, resetTile2, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
									}
								}
							}
						}
					}
				}
				if (generating)
				{
					int num21 = 0;
					if (vector2D2.Y == 0.0 && unifiedRandom.Next(num + 1) == 0)
					{
						num21 = unifiedRandom.Next(1, 3);
					}
					else if (vector2D2.X == 0.0 && unifiedRandom.Next(num - 1) == 0)
					{
						num21 = unifiedRandom.Next(1, 3);
					}
					else if (unifiedRandom.Next(num * 3) == 0)
					{
						num21 = unifiedRandom.Next(1, 3);
					}
					num13 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D.X - (double)num * num3 - (double)num21)));
					num14 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D.X + (double)num * num3 + (double)num21)));
					num15 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D.Y - (double)num * num3 - (double)num21)));
					num16 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D.Y + (double)num * num3 + (double)num21)));
					for (int num22 = num13; num22 < num14; num22++)
					{
						for (int num23 = num15; num23 < num16; num23++)
						{
							bool flag19 = true;
							bool flag20 = true;
							ProtectionType highestProtectionTypeFromPoint3 = DungeonUtils.GetHighestProtectionTypeFromPoint(num22, num23, allRoomsInSpots);
							if (highestProtectionTypeFromPoint3 != ProtectionType.TilesAndWalls)
							{
								if (highestProtectionTypeFromPoint3 == ProtectionType.Tiles)
								{
									flag19 = false;
								}
								if (highestProtectionTypeFromPoint3 == ProtectionType.Walls && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num22, num23].wall, false))
								{
									flag20 = false;
								}
								if (this.CanRemoveTileAt(dungeonData, Main.tile[num22, num23], (int)brickCrackedTileType))
								{
									if (flag)
									{
										if ((Main.tile[num22, num23].active() || !DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num22, num23].wall, false)) && num23 < Main.UnderworldLayer)
										{
											if (this.settings.CarveOnly)
											{
												Main.tile[num22, num23].ClearTile();
											}
											else
											{
												Main.tile[num22, num23].ClearTile();
												if (flag19)
												{
													Tile tile4 = Main.tile[num22, num23];
													ushort tileType2 = brickCrackedTileType;
													bool resetTile3 = false;
													byte? b3 = b;
													DungeonUtils.ChangeTileType(tile4, tileType2, resetTile3, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
												}
											}
										}
									}
									else
									{
										Main.tile[num22, num23].ClearTile();
									}
									if (flag20 && num23 < Main.UnderworldLayer && !this.settings.CarveOnly)
									{
										Tile tile5 = Main.tile[num22, num23];
										ushort wallType2 = brickWallType;
										bool resetTile4 = false;
										byte? b3 = b2;
										DungeonUtils.ChangeWallType(tile5, wallType2, resetTile4, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
									}
								}
							}
						}
					}
				}
				vector2D += vector2D2;
				if (!flag3 && flag2 && num10 > unifiedRandom.Next(10, 20))
				{
					num10 = 0;
					vector2D2.X *= -1.0;
				}
			}
			dungeonData.genVars.generatingDungeonPositionX = (int)vector2D.X;
			dungeonData.genVars.generatingDungeonPositionY = (int)vector2D.Y;
			this.StartPosition = startPosition;
			this.EndPosition = vector2D;
			this.StartDirection = startDirection;
			this.EndDirection = zero;
			this.Strength = num2;
			this.Steps = steps;
			this.LastHall = lastHall;
			this.CrackedBrick = flag;
			if (!base.Processed)
			{
				this.Bounds.CalculateHitbox();
			}
		}

		// Token: 0x04007491 RID: 29841
		public Vector2D LastHall;

		// Token: 0x04007492 RID: 29842
		public int Strength;

		// Token: 0x04007493 RID: 29843
		public int Steps;

		// Token: 0x04007494 RID: 29844
		protected Vector2D OverrideStartPosition;

		// Token: 0x04007495 RID: 29845
		protected Vector2D OverrideEndPosition;
	}
}
