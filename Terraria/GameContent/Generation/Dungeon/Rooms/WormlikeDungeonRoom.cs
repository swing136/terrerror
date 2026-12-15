using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000994 RID: 2452
	public class WormlikeDungeonRoom : DungeonRoom
	{
		// Token: 0x06004AA2 RID: 19106 RVA: 0x006A4865 File Offset: 0x006A2A65
		public WormlikeDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x006A4884 File Offset: 0x006A2A84
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.WormlikeRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x006A48CC File Offset: 0x006A2ACC
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.WormlikeRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x006A4914 File Offset: 0x006A2B14
		public override int GetFloodedRoomTileCount()
		{
			return this._floodedTileCount;
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x006A491C File Offset: 0x006A2B1C
		public override void FloodRoom(byte liquidType)
		{
			if (this._innerShapeData == null || this.Positions == null)
			{
				base.FloodRoom(liquidType);
				return;
			}
			WormlikeDungeonRoomSettings wormlikeDungeonRoomSettings = (WormlikeDungeonRoomSettings)this.settings;
			WorldUtils.Gen(this.Positions[0].ToPoint(), new ModShapes.All(this._innerShapeData), Actions.Chain(new GenAction[]
			{
				new Modifiers.IsBelowHeight(base.Center.Y, true),
				new Modifiers.IsNotSolid(),
				new Actions.SetLiquid((int)liquidType, byte.MaxValue)
			}));
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x006A49A4 File Offset: 0x006A2BA4
		public override ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (this._innerShapeData == null || this._outerShapeData == null || this.Positions == null || (this.calculated && !this.OuterBounds.Contains(x, y)))
			{
				return base.GetProtectionTypeFromPoint(x, y);
			}
			Point point = this.Positions[0].ToPoint();
			if (!this._outerShapeData.Contains(x - point.X, y - point.Y))
			{
				return ProtectionType.None;
			}
			return ProtectionType.Walls;
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x006A4A1C File Offset: 0x006A2C1C
		public override bool IsInsideRoom(int x, int y)
		{
			if (this.Positions == null)
			{
				return base.IsInsideRoom(x, y);
			}
			Point point = this.Positions[0].ToPoint();
			return base.IsInsideRoom(x, y) && this._innerShapeData.Contains(x - point.X, y - point.Y);
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x006A4A74 File Offset: 0x006A2C74
		public void WormlikeRoom(DungeonData data, int i, int j, bool generating)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			WormlikeDungeonRoomSettings wormlikeDungeonRoomSettings = (WormlikeDungeonRoomSettings)this.settings;
			Point point = new Point(i, j);
			if (base.Processed)
			{
				point = this.Positions[0].ToPoint();
			}
			int num = 9 + unifiedRandom.Next(3);
			int num2 = Math.Max(4, num / 5);
			if (base.Processed)
			{
				num = this.InnerBoundsSizeMax;
				num2 = this.InnerBoundsSizeMin;
			}
			int num3 = 8;
			int num4 = num + num3;
			this.InnerBounds.SetBounds(point.X, point.Y, point.X, point.Y);
			this.OuterBounds.SetBounds(point.X, point.Y, point.X, point.Y);
			this._outerShapeData.Clear();
			this._innerShapeData.Clear();
			Vector2 vector = point.ToVector2();
			Vector2 vector2 = vector;
			List<Vector2> list = new List<Vector2>();
			vector = vector2;
			Vector2 vector3 = unifiedRandom.NextVector2CircularEdge(1f, 1f);
			Vector2 spinningpoint = vector3;
			int num5 = wormlikeDungeonRoomSettings.FirstSideIterations;
			int num6 = 0;
			for (int k = 0; k < num5; k++)
			{
				float num7 = (float)k / (float)num5;
				int num8 = (int)Utils.Lerp((double)num, (double)num2, (double)num7);
				num4 = num8 + num3;
				Point point2 = vector.ToPoint();
				this._outerShapeData.AddBounds(point2.X - num4 - (int)vector2.X, point2.Y - num4 - (int)vector2.Y, point2.X + num4 - (int)vector2.X, point2.Y + num4 - (int)vector2.Y);
				this._innerShapeData.AddBounds(point2.X - num8 - (int)vector2.X, point2.Y - num8 - (int)vector2.Y, point2.X + num8 - (int)vector2.X, point2.Y + num8 - (int)vector2.Y);
				if (!base.Processed)
				{
					list.Add(vector);
				}
				base.GenerateDungeonSquareRoom(data, this.InnerBounds, this.OuterBounds, vector.ToVector2D(), this.settings.StyleData, num8, num4, generating, generating);
				if (base.Processed)
				{
					num6++;
					if (num6 < this.Positions.Length)
					{
						vector = this.Positions[num6];
					}
				}
				else
				{
					vector += vector3;
					vector3 = spinningpoint.RotatedBy(Utils.Lerp(0.0, 1.5707963705062866, (double)num7), default(Vector2));
				}
			}
			vector = vector2;
			vector3 = spinningpoint.RotatedBy(3.1415927410125732, Vector2.Zero).RotatedByRandom(0.7853981852531433);
			spinningpoint = vector3;
			num5 = wormlikeDungeonRoomSettings.SecondSideIterations;
			for (int l = 0; l < num5; l++)
			{
				float num9 = (float)l / (float)num5;
				int num8 = (int)Utils.Lerp((double)num, (double)num2, (double)num9);
				num4 = num8 + num3;
				Point point3 = vector.ToPoint();
				this._outerShapeData.AddBounds(point3.X - num4 - (int)vector2.X, point3.Y - num4 - (int)vector2.Y, point3.X + num4 - (int)vector2.X, point3.Y + num4 - (int)vector2.Y);
				this._innerShapeData.AddBounds(point3.X - num8 - (int)vector2.X, point3.Y - num8 - (int)vector2.Y, point3.X + num8 - (int)vector2.X, point3.Y + num8 - (int)vector2.Y);
				if (!base.Processed)
				{
					list.Add(vector);
				}
				base.GenerateDungeonSquareRoom(data, this.InnerBounds, this.OuterBounds, vector.ToVector2D(), this.settings.StyleData, num8, num4, generating, generating);
				if (base.Processed)
				{
					num6++;
					if (num6 < this.Positions.Length)
					{
						vector = this.Positions[num6];
					}
				}
				else
				{
					vector += vector3;
					vector3 = spinningpoint.RotatedBy(Utils.Lerp(0.0, 1.5707963705062866, (double)num9), default(Vector2));
				}
			}
			if (!base.Processed)
			{
				this.Positions = list.ToArray<Vector2>();
			}
			this.InnerBoundsSizeMin = num2;
			this.InnerBoundsSizeMax = num;
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
			this._floodedTileCount = DungeonUtils.CalculateFloodedTileCountFromShapeData(this.InnerBounds, this._innerShapeData);
		}

		// Token: 0x04007403 RID: 29699
		private ShapeData _innerShapeData = new ShapeData();

		// Token: 0x04007404 RID: 29700
		private ShapeData _outerShapeData = new ShapeData();

		// Token: 0x04007405 RID: 29701
		private int _floodedTileCount;

		// Token: 0x04007406 RID: 29702
		public int InnerBoundsSizeMin;

		// Token: 0x04007407 RID: 29703
		public int InnerBoundsSizeMax;

		// Token: 0x04007408 RID: 29704
		public Vector2[] Positions;
	}
}
