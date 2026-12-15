using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000897 RID: 2199
	public abstract class DungeonRoom
	{
		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060044B7 RID: 17591 RVA: 0x00656DDA File Offset: 0x00654FDA
		public bool Processed
		{
			get
			{
				return this.calculated || this.generated;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x00656DEC File Offset: 0x00654FEC
		public Point Center
		{
			get
			{
				return this.InnerBounds.Center;
			}
		}

		// Token: 0x060044B9 RID: 17593 RVA: 0x00656DF9 File Offset: 0x00654FF9
		public DungeonRoom(DungeonRoomSettings settings)
		{
			this.settings = settings;
		}

		// Token: 0x060044BA RID: 17594 RVA: 0x00656E20 File Offset: 0x00655020
		public virtual bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return (!(feature is DungeonWindow) || data.Type == DungeonType.DualDungeon) && (!(feature is DungeonPitTrap) || ((DungeonPitTrapSettings)((DungeonPitTrap)feature).settings).ConnectedRoom == this) && this.settings.StyleData.CanGenerateFeatureAt(data, this, feature, x, y);
		}

		// Token: 0x060044BB RID: 17595 RVA: 0x00656E78 File Offset: 0x00655078
		public virtual void GeneratePreHallwaysDungeonFeaturesInRoom(DungeonData data)
		{
			if ((this.settings.StyleData.Style == 4 || this.settings.StyleData.Style == 5) && this.InnerBounds.Width > 10 && this.InnerBounds.Height > 10)
			{
				DungeonUtils.GenerateSpeleothemsInArea(data, this.settings.StyleData, this.InnerBounds.Left, this.InnerBounds.Top, this.InnerBounds.Width, this.InnerBounds.Height, Math.Max(3, this.InnerBounds.Width / 3), this.settings.StyleData.BrickTileType, new int?((this.settings.OverridePaintTile >= 0 || this.settings.StyleData.TilePaintColor == null) ? this.settings.OverridePaintTile : ((int)this.settings.StyleData.TilePaintColor.Value)), -1, -1);
			}
		}

		// Token: 0x060044BC RID: 17596 RVA: 0x00656F80 File Offset: 0x00655180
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

		// Token: 0x060044BD RID: 17597 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void GenerateLateDungeonFeaturesInRoom(DungeonData data)
		{
		}

		// Token: 0x060044BE RID: 17598 RVA: 0x0065721F File Offset: 0x0065541F
		public virtual Point GetRoomCenterForDungeonFeature(DungeonData data, DungeonFeature feature)
		{
			return this.Center;
		}

		// Token: 0x060044BF RID: 17599 RVA: 0x0065721F File Offset: 0x0065541F
		public virtual Point GetRoomCenterForHallway(Vector2D otherRoomPos)
		{
			return this.Center;
		}

		// Token: 0x060044C0 RID: 17600
		public abstract void CalculateRoom(DungeonData data);

		// Token: 0x060044C1 RID: 17601 RVA: 0x00657227 File Offset: 0x00655427
		public virtual void CalculatePlatformsAndDoors(DungeonData data)
		{
			DungeonUtils.CalculatePlatformsAndDoorsOnEdgesOfRoom(data, this.InnerBounds, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, new int?(3), new int?(3));
		}

		// Token: 0x060044C2 RID: 17602 RVA: 0x0065725C File Offset: 0x0065545C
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

		// Token: 0x060044C3 RID: 17603
		public abstract bool GenerateRoom(DungeonData data);

		// Token: 0x060044C4 RID: 17604 RVA: 0x00657485 File Offset: 0x00655685
		public virtual bool TryGenerateChestInRoom(DungeonData data, DungeonGlobalBasicChests feature)
		{
			return DungeonUtils.GenerateDungeonRegularChest(data, feature, this.settings.StyleData, this.InnerBounds);
		}

		// Token: 0x060044C5 RID: 17605 RVA: 0x0065749F File Offset: 0x0065569F
		public virtual bool DualDungeons_TryGenerateBiomeChestInRoom(DungeonData data, DungeonGlobalBiomeChests feature)
		{
			return DungeonUtils.GenerateDungeonBiomeChest(data, feature, this.settings.StyleData, this.InnerBounds, true);
		}

		// Token: 0x060044C6 RID: 17606 RVA: 0x006574BA File Offset: 0x006556BA
		public virtual ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (!this.OuterBounds.Contains(x, y))
			{
				return ProtectionType.None;
			}
			return ProtectionType.Walls;
		}

		// Token: 0x060044C7 RID: 17607 RVA: 0x006574CE File Offset: 0x006556CE
		public bool IsInsideRoom(Point point)
		{
			return this.IsInsideRoom(point.X, point.Y);
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x006574E2 File Offset: 0x006556E2
		public virtual bool IsInsideRoom(int x, int y)
		{
			return this.InnerBounds.Contains(x, y);
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x006574F1 File Offset: 0x006556F1
		public virtual int GetFloodedRoomTileCount()
		{
			return this.InnerBounds.Width * this.InnerBounds.Height;
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x0065750C File Offset: 0x0065570C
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

		// Token: 0x060044CB RID: 17611 RVA: 0x001F2F6D File Offset: 0x001F116D
		public virtual int GetFurnitureCount(int defaultCount)
		{
			return defaultCount;
		}

		// Token: 0x060044CC RID: 17612 RVA: 0x00657588 File Offset: 0x00655788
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

		// Token: 0x060044CD RID: 17613 RVA: 0x00657654 File Offset: 0x00655854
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

		// Token: 0x060044CE RID: 17614 RVA: 0x00657749 File Offset: 0x00655949
		public virtual bool CanPlaceTileAt(DungeonData data, Tile tile, int tileType, int wallType, int newStyleID)
		{
			return tile.wall != 350 && !DungeonUtils.IsHigherOrEqualTieredDungeonWall(data, (int)tile.wall, wallType, newStyleID, newStyleID, false, true);
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x00657771 File Offset: 0x00655971
		public virtual bool CanRemoveTileAt(DungeonData data, Tile tile)
		{
			return tile.wall != 350;
		}

		// Token: 0x04007028 RID: 28712
		public DungeonRoomSettings settings;

		// Token: 0x04007029 RID: 28713
		public bool calculated;

		// Token: 0x0400702A RID: 28714
		public bool generated;

		// Token: 0x0400702B RID: 28715
		public DungeonBounds InnerBounds = new DungeonBounds();

		// Token: 0x0400702C RID: 28716
		public DungeonBounds OuterBounds = new DungeonBounds();
	}
}
