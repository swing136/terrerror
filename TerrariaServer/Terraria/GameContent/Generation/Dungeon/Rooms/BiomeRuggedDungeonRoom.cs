using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000885 RID: 2181
	public class BiomeRuggedDungeonRoom : BiomeDungeonRoom
	{
		// Token: 0x06004467 RID: 17511 RVA: 0x006533BA File Offset: 0x006515BA
		public BiomeRuggedDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
			this._innerShapeData = new ShapeData();
			this._outerShapeData = new ShapeData();
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x006533DC File Offset: 0x006515DC
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.BiomeRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x00653424 File Offset: 0x00651624
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.BiomeRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x0065346C File Offset: 0x0065166C
		public override bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return !(feature is DungeonGlobalBanners) && !(feature is DungeonGlobalPaintings) && base.CanGenerateFeatureAt(data, feature, x, y);
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x0065348C File Offset: 0x0065168C
		public override void GenerateEarlyDungeonFeaturesInRoom(DungeonData data)
		{
			new UnifiedRandom(this.settings.RandomSeed);
			BiomeDungeonRoomSettings biomeDungeonRoomSettings = (BiomeDungeonRoomSettings)this.settings;
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			if (this.settings.OverridePaintWall <= -1)
			{
				byte? wallPaintColor = this.settings.StyleData.WallPaintColor;
			}
			else
			{
				int overridePaintWall = this.settings.OverridePaintWall;
			}
			DungeonGenerationStyleData styleData = biomeDungeonRoomSettings.StyleData;
			DungeonBounds innerBounds = this.InnerBounds;
			int maxSpeleothems = this.InnerBounds.Width / 6;
			ushort tileType = brickTileType;
			byte? b2 = b;
			DungeonUtils.GenerateSpeleothemsInArea(data, styleData, innerBounds, maxSpeleothems, tileType, (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null, -1, -1);
			DungeonGenerationStyleData styleData2 = biomeDungeonRoomSettings.StyleData;
			DungeonBounds innerBounds2 = this.InnerBounds;
			ushort tileType2 = brickTileType;
			bool includePlatform = true;
			b2 = b;
			DungeonUtils.GenerateFloatingRocksInArea(data, styleData2, innerBounds2, tileType2, includePlatform, (b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x006535B4 File Offset: 0x006517B4
		public void BiomeRoom(DungeonData data, int i, int j, bool generating)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			BiomeDungeonRoomSettings biomeDungeonRoomSettings = (BiomeDungeonRoomSettings)this.settings;
			ushort brickTileType = this.settings.StyleData.BrickTileType;
			ushort brickWallType = this.settings.StyleData.BrickWallType;
			byte? b = (this.settings.OverridePaintTile > -1) ? new byte?((byte)this.settings.OverridePaintTile) : this.settings.StyleData.TilePaintColor;
			byte? b2 = (this.settings.OverridePaintWall > -1) ? new byte?((byte)this.settings.OverridePaintWall) : this.settings.StyleData.WallPaintColor;
			Vector2 position = new Vector2((float)i, (float)j);
			int num = BiomeDungeonRoom.GetBiomeRoomInnerSize(biomeDungeonRoomSettings.StyleData);
			int num2 = 8;
			int num3 = BiomeDungeonRoom.GetBiomeRoomOuterSize(biomeDungeonRoomSettings.StyleData);
			if (this.calculated)
			{
				position = this.Position;
				num = this.RoomInnerSize;
				num3 = this.RoomOuterSize;
				num2 = this.WallDepth;
			}
			int num4 = 20;
			int num5 = Math.Max(num4 + num2, Math.Min(Main.maxTilesX - num4 - num2, (int)position.X - num));
			int num6 = Math.Max(num4 + num2, Math.Min(Main.maxTilesX - num4 - num2, (int)position.X + num));
			int num7 = Math.Max(num4 + num2, Math.Min(Main.maxTilesY - num4 - num2, (int)position.Y - num));
			int num8 = Math.Max(num4 + num2, Math.Min(Main.maxTilesY - num4 - num2, (int)position.Y + num));
			int num9 = Math.Max(num4, Math.Min(Main.maxTilesX - num4, (int)position.X - num3));
			int num10 = Math.Max(num4, Math.Min(Main.maxTilesX - num4, (int)position.X + num3));
			int num11 = Math.Max(num4, Math.Min(Main.maxTilesY - num4, (int)position.Y - num3));
			int num12 = Math.Max(num4, Math.Min(Main.maxTilesY - num4, (int)position.Y + num3));
			this.InnerBounds.SetBounds(num5, num7, num6, num8);
			this.OuterBounds.SetBounds(num9, num11, num10, num12);
			data.dungeonBounds.UpdateBounds(num9, num11, num10, num12);
			int num13 = num8 - num7;
			Point center = this.InnerBounds.Center;
			int num14 = Math.Max(8, num2);
			for (int k = num9; k < num10; k++)
			{
				int num15 = k;
				float num16 = Utils.MultiLerp(Math.Max(0f, Math.Min(1f, (float)(k - num9) / Math.Max(1f, (float)(num10 - num9)))), new float[]
				{
					1f,
					0.95f,
					0.85f,
					0.25f,
					0.1f,
					0.05f,
					0f,
					0.05f,
					0.1f,
					0.25f,
					0.85f,
					0.95f,
					1f
				});
				float num17 = (float)Math.Max(1, num13 / 16) + (float)Math.Max(1, num13 / 4) * num16;
				float num18 = (float)num7 + num17 + (float)unifiedRandom.Next(3);
				float num19 = num18 - (float)num14;
				float num20 = (float)num8 - num17 - 1f - (float)unifiedRandom.Next(3);
				float num21 = num20 + (float)num14;
				for (int l = num11; l < num12; l++)
				{
					bool flag = false;
					bool flag2 = false;
					int num22 = l;
					Tile tile = Main.tile[num15, num22];
					Main.tile[num15, num22 - 1];
					Main.tile[num15, num22 + 1];
					Main.tile[num15, num22 + 2];
					if (generating && (tile.type == 484 || tile.type == 485))
					{
						tile.active(false);
					}
					if ((float)l >= num19 && (float)l <= num21)
					{
						if (k < num9 + num2 - 1 || k >= num10 - num2 + 1 || ((float)l >= num19 && (float)l <= num18) || ((float)l >= num20 && (float)l <= num21))
						{
							if (!generating)
							{
								this._outerShapeData.Add(num15 - (int)position.X, num22 - (int)position.Y);
							}
							else
							{
								Tile tile2 = tile;
								ushort tileType = brickTileType;
								bool resetTile = false;
								byte? b3 = b;
								DungeonUtils.ChangeTileType(tile2, tileType, resetTile, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
								if (tile.liquid > 0)
								{
									if (flag2)
									{
										tile.liquid = 0;
									}
									tile.liquidType(0);
								}
								if (flag)
								{
									DungeonUtils.ChangeWallType(tile, 0, false, new int?(0));
								}
								else
								{
									Tile tile3 = tile;
									ushort wallType = brickWallType;
									bool resetTile2 = false;
									b3 = b2;
									DungeonUtils.ChangeWallType(tile3, wallType, resetTile2, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
								}
							}
						}
						else if (this.InnerBounds.Contains(num15, num22))
						{
							if (!generating)
							{
								this._outerShapeData.Add(num15 - (int)position.X, num22 - (int)position.Y);
								this._innerShapeData.Add(num15 - (int)position.X, num22 - (int)position.Y);
							}
							else
							{
								if (tile.liquid > 0)
								{
									if (flag2)
									{
										tile.liquid = 0;
									}
									tile.liquidType(0);
								}
								if (flag)
								{
									DungeonUtils.ChangeWallType(tile, 0, false, new int?(0));
								}
								else
								{
									Tile tile4 = tile;
									ushort wallType2 = brickWallType;
									bool resetTile3 = false;
									byte? b3 = b2;
									DungeonUtils.ChangeWallType(tile4, wallType2, resetTile3, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
								}
								tile.active(false);
								tile.ClearBlockPaintAndCoating();
							}
						}
						else if (!generating)
						{
							this._outerShapeData.Add(num15 - (int)position.X, num22 - (int)position.Y);
						}
						else
						{
							if (tile.liquid > 0)
							{
								tile.liquid = 0;
							}
							Tile tile5 = tile;
							ushort tileType2 = brickTileType;
							bool resetTile4 = true;
							byte? b3 = b;
							DungeonUtils.ChangeTileType(tile5, tileType2, resetTile4, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							Tile tile6 = tile;
							ushort wallType3 = brickWallType;
							bool resetTile5 = false;
							b3 = b2;
							DungeonUtils.ChangeWallType(tile6, wallType3, resetTile5, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
						}
					}
				}
			}
			base.BiomeRoom_AddHallwaySpace(position, num5, num6, num7, num8, 0, brickWallType, b2, generating);
			base.BiomeRoom_FinishRoom(unifiedRandom, num9, num10, num11, num12, false);
			this.RoomInnerSize = num;
			this.RoomOuterSize = num3;
			this.WallDepth = num2;
			this.Position = position;
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
		}

		// Token: 0x04006FCC RID: 28620
		public Vector2 Position;

		// Token: 0x04006FCD RID: 28621
		public int RoomInnerSize;

		// Token: 0x04006FCE RID: 28622
		public int RoomOuterSize;

		// Token: 0x04006FCF RID: 28623
		public int WallDepth;
	}
}
