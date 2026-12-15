using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Rooms;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020008AD RID: 2221
	public abstract class DungeonHall
	{
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x0065B5F2 File Offset: 0x006597F2
		public bool Processed
		{
			get
			{
				return this.calculated || this.generated;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x0065B604 File Offset: 0x00659804
		public Vector2D CenterPosition
		{
			get
			{
				return (this.StartPosition + this.EndPosition) / 2.0;
			}
		}

		// Token: 0x06004526 RID: 17702 RVA: 0x0065B625 File Offset: 0x00659825
		public DungeonHall(DungeonHallSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004527 RID: 17703
		public abstract void CalculateHall(DungeonData data, Vector2D startPoint, Vector2D endPoint);

		// Token: 0x06004528 RID: 17704
		public abstract void CalculatePlatformsAndDoors(DungeonData data);

		// Token: 0x06004529 RID: 17705
		public abstract void GenerateHall(DungeonData data);

		// Token: 0x0600452A RID: 17706 RVA: 0x001F2F6D File Offset: 0x001F116D
		public virtual int GetFurnitureCount(int defaultCount)
		{
			return defaultCount;
		}

		// Token: 0x0600452B RID: 17707 RVA: 0x0065B640 File Offset: 0x00659840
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

		// Token: 0x0600452C RID: 17708 RVA: 0x0065B710 File Offset: 0x00659910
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

		// Token: 0x0600452D RID: 17709 RVA: 0x0065BA88 File Offset: 0x00659C88
		public virtual bool CanPlaceTileAt(DungeonData data, Tile tile, int tileType, int tileCrackedType)
		{
			return !this.settings.CarveOnly && (!DungeonUtils.IsConsideredDungeonWall((int)tile.wall, false) || (tile.active() && !DungeonUtils.IsHigherOrEqualTieredDungeonTile(data, (int)tile.type, tileType, -1, (int)this.settings.StyleData.Style, false, false) && (int)tile.type != tileCrackedType));
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x0065BAEF File Offset: 0x00659CEF
		public virtual bool CanRemoveTileAt(DungeonData data, Tile tile, int tileCrackedType)
		{
			return !tile.active() || data.Type != DungeonType.DualDungeon || (int)tile.type != tileCrackedType;
		}

		// Token: 0x0400706F RID: 28783
		public DungeonHallSettings settings;

		// Token: 0x04007070 RID: 28784
		public bool calculated;

		// Token: 0x04007071 RID: 28785
		public bool generated;

		// Token: 0x04007072 RID: 28786
		public DungeonBounds Bounds = new DungeonBounds();

		// Token: 0x04007073 RID: 28787
		public Vector2D StartPosition;

		// Token: 0x04007074 RID: 28788
		public Vector2D EndPosition;

		// Token: 0x04007075 RID: 28789
		public Vector2D StartDirection;

		// Token: 0x04007076 RID: 28790
		public Vector2D EndDirection;

		// Token: 0x04007077 RID: 28791
		public bool CrackedBrick;
	}
}
