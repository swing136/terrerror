using System;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000886 RID: 2182
	public class BiomeSquareDungeonRoom : BiomeDungeonRoom
	{
		// Token: 0x0600446D RID: 17517 RVA: 0x00653C41 File Offset: 0x00651E41
		public BiomeSquareDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x0600446E RID: 17518 RVA: 0x00653C4C File Offset: 0x00651E4C
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.BiomeRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x0600446F RID: 17519 RVA: 0x00653C94 File Offset: 0x00651E94
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.BiomeRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x06004470 RID: 17520 RVA: 0x00653CDC File Offset: 0x00651EDC
		public void BiomeRoom(DungeonData data, int i, int j, bool generating)
		{
			UnifiedRandom genRand = new UnifiedRandom(this.settings.RandomSeed);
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
			int minX = Math.Max(num4 + num2, Math.Min(Main.maxTilesX - num4 - num2, (int)position.X - num));
			int maxX = Math.Max(num4 + num2, Math.Min(Main.maxTilesX - num4 - num2, (int)position.X + num));
			int minY = Math.Max(num4 + num2, Math.Min(Main.maxTilesY - num4 - num2, (int)position.Y - num));
			int maxY = Math.Max(num4 + num2, Math.Min(Main.maxTilesY - num4 - num2, (int)position.Y + num));
			int num5 = Math.Max(num4, Math.Min(Main.maxTilesX - num4, (int)position.X - num3));
			int num6 = Math.Max(num4, Math.Min(Main.maxTilesX - num4, (int)position.X + num3));
			int num7 = Math.Max(num4, Math.Min(Main.maxTilesY - num4, (int)position.Y - num3));
			int num8 = Math.Max(num4, Math.Min(Main.maxTilesY - num4, (int)position.Y + num3));
			this.InnerBounds.SetBounds(minX, minY, maxX, maxY);
			this.OuterBounds.SetBounds(num5, num7, num6, num8);
			data.dungeonBounds.UpdateBounds(num5, num7, num6, num8);
			if (generating)
			{
				Point center = this.OuterBounds.Center;
				for (int k = num5; k < num6; k++)
				{
					int num9 = k;
					for (int l = num7; l < num8; l++)
					{
						bool flag = false;
						bool flag2 = false;
						int num10 = l;
						Tile tile = Main.tile[num9, num10];
						Main.tile[num9, num10 - 1];
						Main.tile[num9, num10 + 1];
						Main.tile[num9, num10 + 2];
						if (tile.type == 484 || tile.type == 485)
						{
							tile.active(false);
						}
						if (this.InnerBounds.Contains(num9, num10))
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
								Tile tile2 = tile;
								ushort wallType = 0;
								bool resetTile = false;
								byte? b3 = b2;
								DungeonUtils.ChangeWallType(tile2, wallType, resetTile, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							}
							else
							{
								Tile tile3 = tile;
								ushort wallType2 = brickWallType;
								bool resetTile2 = false;
								byte? b3 = b2;
								DungeonUtils.ChangeWallType(tile3, wallType2, resetTile2, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							}
							tile.active(false);
						}
						else
						{
							if (tile.liquid > 0)
							{
								tile.liquid = 0;
							}
							Tile tile4 = tile;
							ushort tileType = brickTileType;
							bool resetTile3 = true;
							byte? b3 = b;
							DungeonUtils.ChangeTileType(tile4, tileType, resetTile3, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
							Tile tile5 = tile;
							ushort wallType3 = brickWallType;
							bool resetTile4 = false;
							b3 = b2;
							DungeonUtils.ChangeWallType(tile5, wallType3, resetTile4, (b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
						}
					}
				}
				base.BiomeRoom_FinishRoom(genRand, num5, num6, num7, num8, false);
			}
			this.RoomInnerSize = num;
			this.RoomOuterSize = num3;
			this.WallDepth = num2;
			this.Position = position;
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
		}

		// Token: 0x04006FD0 RID: 28624
		public Vector2 Position;

		// Token: 0x04006FD1 RID: 28625
		public int RoomInnerSize;

		// Token: 0x04006FD2 RID: 28626
		public int RoomOuterSize;

		// Token: 0x04006FD3 RID: 28627
		public int WallDepth;
	}
}
