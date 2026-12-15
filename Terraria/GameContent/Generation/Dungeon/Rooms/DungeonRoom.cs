using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200099E RID: 2462
	public abstract class DungeonRoom
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06004AC2 RID: 19138 RVA: 0x006A57B6 File Offset: 0x006A39B6
		public bool Processed
		{
			get
			{
				return this.calculated || this.generated;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06004AC3 RID: 19139 RVA: 0x006A57C8 File Offset: 0x006A39C8
		public Point Center
		{
			get
			{
				return this.InnerBounds.Center;
			}
		}

		// Token: 0x06004AC4 RID: 19140 RVA: 0x006A57D5 File Offset: 0x006A39D5
		public DungeonRoom(DungeonRoomSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x006A57FC File Offset: 0x006A39FC
		public virtual bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return (!(feature is DungeonWindow) || data.Type == DungeonType.DualDungeon) && (!(feature is DungeonPitTrap) || ((DungeonPitTrapSettings)((DungeonPitTrap)feature).settings).ConnectedRoom == this) && this.settings.StyleData.CanGenerateFeatureAt(data, this, feature, x, y);
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x006A5854 File Offset: 0x006A3A54
		public virtual void GeneratePreHallwaysDungeonFeaturesInRoom(DungeonData data)
		{
			if ((this.settings.StyleData.Style == 4 || this.settings.StyleData.Style == 5) && this.InnerBounds.Width > 10 && this.InnerBounds.Height > 10)
			{
				DungeonUtils.GenerateSpeleothemsInArea(data, this.settings.StyleData, this.InnerBounds.Left, this.InnerBounds.Top, this.InnerBounds.Width, this.InnerBounds.Height, Math.Max(3, this.InnerBounds.Width / 3), this.settings.StyleData.BrickTileType, new int?((this.settings.OverridePaintTile >= 0 || this.settings.StyleData.TilePaintColor == null) ? this.settings.OverridePaintTile : ((int)this.settings.StyleData.TilePaintColor.Value)), -1, -1);
			}
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x006A595C File Offset: 0x006A3B5C
		public virtual void GenerateEarlyDungeonFeaturesInRoom(DungeonData data)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			if (data.Type != DungeonType.DualDungeon)
			{
				return;
			}
			if (unifiedRandom.Next(3) == 0)
			{
				DungeonWindowBasicSettings dungeonWindowBasicSettings = new DungeonWindowBasicSettings
				{
					Style = this.settings.StyleData,
					Closed = ((double)this.InnerBounds.Bottom > Main.worldSurface)
				};
				int width = this.InnerBounds.Width;
				int height = this.InnerBounds.Height;
				bool flag = true;
				int num = unifiedRandom.Next(3);
				if (num >= 1 && num <= 2 && (width <= 36 || height <= 15))
				{
					num = 0;
				}
				if (num == 0 && (width <= 14 || height <= 10))
				{
					flag = false;
				}
				if (flag)
				{
					Point point = this.InnerBounds.Center;
					if (num == 0 || num - 1 > 1)
					{
						int num2 = Math.Max(3, this.InnerBounds.Width / 3);
						if (num2 % 2 == 0)
						{
							num2++;
						}
						dungeonWindowBasicSettings.Width = Math.Max(3, num2);
						dungeonWindowBasicSettings.Height = Math.Max(5, this.InnerBounds.Height / 3);
						DungeonWindow dungeonWindow = new DungeonWindowBasic(dungeonWindowBasicSettings);
						point = this.GetRoomCenterForDungeonFeature(data, dungeonWindow);
						if (this.CanGenerateFeatureAt(data, dungeonWindow, point.X, point.Y))
						{
							dungeonWindow.GenerateFeature(data, point.X, point.Y);
						}
					}
					else
					{
						int num2 = Math.Min(7, Math.Max(3, this.InnerBounds.Width / 5));
						if (num2 % 2 == 0)
						{
							num2++;
						}
						dungeonWindowBasicSettings.Width = Math.Max(3, num2);
						dungeonWindowBasicSettings.Height = Math.Max(5, this.InnerBounds.Height / 3);
						DungeonWindow dungeonWindow = new DungeonWindowBasic(dungeonWindowBasicSettings);
						point = this.GetRoomCenterForDungeonFeature(data, dungeonWindow);
						if (this.CanGenerateFeatureAt(data, dungeonWindow, point.X, point.Y))
						{
							dungeonWindow.GenerateFeature(data, point.X, point.Y);
						}
						dungeonWindowBasicSettings.Height -= 2;
						dungeonWindow = new DungeonWindowBasic(dungeonWindowBasicSettings);
						if (this.CanGenerateFeatureAt(data, dungeonWindow, point.X - num2 - 2, point.Y))
						{
							dungeonWindow.GenerateFeature(data, point.X - num2 - 2, point.Y);
						}
						dungeonWindow = new DungeonWindowBasic(dungeonWindowBasicSettings);
						if (this.CanGenerateFeatureAt(data, dungeonWindow, point.X + num2 + 2, point.Y))
						{
							dungeonWindow.GenerateFeature(data, point.X + num2 + 2, point.Y);
						}
					}
				}
			}
			int liquidType = this.settings.StyleData.LiquidType;
			if (liquidType >= 0)
			{
				this.FloodRoom((byte)liquidType);
			}
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void GenerateLateDungeonFeaturesInRoom(DungeonData data)
		{
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x006A5BFB File Offset: 0x006A3DFB
		public virtual Point GetRoomCenterForDungeonFeature(DungeonData data, DungeonFeature feature)
		{
			return this.Center;
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x006A5BFB File Offset: 0x006A3DFB
		public virtual Point GetRoomCenterForHallway(Vector2D otherRoomPos)
		{
			return this.Center;
		}

		// Token: 0x06004ACB RID: 19147
		public abstract void CalculateRoom(DungeonData data);

		// Token: 0x06004ACC RID: 19148 RVA: 0x006A5C03 File Offset: 0x006A3E03
		public virtual void CalculatePlatformsAndDoors(DungeonData data)
		{
			DungeonUtils.CalculatePlatformsAndDoorsOnEdgesOfRoom(data, this.InnerBounds, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, new int?(3), new int?(3));
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x006A5C38 File Offset: 0x006A3E38
		public virtual ConnectionPointQuality GetHallwayConnectionPoint(Vector2D otherRoomPos, out Vector2D connectionPoint)
		{
			if (this.settings.HallwayConnectionPointOverride != null)
			{
				ConnectionPointQuality result = this.settings.HallwayConnectionPointOverride(this, otherRoomPos, out connectionPoint);
				if (this.settings.HallwayPointAdjuster != null)
				{
					Vector2D vector2D = (otherRoomPos - connectionPoint).SafeNormalize(Vector2D.UnitX);
					connectionPoint -= vector2D * (double)this.settings.HallwayPointAdjuster.Value;
				}
				return result;
			}
			connectionPoint = this.GetRoomCenterForHallway(otherRoomPos);
			Vector2D vector2D2 = (otherRoomPos - connectionPoint).SafeNormalize(Vector2D.UnitX);
			if (-0.5 < vector2D2.Y && vector2D2.Y < 0.7 && WorldGen.genRand.Next(2) == 0)
			{
				while (this.IsInsideRoom(connectionPoint.ToPoint()))
				{
					connectionPoint.Y += 1.0;
				}
				connectionPoint.Y -= 3.0;
			}
			else if (-0.7 < vector2D2.Y && vector2D2.Y < 0.5 && WorldGen.genRand.Next(3) == 0)
			{
				while (this.IsInsideRoom(connectionPoint.ToPoint()))
				{
					connectionPoint.Y -= 1.0;
				}
				connectionPoint.Y += 3.0;
			}
			else
			{
				connectionPoint += WorldGen.genRand.NextVector2DCircularEdge(4.0, 4.0);
			}
			vector2D2 = (otherRoomPos - connectionPoint).SafeNormalize(Vector2D.UnitX);
			while (this.IsInsideRoom(connectionPoint.ToPoint()))
			{
				connectionPoint += vector2D2;
			}
			if (this.settings.HallwayPointAdjuster != null)
			{
				connectionPoint -= vector2D2 * (double)this.settings.HallwayPointAdjuster.Value;
			}
			return ConnectionPointQuality.Good;
		}

		// Token: 0x06004ACE RID: 19150
		public abstract bool GenerateRoom(DungeonData data);

		// Token: 0x06004ACF RID: 19151 RVA: 0x006A5E61 File Offset: 0x006A4061
		public virtual bool TryGenerateChestInRoom(DungeonData data, DungeonGlobalBasicChests feature)
		{
			return DungeonUtils.GenerateDungeonRegularChest(data, feature, this.settings.StyleData, this.InnerBounds);
		}

		// Token: 0x06004AD0 RID: 19152 RVA: 0x006A5E7B File Offset: 0x006A407B
		public virtual bool DualDungeons_TryGenerateBiomeChestInRoom(DungeonData data, DungeonGlobalBiomeChests feature)
		{
			return DungeonUtils.GenerateDungeonBiomeChest(data, feature, this.settings.StyleData, this.InnerBounds, true);
		}

		// Token: 0x06004AD1 RID: 19153 RVA: 0x006A5E96 File Offset: 0x006A4096
		public virtual ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (!this.OuterBounds.Contains(x, y))
			{
				return ProtectionType.None;
			}
			return ProtectionType.Walls;
		}

		// Token: 0x06004AD2 RID: 19154 RVA: 0x006A5EAA File Offset: 0x006A40AA
		public bool IsInsideRoom(Point point)
		{
			return this.IsInsideRoom(point.X, point.Y);
		}

		// Token: 0x06004AD3 RID: 19155 RVA: 0x006A5EBE File Offset: 0x006A40BE
		public virtual bool IsInsideRoom(int x, int y)
		{
			return this.InnerBounds.Contains(x, y);
		}

		// Token: 0x06004AD4 RID: 19156 RVA: 0x006A5ECD File Offset: 0x006A40CD
		public virtual int GetFloodedRoomTileCount()
		{
			return this.InnerBounds.Width * this.InnerBounds.Height;
		}

		// Token: 0x06004AD5 RID: 19157 RVA: 0x006A5EE8 File Offset: 0x006A40E8
		public virtual void FloodRoom(byte liquidType)
		{
			for (int i = this.InnerBounds.Left; i <= this.InnerBounds.Right; i++)
			{
				for (int j = this.InnerBounds.Center.Y; j <= this.InnerBounds.Bottom; j++)
				{
					Tile tile = Main.tile[i, j];
					if (!tile.active())
					{
						tile.liquid = byte.MaxValue;
						tile.liquidType((int)liquidType);
					}
				}
			}
		}

		// Token: 0x06004AD6 RID: 19158 RVA: 0x0020C069 File Offset: 0x0020A269
		public virtual int GetFurnitureCount(int defaultCount)
		{
			return defaultCount;
		}

		// Token: 0x06004AD7 RID: 19159 RVA: 0x006A5F64 File Offset: 0x006A4164
		public void GenerateDungeonSquareRoom(DungeonData data, DungeonBounds innerBounds, DungeonBounds outerBounds, Vector2D currentPoint, DungeonGenerationStyleData styleData, int innerBoundsSize, int totalBoundsSize, bool genTiles = true, bool genWalls = true)
		{
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : styleData.TilePaintColor;
			byte? b2 = (this.settings.OverridePaintWall > -1) ? new byte?((byte)this.settings.OverridePaintWall) : styleData.WallPaintColor;
			ushort brickTileType = styleData.BrickTileType;
			ushort brickWallType = styleData.BrickWallType;
			int style = (int)styleData.Style;
			byte? b3 = b;
			int? tilePaint = (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null;
			b3 = b2;
			this.GenerateDungeonSquareRoom(data, innerBounds, outerBounds, currentPoint, brickTileType, brickWallType, style, tilePaint, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null, innerBoundsSize, totalBoundsSize, genTiles, genWalls);
		}

		// Token: 0x06004AD8 RID: 19160 RVA: 0x006A6030 File Offset: 0x006A4230
		public void GenerateDungeonSquareRoom(DungeonData data, DungeonBounds innerBounds, DungeonBounds outerBounds, Vector2D currentPoint, ushort tileType, ushort wallType, int newStyleID, int? tilePaint, int? wallPaint, int innerBoundsSize, int totalBoundsSize, bool genTiles = true, bool genWalls = true)
		{
			for (int i = -totalBoundsSize; i <= totalBoundsSize; i++)
			{
				int num = (int)currentPoint.X + i;
				int j = -totalBoundsSize;
				while (j <= totalBoundsSize)
				{
					int num2 = (int)currentPoint.Y + j;
					Tile tile = Main.tile[num, num2];
					if (Math.Abs(i) <= innerBoundsSize && Math.Abs(j) <= innerBoundsSize)
					{
						innerBounds.UpdateBounds(num, num2);
						if (this.CanRemoveTileAt(data, tile))
						{
							if (genWalls)
							{
								DungeonUtils.ChangeWallType(tile, wallType, true, wallPaint);
								goto IL_C8;
							}
							goto IL_C8;
						}
					}
					else
					{
						outerBounds.UpdateBounds(num, num2);
						if (!this.CanPlaceTileAt(data, tile, (int)tileType, (int)wallType, newStyleID))
						{
							goto IL_C8;
						}
						bool flag = genWalls && i > -totalBoundsSize && i < totalBoundsSize && j > -totalBoundsSize && j < totalBoundsSize;
						if (genTiles)
						{
							DungeonUtils.ChangeTileType(tile, tileType, flag, tilePaint);
						}
						if (flag)
						{
							DungeonUtils.ChangeWallType(tile, wallType, false, wallPaint);
							goto IL_C8;
						}
						goto IL_C8;
					}
					IL_D0:
					j++;
					continue;
					IL_C8:
					tile.liquid = 0;
					goto IL_D0;
				}
			}
		}

		// Token: 0x06004AD9 RID: 19161 RVA: 0x006A6125 File Offset: 0x006A4325
		public virtual bool CanPlaceTileAt(DungeonData data, Tile tile, int tileType, int wallType, int newStyleID)
		{
			return tile.wall != 350 && !DungeonUtils.IsHigherOrEqualTieredDungeonWall(data, (int)tile.wall, wallType, newStyleID, newStyleID, false, true);
		}

		// Token: 0x06004ADA RID: 19162 RVA: 0x006A614D File Offset: 0x006A434D
		public virtual bool CanRemoveTileAt(DungeonData data, Tile tile)
		{
			return tile.wall != 350;
		}

		// Token: 0x0400743F RID: 29759
		public DungeonRoomSettings settings;

		// Token: 0x04007440 RID: 29760
		public bool calculated;

		// Token: 0x04007441 RID: 29761
		public bool generated;

		// Token: 0x04007442 RID: 29762
		public DungeonBounds InnerBounds = new DungeonBounds();

		// Token: 0x04007443 RID: 29763
		public DungeonBounds OuterBounds = new DungeonBounds();
	}
}
