using System;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000890 RID: 2192
	public class GenShapeDungeonRoom : DungeonRoom
	{
		// Token: 0x060044A1 RID: 17569 RVA: 0x00656560 File Offset: 0x00654760
		public GenShapeDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
			GenShapeDungeonRoomSettings genShapeDungeonRoomSettings = (GenShapeDungeonRoomSettings)settings;
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x00656588 File Offset: 0x00654788
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.GenShapeRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x006565D0 File Offset: 0x006547D0
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.GenShapeRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x00656618 File Offset: 0x00654818
		public override bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			GenShapeType shapeType = ((GenShapeDungeonRoomSettings)this.settings).ShapeType;
			return (shapeType - GenShapeType.Hourglass > 1 || !(feature is DungeonWindow)) && base.CanGenerateFeatureAt(data, feature, x, y);
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x00656654 File Offset: 0x00654854
		public override void GenerateEarlyDungeonFeaturesInRoom(DungeonData data)
		{
			GenShapeDungeonRoomSettings genShapeDungeonRoomSettings = (GenShapeDungeonRoomSettings)this.settings;
			if (genShapeDungeonRoomSettings.ShapeType == GenShapeType.Doughnut)
			{
				byte? paintID = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
				DungeonShapes.CircleRoom circleRoom = (DungeonShapes.CircleRoom)genShapeDungeonRoomSettings.InnerShape;
				Actions.SetTilePaint setTilePaint = new Actions.SetTilePaint(paintID);
				DungeonShapes.CircleRoom shape = new DungeonShapes.CircleRoom(Math.Max(1, circleRoom.HorizontalRadius / 2), Math.Max(1, circleRoom.VerticalRadius / 2));
				WorldUtils.Gen(this.InnerBounds.Center, shape, Actions.Chain(new GenAction[]
				{
					new Actions.ClearTile(false),
					new Actions.SetTile(genShapeDungeonRoomSettings.StyleData.BrickTileType, false, false, false),
					setTilePaint
				}));
			}
			base.GenerateEarlyDungeonFeaturesInRoom(data);
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x00656728 File Offset: 0x00654928
		public override Point GetRoomCenterForDungeonFeature(DungeonData data, DungeonFeature feature)
		{
			GenShapeDungeonRoomSettings genShapeDungeonRoomSettings = (GenShapeDungeonRoomSettings)this.settings;
			Point roomCenterForDungeonFeature = base.GetRoomCenterForDungeonFeature(data, feature);
			if (feature is DungeonWindow && genShapeDungeonRoomSettings.ShapeType == GenShapeType.Mound)
			{
				roomCenterForDungeonFeature.Y += this.InnerBounds.Height / 5;
			}
			return roomCenterForDungeonFeature;
		}

		// Token: 0x060044A7 RID: 17575 RVA: 0x00656774 File Offset: 0x00654974
		public override Point GetRoomCenterForHallway(Vector2D otherRoomPos)
		{
			DungeonRoomSettings dungeonRoomSettings = (GenShapeDungeonRoomSettings)this.settings;
			Vector2D vector2D = base.GetRoomCenterForHallway(otherRoomPos).ToVector2D();
			Vector2D vector2D2 = Vector2D.UnitX;
			DungeonRoomType roomType = dungeonRoomSettings.RoomType;
			if (roomType != DungeonRoomType.GenShapeDoughnut)
			{
				return vector2D.ToPoint();
			}
			vector2D2 = (otherRoomPos - vector2D).SafeNormalize(Vector2D.UnitX);
			Point result = (vector2D + vector2D2 * (double)(this.InnerBounds.Size / 2)).ToPoint();
			result.X = (int)(vector2D.X + vector2D2.X * (double)(this.InnerBounds.Width / 2));
			result.Y = (int)(vector2D.Y + vector2D2.Y * (double)(this.InnerBounds.Height / 2));
			return result;
		}

		// Token: 0x060044A8 RID: 17576 RVA: 0x0065682C File Offset: 0x00654A2C
		public override int GetFloodedRoomTileCount()
		{
			return this._floodedTileCount;
		}

		// Token: 0x060044A9 RID: 17577 RVA: 0x00656834 File Offset: 0x00654A34
		public override void FloodRoom(byte liquidType)
		{
			GenShapeDungeonRoomSettings genShapeDungeonRoomSettings = (GenShapeDungeonRoomSettings)this.settings;
			WorldUtils.Gen(this.InnerBounds.Center, genShapeDungeonRoomSettings.InnerShape, Actions.Chain(new GenAction[]
			{
				new Modifiers.IsBelowHeight(this.InnerBounds.Center.Y, true),
				new Modifiers.IsNotSolid(),
				new Actions.SetLiquid((int)liquidType, byte.MaxValue)
			}));
		}

		// Token: 0x060044AA RID: 17578 RVA: 0x006568A0 File Offset: 0x00654AA0
		public override ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (this._innerShapeData == null || this._outerShapeData == null || (this.calculated && !this.OuterBounds.Contains(x, y)))
			{
				return base.GetProtectionTypeFromPoint(x, y);
			}
			if (!this._outerShapeData.Contains(x - base.Center.X, y - base.Center.Y))
			{
				return ProtectionType.None;
			}
			return ProtectionType.Walls;
		}

		// Token: 0x060044AB RID: 17579 RVA: 0x00656907 File Offset: 0x00654B07
		public override bool IsInsideRoom(int x, int y)
		{
			return base.IsInsideRoom(x, y) && this._innerShapeData.Contains(x - base.Center.X, y - base.Center.Y);
		}

		// Token: 0x060044AC RID: 17580 RVA: 0x0065693C File Offset: 0x00654B3C
		public void GenShapeRoom(DungeonData data, int i, int j, bool generating)
		{
			new UnifiedRandom(this.settings.RandomSeed);
			GenShapeDungeonRoomSettings genShapeDungeonRoomSettings = (GenShapeDungeonRoomSettings)this.settings;
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			byte? paintID = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			byte? paintID2 = (this.settings.OverridePaintWall > -1) ? new byte?((byte)this.settings.OverridePaintWall) : this.settings.StyleData.WallPaintColor;
			Vector2D vector2D;
			vector2D..ctor((double)i, (double)j);
			if (base.Processed)
			{
				vector2D = base.Center;
			}
			this.InnerBounds.SetBounds((int)vector2D.X, (int)vector2D.Y, (int)vector2D.X, (int)vector2D.Y);
			this.OuterBounds.SetBounds((int)vector2D.X, (int)vector2D.Y, (int)vector2D.X, (int)vector2D.Y);
			Actions.SetTilePaint setTilePaint = new Actions.SetTilePaint(paintID);
			Actions.SetWallPaint setWallPaint = new Actions.SetWallPaint(paintID2);
			WorldUtils.Gen(vector2D.ToPoint(), genShapeDungeonRoomSettings.OuterShape, Actions.Chain(new GenAction[]
			{
				new Modifiers.Expand(1),
				new Actions.UpdateBounds(data.dungeonBounds).Output(this._outerShapeData),
				new Actions.UpdateBounds(this.OuterBounds),
				new Modifiers.Conditions(new GenCondition[]
				{
					new Conditions.BoolCheck(generating)
				}),
				new Actions.ClearTile(false),
				new Actions.SetTile(brickTileType, false, false, false),
				setTilePaint
			}));
			if (generating)
			{
				WorldUtils.Gen(vector2D.ToPoint(), genShapeDungeonRoomSettings.OuterShape, Actions.Chain(new GenAction[]
				{
					new Actions.SetWall(brickWallType, false, false, false),
					setWallPaint
				}));
			}
			WorldUtils.Gen(vector2D.ToPoint(), genShapeDungeonRoomSettings.InnerShape, Actions.Chain(new GenAction[]
			{
				new Actions.UpdateBounds(data.dungeonBounds).Output(this._innerShapeData),
				new Actions.UpdateBounds(this.InnerBounds),
				new Modifiers.Conditions(new GenCondition[]
				{
					new Conditions.BoolCheck(generating)
				}),
				new Actions.Clear(),
				new Actions.SetWall(brickWallType, false, false, false),
				setWallPaint
			}));
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
			this._floodedTileCount = DungeonUtils.CalculateFloodedTileCountFromShapeData(this.InnerBounds, this._innerShapeData);
		}

		// Token: 0x04006FFC RID: 28668
		private ShapeData _innerShapeData = new ShapeData();

		// Token: 0x04006FFD RID: 28669
		private ShapeData _outerShapeData = new ShapeData();

		// Token: 0x04006FFE RID: 28670
		private int _floodedTileCount;
	}
}
