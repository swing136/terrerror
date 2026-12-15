using System;
using System.Collections.Generic;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x02000877 RID: 2167
	public class DungeonGenerationStyleData
	{
		// Token: 0x06004401 RID: 17409 RVA: 0x0012871C File Offset: 0x0012691C
		public virtual bool CanGenerateFeatureAt(DungeonData data, DungeonRoom room, IDungeonFeature feature, int x, int y)
		{
			return true;
		}

		// Token: 0x06004402 RID: 17410 RVA: 0x0064C8D3 File Offset: 0x0064AAD3
		public virtual void GetBookshelfMinMaxSizes(int defaultMin, int defaultMax, out int min, out int max)
		{
			min = defaultMin;
			max = defaultMax;
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x0064C8DC File Offset: 0x0064AADC
		public bool TileIsInStyle(int tileType, bool includeCracked = true, bool includeExtras = false)
		{
			if (this.BrickGrassTileType != null && tileType == (int)this.BrickGrassTileType.Value)
			{
				return true;
			}
			if (includeCracked && tileType == (int)this.BrickCrackedTileType)
			{
				return true;
			}
			if (includeExtras && this.ExtraTileTypes != null)
			{
				for (int i = 0; i < this.ExtraTileTypes.Length; i++)
				{
					if (tileType == (int)this.ExtraTileTypes[i])
					{
						return true;
					}
				}
			}
			return tileType == (int)this.BrickTileType;
		}

		// Token: 0x06004404 RID: 17412 RVA: 0x0064C948 File Offset: 0x0064AB48
		public bool WallIsInStyle(int wallType, bool includeWindows = false, bool includeExtras = false)
		{
			if (includeWindows && (wallType == (int)this.WindowGlassWallType || wallType == (int)this.WindowEdgeWallType || wallType == (int)this.WindowClosedGlassWallType))
			{
				return true;
			}
			if (includeExtras && this.ExtraWallTypes != null)
			{
				for (int i = 0; i < this.ExtraWallTypes.Length; i++)
				{
					if (wallType == (int)this.ExtraWallTypes[i])
					{
						return true;
					}
				}
			}
			return wallType == (int)this.BrickWallType;
		}

		// Token: 0x06004405 RID: 17413 RVA: 0x0064C9AC File Offset: 0x0064ABAC
		public int GetPlatformStyle(UnifiedRandom genRand)
		{
			int num = (this.PlatformItemTypes == null || this.PlatformItemTypes.Length == 0) ? -1 : this.PlatformItemTypes[genRand.Next(this.PlatformItemTypes.Length)];
			if (num >= 0)
			{
				return (int)ItemID.Sets.DerivedPlacementDetails[num].tileStyle;
			}
			return -1;
		}

		// Token: 0x06004406 RID: 17414 RVA: 0x0064C9FC File Offset: 0x0064ABFC
		public int GetWindowPlatformStyle(UnifiedRandom genRand)
		{
			int num = (this.WindowPlatformItemTypes == null || this.WindowPlatformItemTypes.Length == 0) ? -1 : this.WindowPlatformItemTypes[genRand.Next(this.WindowPlatformItemTypes.Length)];
			if (num >= 0)
			{
				return (int)ItemID.Sets.DerivedPlacementDetails[num].tileStyle;
			}
			return -1;
		}

		// Token: 0x04006F65 RID: 28517
		public byte Style;

		// Token: 0x04006F66 RID: 28518
		public int UnbreakableWallProgressionTier = -1;

		// Token: 0x04006F67 RID: 28519
		public ushort BrickTileType;

		// Token: 0x04006F68 RID: 28520
		public ushort? BrickGrassTileType;

		// Token: 0x04006F69 RID: 28521
		public ushort BrickCrackedTileType;

		// Token: 0x04006F6A RID: 28522
		public ushort BrickWallType;

		// Token: 0x04006F6B RID: 28523
		public ushort[] ExtraTileTypes;

		// Token: 0x04006F6C RID: 28524
		public byte? TilePaintColor;

		// Token: 0x04006F6D RID: 28525
		public byte? WallPaintColor;

		// Token: 0x04006F6E RID: 28526
		public ushort WindowGlassWallType;

		// Token: 0x04006F6F RID: 28527
		public ushort WindowClosedGlassWallType;

		// Token: 0x04006F70 RID: 28528
		public ushort WindowEdgeWallType;

		// Token: 0x04006F71 RID: 28529
		public int[] WindowPlatformItemTypes;

		// Token: 0x04006F72 RID: 28530
		public ushort[] ExtraWallTypes;

		// Token: 0x04006F73 RID: 28531
		public ushort PitTrapTileType;

		// Token: 0x04006F74 RID: 28532
		public int LiquidType = -1;

		// Token: 0x04006F75 RID: 28533
		public int LockedBiomeChestType;

		// Token: 0x04006F76 RID: 28534
		public int LockedBiomeChestStyle;

		// Token: 0x04006F77 RID: 28535
		public int BiomeChestItemType;

		// Token: 0x04006F78 RID: 28536
		public int BiomeChestLootItemType;

		// Token: 0x04006F79 RID: 28537
		public int[] ChestItemTypes;

		// Token: 0x04006F7A RID: 28538
		public int[] DoorItemTypes;

		// Token: 0x04006F7B RID: 28539
		public int[] PlatformItemTypes;

		// Token: 0x04006F7C RID: 28540
		public int[] ChandelierItemTypes;

		// Token: 0x04006F7D RID: 28541
		public int[] LanternItemTypes;

		// Token: 0x04006F7E RID: 28542
		public int[] TableItemTypes;

		// Token: 0x04006F7F RID: 28543
		public int[] WorkbenchItemTypes;

		// Token: 0x04006F80 RID: 28544
		public int[] CandleItemTypes;

		// Token: 0x04006F81 RID: 28545
		public int[] VaseOrStatueItemTypes;

		// Token: 0x04006F82 RID: 28546
		public int[] BookcaseItemTypes;

		// Token: 0x04006F83 RID: 28547
		public int[] ChairItemTypes;

		// Token: 0x04006F84 RID: 28548
		public int[] BedItemTypes;

		// Token: 0x04006F85 RID: 28549
		public int[] PianoItemTypes;

		// Token: 0x04006F86 RID: 28550
		public int[] DresserItemTypes;

		// Token: 0x04006F87 RID: 28551
		public int[] SofaItemTypes;

		// Token: 0x04006F88 RID: 28552
		public int[] BathtubItemTypes;

		// Token: 0x04006F89 RID: 28553
		public int[] LampItemTypes;

		// Token: 0x04006F8A RID: 28554
		public int[] CandelabraItemTypes;

		// Token: 0x04006F8B RID: 28555
		public int[] ClockItemTypes;

		// Token: 0x04006F8C RID: 28556
		public int[] BannerItemTypes;

		// Token: 0x04006F8D RID: 28557
		public bool EdgeDither;

		// Token: 0x04006F8E RID: 28558
		public DungeonRoomType BiomeRoomType;

		// Token: 0x04006F8F RID: 28559
		public List<DungeonGenerationStyleData> SubStyles;
	}
}
