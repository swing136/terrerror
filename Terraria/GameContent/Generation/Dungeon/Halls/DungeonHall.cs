using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020009B4 RID: 2484
	public abstract class DungeonHall
	{
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06004B2F RID: 19247 RVA: 0x006A9FCE File Offset: 0x006A81CE
		public bool Processed
		{
			get
			{
				return this.calculated || this.generated;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06004B30 RID: 19248 RVA: 0x006A9FE0 File Offset: 0x006A81E0
		public Vector2D CenterPosition
		{
			get
			{
				return (this.StartPosition + this.EndPosition) / 2.0;
			}
		}

		// Token: 0x06004B31 RID: 19249 RVA: 0x006AA001 File Offset: 0x006A8201
		public DungeonHall(DungeonHallSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004B32 RID: 19250
		public abstract void CalculateHall(DungeonData data, Vector2D startPoint, Vector2D endPoint);

		// Token: 0x06004B33 RID: 19251
		public abstract void CalculatePlatformsAndDoors(DungeonData data);

		// Token: 0x06004B34 RID: 19252
		public abstract void GenerateHall(DungeonData data);

		// Token: 0x06004B35 RID: 19253 RVA: 0x0020C069 File Offset: 0x0020A269
		public virtual int GetFurnitureCount(int defaultCount)
		{
			return defaultCount;
		}

		// Token: 0x06004B36 RID: 19254 RVA: 0x006AA01C File Offset: 0x006A821C
		public void AddExtraPlatformsIfNeeded(DungeonData data)
		{
			if (data.Type != DungeonType.DualDungeon)
			{
				return;
			}
			float num = 0.65f;
			int num2 = 20;
			double num3 = this.StartPosition.Distance(this.EndPosition);
			float num4 = (float)num2;
			Vector2 vector = this.StartPosition.ToVector2();
			Vector2 vector2 = this.EndPosition.ToVector2();
			Vector2 vector3 = (vector2 - vector).SafeNormalize(Vector2.Zero);
			if (vector3.Y < num && vector3.Y > -num)
			{
				return;
			}
			while ((double)num4 < num3)
			{
				Vector2 v = Vector2.Lerp(vector, vector2, (float)((double)num4 / num3));
				DungeonUtils.CalculatePlatformAndDoorsOnHallway(data, v.ToVector2D(), (double)vector3.Y, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, 0.1);
				num4 += (float)num2;
			}
		}

		// Token: 0x06004B37 RID: 19255 RVA: 0x006AA0EC File Offset: 0x006A82EC
		public void GenerateDungeonSquareHall(DungeonData data, List<DungeonRoom> roomsInArea, Vector2D currentPoint, DungeonGenerationStyleData styleData, int innerBoundsSize, int outerBoundsSize, bool placeOverProtectedBricks = false, bool crackedBricks = false, bool clearPaintFirst = false)
		{
			ushort brickTileType = styleData.BrickTileType;
			ushort brickCrackedTileType = styleData.BrickCrackedTileType;
			ushort brickWallType = styleData.BrickWallType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			byte? b2 = (this.settings.OverridePaintWall > -1) ? new byte?((byte)this.settings.OverridePaintWall) : this.settings.StyleData.WallPaintColor;
			int num = innerBoundsSize + outerBoundsSize;
			for (int i = -num; i <= num; i++)
			{
				int num2 = (int)currentPoint.X + i;
				for (int j = -num; j <= num; j++)
				{
					int num3 = (int)currentPoint.Y + j;
					bool flag = true;
					bool flag2 = true;
					ProtectionType highestProtectionTypeFromPoint = DungeonUtils.GetHighestProtectionTypeFromPoint(num2, num3, roomsInArea);
					if (highestProtectionTypeFromPoint != ProtectionType.TilesAndWalls)
					{
						if (highestProtectionTypeFromPoint == ProtectionType.Tiles)
						{
							flag = false;
						}
						if (highestProtectionTypeFromPoint == ProtectionType.Walls && DungeonUtils.IsConsideredDungeonWall((int)Main.tile[num2, num3].wall, false))
						{
							flag2 = false;
						}
						Tile tile = Main.tile[num2, num3];
						if (Math.Abs(i) <= innerBoundsSize && Math.Abs(j) <= innerBoundsSize)
						{
							if (!this.CanRemoveTileAt(data, tile, (int)brickCrackedTileType))
							{
								goto IL_34D;
							}
							if (crackedBricks)
							{
								if ((tile.active() || !DungeonUtils.IsConsideredDungeonWall((int)tile.wall, false)) && num3 < Main.UnderworldLayer)
								{
									if (this.settings.CarveOnly)
									{
										tile.ClearTile();
									}
									else
									{
										if (flag)
										{
											tile.ClearTile();
										}
										if (flag2)
										{
											tile.wall = 0;
										}
										if (flag2)
										{
											if (clearPaintFirst)
											{
												WorldGen.paintWall(num2, num3, 0, false, false);
											}
											Tile tile2 = tile;
											ushort wallType = brickWallType;
											bool resetTile = false;
											byte? b3 = b2;
											DungeonUtils.ChangeWallType(tile2, wallType, resetTile, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
										}
										if (flag)
										{
											if (clearPaintFirst)
											{
												WorldGen.paintTile(num2, num3, 0, false, false);
											}
											Tile tile3 = tile;
											ushort tileType = brickCrackedTileType;
											bool resetTile2 = false;
											byte? b3 = b;
											DungeonUtils.ChangeTileType(tile3, tileType, resetTile2, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
										}
									}
								}
							}
							else
							{
								tile.ClearTile();
								if (!this.settings.CarveOnly && flag2)
								{
									if (clearPaintFirst)
									{
										WorldGen.paintWall(num2, num3, 0, false, false);
									}
									Tile tile4 = tile;
									ushort wallType2 = brickWallType;
									bool resetTile3 = false;
									byte? b3 = b2;
									DungeonUtils.ChangeWallType(tile4, wallType2, resetTile3, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
								}
							}
						}
						else if (this.CanPlaceTileAt(data, tile, (int)brickTileType, (int)brickCrackedTileType))
						{
							if (flag)
							{
								tile.ClearTile();
							}
							if (flag2)
							{
								tile.wall = 0;
							}
							if (flag)
							{
								if (clearPaintFirst)
								{
									WorldGen.paintTile(num2, num3, 0, false, false);
								}
								Tile tile5 = tile;
								ushort tileType2 = brickTileType;
								bool resetTile4 = false;
								byte? b3 = b;
								DungeonUtils.ChangeTileType(tile5, tileType2, resetTile4, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							}
							if (flag2 && i > -num && i < num && j > -num && j < num)
							{
								if (clearPaintFirst)
								{
									WorldGen.paintWall(num2, num3, 0, false, false);
								}
								Tile tile6 = tile;
								ushort wallType3 = brickWallType;
								bool resetTile5 = false;
								byte? b3 = b2;
								DungeonUtils.ChangeWallType(tile6, wallType3, resetTile5, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							}
						}
						tile.liquid = 0;
					}
					IL_34D:;
				}
			}
		}

		// Token: 0x06004B38 RID: 19256 RVA: 0x006AA464 File Offset: 0x006A8664
		public virtual bool CanPlaceTileAt(DungeonData data, Tile tile, int tileType, int tileCrackedType)
		{
			return !this.settings.CarveOnly && (!DungeonUtils.IsConsideredDungeonWall((int)tile.wall, false) || (tile.active() && !DungeonUtils.IsHigherOrEqualTieredDungeonTile(data, (int)tile.type, tileType, -1, (int)this.settings.StyleData.Style, false, false) && (int)tile.type != tileCrackedType));
		}

		// Token: 0x06004B39 RID: 19257 RVA: 0x006AA4CB File Offset: 0x006A86CB
		public virtual bool CanRemoveTileAt(DungeonData data, Tile tile, int tileCrackedType)
		{
			return !tile.active() || data.Type != DungeonType.DualDungeon || (int)tile.type != tileCrackedType;
		}

		// Token: 0x04007486 RID: 29830
		public DungeonHallSettings settings;

		// Token: 0x04007487 RID: 29831
		public bool calculated;

		// Token: 0x04007488 RID: 29832
		public bool generated;

		// Token: 0x04007489 RID: 29833
		public DungeonBounds Bounds = new DungeonBounds();

		// Token: 0x0400748A RID: 29834
		public Vector2D StartPosition;

		// Token: 0x0400748B RID: 29835
		public Vector2D EndPosition;

		// Token: 0x0400748C RID: 29836
		public Vector2D StartDirection;

		// Token: 0x0400748D RID: 29837
		public Vector2D EndDirection;

		// Token: 0x0400748E RID: 29838
		public bool CrackedBrick;
	}
}
