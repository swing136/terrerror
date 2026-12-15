using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000992 RID: 2450
	public class LivingTreeDungeonRoom : DungeonRoom
	{
		// Token: 0x06004A96 RID: 19094 RVA: 0x006A3D42 File Offset: 0x006A1F42
		public LivingTreeDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x06004A97 RID: 19095 RVA: 0x006A3D64 File Offset: 0x006A1F64
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.LivingTreeRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x06004A98 RID: 19096 RVA: 0x006A3DAC File Offset: 0x006A1FAC
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.LivingTreeRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x006A3DF4 File Offset: 0x006A1FF4
		public override int GetFloodedRoomTileCount()
		{
			return this._floodedTileCount;
		}

		// Token: 0x06004A9A RID: 19098 RVA: 0x006A3DFC File Offset: 0x006A1FFC
		public override void FloodRoom(byte liquidType)
		{
			if (this._innerShapeData == null || this.Positions == null)
			{
				base.FloodRoom(liquidType);
				return;
			}
			WormlikeDungeonRoomSettings wormlikeDungeonRoomSettings = (WormlikeDungeonRoomSettings)this.settings;
			WorldUtils.Gen(this.Positions[0], new ModShapes.All(this._innerShapeData), Actions.Chain(new GenAction[]
			{
				new Modifiers.IsBelowHeight(base.Center.Y, true),
				new Modifiers.IsNotSolid(),
				new Actions.SetLiquid((int)liquidType, byte.MaxValue)
			}));
		}

		// Token: 0x06004A9B RID: 19099 RVA: 0x006A3E80 File Offset: 0x006A2080
		public override ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (this._innerShapeData == null || this._outerShapeData == null || this.Positions == null || (this.calculated && !this.OuterBounds.Contains(x, y)))
			{
				return base.GetProtectionTypeFromPoint(x, y);
			}
			Point point = this.Positions[0];
			if (!this._outerShapeData.Contains(x - point.X, y - point.Y))
			{
				return ProtectionType.None;
			}
			return ProtectionType.Walls;
		}

		// Token: 0x06004A9C RID: 19100 RVA: 0x006A3EF4 File Offset: 0x006A20F4
		public override bool IsInsideRoom(int x, int y)
		{
			if (this.Positions == null)
			{
				return base.IsInsideRoom(x, y);
			}
			Point point = this.Positions[0];
			return base.IsInsideRoom(x, y) && this._innerShapeData.Contains(x - point.X, y - point.Y);
		}

		// Token: 0x06004A9D RID: 19101 RVA: 0x006A3F48 File Offset: 0x006A2148
		public override void GeneratePreHallwaysDungeonFeaturesInRoom(DungeonData data)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickCrackedTileType = this.settings.StyleData.BrickCrackedTileType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			if (this.settings.OverridePaintWall <= -1)
			{
				byte? wallPaintColor = this.settings.StyleData.WallPaintColor;
			}
			else
			{
				int overridePaintWall = this.settings.OverridePaintWall;
			}
			int num = (int)((float)this.InnerBounds.Height * 0.1f) + unifiedRandom.Next(4);
			int num2 = 2 + unifiedRandom.Next(2);
			int num3 = 3 + unifiedRandom.Next(4);
			Point point = new Point(this.InnerBounds.Center.X, this.InnerBounds.Top);
			UnifiedRandom genRand = unifiedRandom;
			DungeonBounds outerBounds = this.OuterBounds;
			Point startPoint = point;
			int growthLength = num;
			int branchDensity = num2;
			int leafDensity = num3;
			ushort leafType = brickCrackedTileType;
			ushort woodType = brickTileType;
			byte? b2 = b;
			int? leafPaintColor = (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null;
			b2 = b;
			DungeonUtils.GenerateHangingLeafCluster(data, genRand, outerBounds, startPoint, growthLength, branchDensity, leafDensity, leafType, woodType, leafPaintColor, (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null, true, true);
			num = (int)((float)this.InnerBounds.Height * 0.15f) + unifiedRandom.Next(5);
			num2 = 3 + unifiedRandom.Next(2);
			num3 = 4 + unifiedRandom.Next(4);
			point = new Point(this.InnerBounds.Left + 2 + unifiedRandom.Next(3), this.InnerBounds.Top);
			UnifiedRandom genRand2 = unifiedRandom;
			DungeonBounds outerBounds2 = this.OuterBounds;
			Point startPoint2 = point;
			int growthLength2 = num;
			int branchDensity2 = num2;
			int leafDensity2 = num3;
			ushort leafType2 = brickCrackedTileType;
			ushort woodType2 = brickTileType;
			b2 = b;
			int? leafPaintColor2 = (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null;
			b2 = b;
			DungeonUtils.GenerateHangingLeafCluster(data, genRand2, outerBounds2, startPoint2, growthLength2, branchDensity2, leafDensity2, leafType2, woodType2, leafPaintColor2, (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null, true, true);
			num = (int)((float)this.InnerBounds.Height * 0.15f) + unifiedRandom.Next(5);
			num2 = 3 + unifiedRandom.Next(2);
			num3 = 4 + unifiedRandom.Next(4);
			point = new Point(this.InnerBounds.Right - 2 - unifiedRandom.Next(3), this.InnerBounds.Top);
			UnifiedRandom genRand3 = unifiedRandom;
			DungeonBounds outerBounds3 = this.OuterBounds;
			Point startPoint3 = point;
			int growthLength3 = num;
			int branchDensity3 = num2;
			int leafDensity3 = num3;
			ushort leafType3 = brickCrackedTileType;
			ushort woodType3 = brickTileType;
			b2 = b;
			int? leafPaintColor3 = (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null;
			b2 = b;
			DungeonUtils.GenerateHangingLeafCluster(data, genRand3, outerBounds3, startPoint3, growthLength3, branchDensity3, leafDensity3, leafType3, woodType3, leafPaintColor3, (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null, true, true);
			base.GeneratePreHallwaysDungeonFeaturesInRoom(data);
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x006A421C File Offset: 0x006A241C
		public override void GenerateLateDungeonFeaturesInRoom(DungeonData data)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			LivingTreeDungeonRoomSettings livingTreeDungeonRoomSettings = (LivingTreeDungeonRoomSettings)this.settings;
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickCrackedTileType = this.settings.StyleData.BrickCrackedTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			for (int i = 0; i < 50; i++)
			{
				int num = unifiedRandom.Next(this.InnerBounds.Left + 1, this.InnerBounds.Right);
				int num2 = unifiedRandom.Next(this.InnerBounds.Top + 1, this.InnerBounds.Bottom);
				Point point = DungeonUtils.FirstSolid(false, new Point(num, num2), this.InnerBounds);
				num = point.X;
				num2 = point.Y - 1;
				Tile tile = Main.tile[num, num2];
				if (!tile.active() && tile.wall == brickWallType)
				{
					if (unifiedRandom.Next(2) == 0)
					{
						WorldGen.PlaceTile(num, num2, 187, true, false, -1, unifiedRandom.Next(47, 50));
					}
					else
					{
						int num3 = unifiedRandom.Next(2);
						int pileStyle = 72;
						if (num3 == 1)
						{
							pileStyle = unifiedRandom.Next(59, 62);
						}
						WorldGen.PlaceSmallPile(num, num2, pileStyle, num3, 185);
					}
				}
			}
			for (int j = 0; j < 10; j++)
			{
				int num4 = unifiedRandom.Next(this.InnerBounds.Left + 1, this.InnerBounds.Right);
				int num5 = unifiedRandom.Next(this.InnerBounds.Top + 1, this.InnerBounds.Bottom);
				Point point2 = DungeonUtils.FirstSolid(true, new Point(num4, num5), this.InnerBounds);
				num4 = point2.X;
				num5 = point2.Y + 1;
				Tile tile2 = Main.tile[num4, num5];
				Tile tile3 = Main.tile[num4, num5 - 1];
				if (!tile2.active() && tile2.wall == brickWallType && tile3.active() && tile3.type == brickCrackedTileType)
				{
					ushort type = 52;
					if (brickTileType == 383)
					{
						type = 62;
					}
					for (int k = unifiedRandom.Next(3, 12); k > 0; k--)
					{
						Tile tile4 = Main.tile[num4, num5];
						if (tile4.active())
						{
							break;
						}
						tile4.ClearTile();
						tile4.active(true);
						tile4.type = type;
						if (b != null && b.Value >= 0)
						{
							WorldGen.paintTile(num4, num5, b.Value, false, false);
						}
						num5++;
					}
				}
			}
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x006A44FC File Offset: 0x006A26FC
		public void LivingTreeRoom(DungeonData data, int i, int j, bool generating)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			LivingTreeDungeonRoomSettings livingTreeDungeonRoomSettings = (LivingTreeDungeonRoomSettings)this.settings;
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickCrackedTileType = this.settings.StyleData.BrickCrackedTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			if (this.settings.OverridePaintTile <= -1)
			{
				byte? tilePaintColor = this.settings.StyleData.TilePaintColor;
			}
			else
			{
				int overridePaintTile = this.settings.OverridePaintTile;
			}
			if (this.settings.OverridePaintWall <= -1)
			{
				byte? wallPaintColor = this.settings.StyleData.WallPaintColor;
			}
			else
			{
				int overridePaintWall = this.settings.OverridePaintWall;
			}
			List<Point> list = new List<Point>();
			Point point = new Point(i, j);
			if (this.calculated)
			{
				point = this.Positions[0];
			}
			else
			{
				list.Add(point);
			}
			Point point2 = new Point(point.X, point.Y + livingTreeDungeonRoomSettings.InnerHeight / 2);
			int num = point2.Y - livingTreeDungeonRoomSettings.InnerHeight;
			int innerWidth = livingTreeDungeonRoomSettings.InnerWidth;
			int depth = livingTreeDungeonRoomSettings.Depth;
			int num2 = innerWidth;
			int num3 = num2 + depth;
			this.OuterBounds.SetBounds(point.X, point.Y, point.X, point.Y);
			this.InnerBounds.SetBounds(point.X, point.Y, point.X, point.Y);
			this._outerShapeData.Clear();
			this._innerShapeData.Clear();
			int num4 = 1;
			while ((!base.Processed && point2.Y > num) || (base.Processed && num4 < this.Positions.Length))
			{
				this._outerShapeData.AddBounds(point2.X - num3 - point.X, point2.Y - num3 - point.Y, point2.X + num3 - point.X, point2.Y + num3 - point.Y);
				this._innerShapeData.AddBounds(point2.X - num2 - point.X, point2.Y - num2 - point.Y, point2.X + num2 - point.X, point2.Y + num2 - point.Y);
				if (!base.Processed)
				{
					list.Add(point2);
				}
				base.GenerateDungeonSquareRoom(data, this.InnerBounds, this.OuterBounds, point2.ToVector2D(), this.settings.StyleData, num2, num3, generating, generating);
				if (base.Processed)
				{
					num4++;
					if (num4 < this.Positions.Length)
					{
						point2 = this.Positions[num4];
					}
				}
				else
				{
					if (point2.Y % 4 == 0)
					{
						point2.X += ((unifiedRandom.Next(2) == 0) ? -1 : 1);
					}
					point2.Y--;
				}
			}
			if (!base.Processed)
			{
				this.Positions = list.ToArray<Point>();
			}
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
			this._floodedTileCount = DungeonUtils.CalculateFloodedTileCountFromShapeData(this.InnerBounds, this._innerShapeData);
		}

		// Token: 0x040073FD RID: 29693
		private ShapeData _innerShapeData = new ShapeData();

		// Token: 0x040073FE RID: 29694
		private ShapeData _outerShapeData = new ShapeData();

		// Token: 0x040073FF RID: 29695
		private int _floodedTileCount;

		// Token: 0x04007400 RID: 29696
		public Point[] Positions;
	}
}
