using System;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000899 RID: 2201
	public class LegacyDungeonRoom : DungeonRoom
	{
		// Token: 0x060044D1 RID: 17617 RVA: 0x0065778B File Offset: 0x0065598B
		public LegacyDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x006577AC File Offset: 0x006559AC
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.LegacyRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x006577F4 File Offset: 0x006559F4
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.LegacyRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x0065783C File Offset: 0x00655A3C
		public override int GetFloodedRoomTileCount()
		{
			return this._floodedTileCount;
		}

		// Token: 0x060044D5 RID: 17621 RVA: 0x00657844 File Offset: 0x00655A44
		public override void FloodRoom(byte liquidType)
		{
			if (!this.generated || this._innerShapeData == null)
			{
				return;
			}
			WorldUtils.Gen(this.StartPosition.ToPoint(), new ModShapes.All(this._innerShapeData), Actions.Chain(new GenAction[]
			{
				new Modifiers.IsBelowHeight(this.InnerBounds.Center.Y, true),
				new Modifiers.IsNotSolid(),
				new Actions.SetLiquid((int)liquidType, byte.MaxValue)
			}));
		}

		// Token: 0x060044D6 RID: 17622 RVA: 0x006578B8 File Offset: 0x00655AB8
		public override ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (this._innerShapeData == null || this._outerShapeData == null || (this.calculated && !this.OuterBounds.Contains(x, y)))
			{
				return base.GetProtectionTypeFromPoint(x, y);
			}
			if (!this._outerShapeData.Contains(x - (int)this.StartPosition.X, y - (int)this.StartPosition.Y))
			{
				return ProtectionType.None;
			}
			return ProtectionType.Walls;
		}

		// Token: 0x060044D7 RID: 17623 RVA: 0x00657921 File Offset: 0x00655B21
		public override bool IsInsideRoom(int x, int y)
		{
			return base.IsInsideRoom(x, y) && this._innerShapeData.Contains(x - (int)this.StartPosition.X, y - (int)this.StartPosition.Y);
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x00657958 File Offset: 0x00655B58
		public override bool TryGenerateChestInRoom(DungeonData data, DungeonGlobalBasicChests feature)
		{
			Vector2D endPosition = this.EndPosition;
			int num = (int)((float)this.Strength * 0.4f);
			return DungeonUtils.GenerateDungeonRegularChest(data, feature, this.settings.StyleData, (int)endPosition.X - num, (int)endPosition.Y - num, (int)endPosition.X + num, (int)endPosition.Y + num);
		}

		// Token: 0x060044D9 RID: 17625 RVA: 0x006579B4 File Offset: 0x00655BB4
		public override bool DualDungeons_TryGenerateBiomeChestInRoom(DungeonData data, DungeonGlobalBiomeChests feature)
		{
			Vector2D endPosition = this.EndPosition;
			int num = (int)((float)this.Strength * 0.4f);
			return DungeonUtils.GenerateDungeonBiomeChest(data, feature, this.settings.StyleData, (int)endPosition.X - num, (int)endPosition.Y - num, (int)endPosition.X + num, (int)endPosition.Y + num, true);
		}

		// Token: 0x060044DA RID: 17626 RVA: 0x00657A10 File Offset: 0x00655C10
		public void LegacyRoom(DungeonData data, int i, int j, bool generating)
		{
			LegacyDungeonRoomSettings legacyDungeonRoomSettings = (LegacyDungeonRoomSettings)this.settings;
			UnifiedRandom unifiedRandom = new UnifiedRandom(legacyDungeonRoomSettings.RandomSeed);
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			byte? b2 = (this.settings.OverridePaintWall > -1) ? new byte?((byte)this.settings.OverridePaintWall) : this.settings.StyleData.WallPaintColor;
			double num = data.roomStrengthScalar;
			if (legacyDungeonRoomSettings.StartingRoom)
			{
				num = 1.0;
			}
			double num2 = (double)((int)(15.0 * num) + unifiedRandom.Next(15));
			Vector2D vector2D;
			vector2D.X = (double)((float)unifiedRandom.Next(-10, 11) * 0.1f) * data.roomSlantVariantScalar;
			vector2D.Y = (double)((float)unifiedRandom.Next(-10, 11) * 0.1f) * data.roomSlantVariantScalar;
			if (vector2D.X == 0.0 && vector2D.Y == 0.0)
			{
				if (unifiedRandom.Next(2) == 0)
				{
					vector2D.X = (double)((unifiedRandom.Next(2) == 0) ? -1 : 1);
				}
				else
				{
					vector2D.Y = (double)((unifiedRandom.Next(2) == 0) ? -1 : 1);
				}
			}
			Vector2D vector2D2;
			vector2D2.X = (double)i;
			vector2D2.Y = (double)j - num2 / 2.0;
			if (this.calculated)
			{
				vector2D2 = this.StartPosition;
			}
			Vector2D vector2D3 = vector2D2;
			double num3 = data.roomStepScalar;
			if (legacyDungeonRoomSettings.StartingRoom)
			{
				num3 = 1.0;
			}
			int k = (int)(10.0 * num3) + unifiedRandom.Next(10);
			double num4 = num2;
			double num5 = data.roomInteriorToExteriorRatio;
			if (legacyDungeonRoomSettings.OverrideStartPosition != default(Vector2D) && legacyDungeonRoomSettings.OverrideEndPosition != default(Vector2D))
			{
				vector2D3 = (vector2D2 = legacyDungeonRoomSettings.OverrideStartPosition);
				Vector2D v = legacyDungeonRoomSettings.OverrideEndPosition - vector2D2;
				vector2D = v.SafeNormalize(Vector2D.UnitX);
				k = (int)Math.Ceiling(v.Length() / vector2D.Length());
			}
			else if (legacyDungeonRoomSettings.OverrideVelocity != default(Vector2D))
			{
				vector2D = legacyDungeonRoomSettings.OverrideVelocity;
			}
			if (legacyDungeonRoomSettings.OverrideStrength > 0)
			{
				num4 = (num2 = (double)legacyDungeonRoomSettings.OverrideStrength);
			}
			if (legacyDungeonRoomSettings.OverrideSteps > 0)
			{
				k = legacyDungeonRoomSettings.OverrideSteps;
			}
			if (legacyDungeonRoomSettings.OverrideInteriorToExteriorRatio > 0.0)
			{
				num5 = legacyDungeonRoomSettings.OverrideInteriorToExteriorRatio;
			}
			this.InnerBounds.SetBounds((int)vector2D2.X, (int)vector2D2.Y, (int)vector2D2.X, (int)vector2D2.Y);
			this.OuterBounds.SetBounds((int)vector2D2.X, (int)vector2D2.Y, (int)vector2D2.X, (int)vector2D2.Y);
			while (k > 0)
			{
				k--;
				int num6 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D2.X - num2 * 0.800000011920929 - 5.0)));
				int num7 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D2.X + num2 * 0.800000011920929 + 5.0)));
				int num8 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D2.Y - num2 * 0.800000011920929 - 5.0)));
				int num9 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D2.Y + num2 * 0.800000011920929 + 5.0)));
				if (legacyDungeonRoomSettings.IsEntranceRoom && data.Type == DungeonType.DualDungeon)
				{
					num9 = Math.Max(num9, DungeonUtils.GetDualDungeonBrickSupportCutoffY(data));
				}
				data.dungeonBounds.UpdateBounds(num6, num8, num7 - 1, num9 - 1);
				this.OuterBounds.UpdateBounds(num6, num8, num7 - 1, num9 - 1);
				int num10 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D2.X - num2 * num5)));
				int num11 = Math.Max(0, Math.Min(Main.maxTilesX - 1, (int)(vector2D2.X + num2 * num5)));
				int num12 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D2.Y - num2 * num5)));
				int num13 = Math.Max(0, Math.Min(Main.maxTilesY - 1, (int)(vector2D2.Y + num2 * num5)));
				this.InnerBounds.UpdateBounds(num10, num12, num11 - 1, num13 - 1);
				for (int l = num6; l < num7; l++)
				{
					for (int m = num8; m < num9; m++)
					{
						if (!generating)
						{
							this._outerShapeData.Add(l - (int)vector2D3.X, m - (int)vector2D3.Y);
							if (l >= num10 && l <= num11 && m >= num12 && m <= num13)
							{
								this._innerShapeData.Add(l - (int)vector2D3.X, m - (int)vector2D3.Y);
							}
						}
						else
						{
							Main.tile[l, m].liquid = 0;
							bool flag = l >= num6 + 1 && l < num7 - 1 && m >= num8 + 1 && m < num9 - 1;
							if (this.CanPlaceTileAt(data, Main.tile[l, m], (int)brickTileType, (int)brickWallType, (int)this.settings.StyleData.Style))
							{
								Tile tile = Main.tile[l, m];
								ushort tileType = brickTileType;
								bool resetTile = flag;
								byte? b3 = b;
								DungeonUtils.ChangeTileType(tile, tileType, resetTile, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							}
						}
					}
				}
				if (generating)
				{
					for (int n = num6 + 1; n < num7 - 1; n++)
					{
						for (int num14 = num8 + 1; num14 < num9 - 1; num14++)
						{
							if (this.CanRemoveTileAt(data, Main.tile[n, num14]))
							{
								Tile tile2 = Main.tile[n, num14];
								ushort wallType = brickWallType;
								bool resetTile2 = false;
								byte? b3 = b2;
								DungeonUtils.ChangeWallType(tile2, wallType, resetTile2, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							}
						}
					}
				}
				num6 = num10;
				num7 = num11;
				num8 = num12;
				num9 = num13;
				if (generating)
				{
					for (int num15 = num6; num15 < num7; num15++)
					{
						for (int num16 = num8; num16 < num9; num16++)
						{
							Tile tile3 = Main.tile[num15, num16];
							ushort wallType2 = brickWallType;
							bool resetTile3 = true;
							byte? b3 = b2;
							DungeonUtils.ChangeWallType(tile3, wallType2, resetTile3, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
						}
					}
				}
				vector2D2 += vector2D;
				vector2D.X = Math.Max(-1.0, Math.Min(1.0, vector2D.X + (double)((float)unifiedRandom.Next(-10, 11) * 0.05f) * data.roomSlantVariantScalar));
				vector2D.Y = Math.Max(-1.0, Math.Min(1.0, vector2D.Y + (double)((float)unifiedRandom.Next(-10, 11) * 0.05f) * data.roomSlantVariantScalar));
			}
			this.StartPosition = vector2D3;
			this.EndPosition = vector2D2;
			this.Strength = (int)num4;
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
			this._floodedTileCount = DungeonUtils.CalculateFloodedTileCountFromShapeData(this.InnerBounds, this._innerShapeData);
		}

		// Token: 0x0400702E RID: 28718
		private ShapeData _innerShapeData = new ShapeData();

		// Token: 0x0400702F RID: 28719
		private ShapeData _outerShapeData = new ShapeData();

		// Token: 0x04007030 RID: 28720
		private int _floodedTileCount;

		// Token: 0x04007031 RID: 28721
		public Vector2D StartPosition;

		// Token: 0x04007032 RID: 28722
		public Vector2D EndPosition;

		// Token: 0x04007033 RID: 28723
		public int Strength;
	}
}
