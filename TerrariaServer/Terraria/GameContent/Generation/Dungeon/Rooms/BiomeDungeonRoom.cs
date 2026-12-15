using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200088D RID: 2189
	public abstract class BiomeDungeonRoom : DungeonRoom
	{
		// Token: 0x06004490 RID: 17552 RVA: 0x00655E31 File Offset: 0x00654031
		public BiomeDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x06004491 RID: 17553 RVA: 0x00655E3A File Offset: 0x0065403A
		public override bool CanGenerateFeatureAt(DungeonData data, IDungeonFeature feature, int x, int y)
		{
			return !(feature is DungeonDropTrap) && !(feature is DungeonPitTrap) && !(feature is DungeonGlobalSpikes) && !(feature is DungeonGlobalTraps) && !(feature is DungeonGlobalBookshelves) && base.CanGenerateFeatureAt(data, feature, x, y);
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void GeneratePreHallwaysDungeonFeaturesInRoom(DungeonData data)
		{
		}

		// Token: 0x06004493 RID: 17555 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void GenerateEarlyDungeonFeaturesInRoom(DungeonData data)
		{
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x00655E71 File Offset: 0x00654071
		public override void CalculatePlatformsAndDoors(DungeonData data)
		{
			DungeonUtils.CalculatePlatformsAndDoorsOnEdgesOfRoom(data, this.InnerBounds, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, new int?(0), new int?(0));
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x00655EA8 File Offset: 0x006540A8
		public override ConnectionPointQuality GetHallwayConnectionPoint(Vector2D otherRoomPos, out Vector2D connectionPoint)
		{
			connectionPoint = base.Center;
			int num = ((otherRoomPos - connectionPoint).SafeNormalize(Vector2D.UnitX).X < 0.0) ? -1 : 1;
			while (base.IsInsideRoom(connectionPoint.ToPoint()))
			{
				connectionPoint.X += (double)num;
			}
			return ConnectionPointQuality.Good;
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x00655F14 File Offset: 0x00654114
		public override ProtectionType GetProtectionTypeFromPoint(int x, int y)
		{
			if (this.settings.StyleData.Style == 0 || this.settings.StyleData.Style == 10)
			{
				return ProtectionType.None;
			}
			if (this._innerShapeData != null && this._outerShapeData != null)
			{
				if (!this._outerShapeData.Contains(x - base.Center.X, y - base.Center.Y))
				{
					return ProtectionType.None;
				}
				if (!this._innerShapeData.Contains(x - base.Center.X, y - base.Center.Y))
				{
					return ProtectionType.Walls;
				}
				return ProtectionType.TilesAndWalls;
			}
			else
			{
				if (!this.OuterBounds.Contains(x, y))
				{
					return ProtectionType.None;
				}
				return ProtectionType.Walls;
			}
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x00655FBF File Offset: 0x006541BF
		public override bool IsInsideRoom(int x, int y)
		{
			return base.IsInsideRoom(x, y) && (this._innerShapeData == null || this._innerShapeData.Contains(x - base.Center.X, y - base.Center.Y));
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x00655FFC File Offset: 0x006541FC
		public static int GetBiomeRoomInnerSize(DungeonGenerationStyleData styleData)
		{
			float num = (float)Main.maxTilesX / 4200f;
			if (styleData.Style == 10)
			{
				return (int)(50f * num);
			}
			return (int)(32f * num);
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x00656031 File Offset: 0x00654231
		public static int GetBiomeRoomOuterSize(DungeonGenerationStyleData styleData)
		{
			return BiomeDungeonRoom.GetBiomeRoomInnerSize(styleData) + 8;
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x0065603C File Offset: 0x0065423C
		public void BiomeRoom_AddHallwaySpace(Vector2 position, int edgeLeft, int edgeRight, int edgeTop, int edgeBottom, int shapeOffset, ushort wallType, byte? wallPaint, bool generating)
		{
			int num = (edgeTop + edgeBottom) / 2 - 3;
			int num2 = (edgeTop + edgeBottom) / 2 + 3;
			for (int i = edgeLeft; i < edgeRight; i++)
			{
				int num3 = i;
				for (int j = num; j < num2; j++)
				{
					int num4 = j;
					Tile tile = Main.tile[num3, num4];
					if (!generating && this._innerShapeData != null)
					{
						this._innerShapeData.Add(num3 - (int)position.X + shapeOffset, num4 - (int)position.Y + shapeOffset);
						this._outerShapeData.Add(num3 - (int)position.X + shapeOffset, num4 - (int)position.Y + shapeOffset);
					}
					else
					{
						tile.active(false);
						if (tile.wall != wallType)
						{
							Tile tile2 = tile;
							bool resetTile = false;
							byte? b = wallPaint;
							DungeonUtils.ChangeWallType(tile2, wallType, resetTile, (b != null) ? new int?((int)b.GetValueOrDefault()) : null);
						}
					}
				}
			}
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x00656134 File Offset: 0x00654334
		public void BiomeRoom_FinishRoom(UnifiedRandom genRand, int outerRoomLeft, int outerRoomRight, int outerRoomTop, int outerRoomBottom, bool treatAsSurface = false)
		{
			List<int> list = new List<int>();
			for (int i = outerRoomLeft; i < outerRoomRight; i++)
			{
				list.Clear();
				int num = i;
				for (int j = outerRoomTop; j < outerRoomBottom; j++)
				{
					int num2 = j;
					Tile tile = Main.tile[num, num2];
					if (list.Contains(num2))
					{
						list.Remove(num2);
					}
					else if (this.InnerBounds.Contains(num, num2))
					{
						switch (this.settings.StyleData.Style)
						{
						default:
							if (tile.liquid > 0)
							{
								tile.liquidType(0);
							}
							break;
						case 2:
							if (treatAsSurface)
							{
								this.BiomeRoom_SnowySurface(genRand, ref list, num, num2, tile);
							}
							if (tile.liquid > 0)
							{
								tile.liquidType(0);
							}
							break;
						case 3:
							if (treatAsSurface)
							{
								this.BiomeRoom_SandySurface(genRand, ref list, num, num2, tile);
							}
							if (tile.liquid > 0)
							{
								tile.liquidType(1);
							}
							break;
						case 4:
							if (treatAsSurface)
							{
								this.BiomeRoom_GrassySurface(genRand, ref list, num, num2, tile, 25, 23);
							}
							if (tile.liquid > 0)
							{
								tile.liquidType(0);
							}
							break;
						case 5:
							if (treatAsSurface)
							{
								this.BiomeRoom_GrassySurface(genRand, ref list, num, num2, tile, 203, 199);
							}
							if (tile.liquid > 0)
							{
								tile.liquidType(0);
							}
							break;
						case 6:
							if (treatAsSurface)
							{
								this.BiomeRoom_GrassySurface(genRand, ref list, num, num2, tile, 117, 109);
							}
							if (tile.liquid > 0)
							{
								tile.liquidType(0);
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x006562E8 File Offset: 0x006544E8
		public void BiomeRoom_GrassySurface(UnifiedRandom genRand, ref List<int> heightsToSkip, int tileX, int tileY, Tile tile, ushort tileTypeToReplace, ushort grassTileType)
		{
			if (!Main.tile[tileX, tileY - 1].active() && tile.active() && tile.type == tileTypeToReplace)
			{
				if (WorldGen.TileIsExposedToAir(tileX, tileY))
				{
					DungeonUtils.ChangeTileType(tile, grassTileType, false, new int?(-1));
				}
				else
				{
					DungeonUtils.ChangeTileType(tile, 0, false, new int?(-1));
				}
				for (int i = 0; i < 5 + genRand.Next(4); i++)
				{
					int num = tileY + i;
					Tile tile2 = Main.tile[tileX, num];
					if (tile2.active() && tile2.type == tileTypeToReplace)
					{
						heightsToSkip.Add(num);
						tile2.liquid = 0;
						if (WorldGen.TileIsExposedToAir(tileX, num))
						{
							DungeonUtils.ChangeTileType(tile2, grassTileType, false, new int?(-1));
						}
						else
						{
							DungeonUtils.ChangeTileType(tile2, 0, false, new int?(-1));
						}
					}
				}
			}
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x006563C4 File Offset: 0x006545C4
		public void BiomeRoom_SandySurface(UnifiedRandom genRand, ref List<int> heightsToSkip, int tileX, int tileY, Tile tile)
		{
			if (!Main.tile[tileX, tileY - 1].active() && tile.active() && tile.type == 396)
			{
				if (WorldGen.BlockBelowMakesSandConvertIntoHardenedSand(tileX, tileY))
				{
					DungeonUtils.ChangeTileType(tile, 397, false, new int?(-1));
				}
				else
				{
					DungeonUtils.ChangeTileType(tile, 53, false, new int?(-1));
				}
				for (int i = 0; i < 5 + genRand.Next(4); i++)
				{
					int num = tileY + i;
					Tile tile2 = Main.tile[tileX, num];
					if (tile2.active() && tile2.type == 396)
					{
						heightsToSkip.Add(num);
						tile2.liquid = 0;
						if (WorldGen.BlockBelowMakesSandConvertIntoHardenedSand(tileX, num))
						{
							DungeonUtils.ChangeTileType(tile2, 397, false, new int?(-1));
						}
						else
						{
							DungeonUtils.ChangeTileType(tile2, 53, false, new int?(-1));
						}
					}
				}
			}
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x006564AC File Offset: 0x006546AC
		public void BiomeRoom_SnowySurface(UnifiedRandom genRand, ref List<int> heightsToSkip, int tileX, int tileY, Tile tile)
		{
			if (!Main.tile[tileX, tileY - 1].active() && tile.active() && tile.type == 161)
			{
				DungeonUtils.ChangeTileType(tile, 147, false, new int?(-1));
				for (int i = 0; i < 5 + genRand.Next(4); i++)
				{
					int num = tileY + i;
					Tile tile2 = Main.tile[tileX, num];
					if (tile2.active() && tile2.type == 161)
					{
						heightsToSkip.Add(num);
						tile2.liquid = 0;
						DungeonUtils.ChangeTileType(tile2, 147, false, new int?(-1));
					}
				}
			}
		}

		// Token: 0x04006FED RID: 28653
		protected const int BIOMEROOM_INNER_SIZE_BASE = 32;

		// Token: 0x04006FEE RID: 28654
		protected const int BIOMEROOM_INNER_SIZE_BASE_TEMPLE = 50;

		// Token: 0x04006FEF RID: 28655
		protected const int BIOMEROOM_WALL_DEPTH = 8;

		// Token: 0x04006FF0 RID: 28656
		protected ShapeData _innerShapeData;

		// Token: 0x04006FF1 RID: 28657
		protected ShapeData _outerShapeData;
	}
}
