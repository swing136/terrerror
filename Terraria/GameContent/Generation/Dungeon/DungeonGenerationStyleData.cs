using System;
using System.Collections.Generic;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon
{
	// Token: 0x0200097C RID: 2428
	public class DungeonGenerationStyleData
	{
		// Token: 0x06004A09 RID: 18953 RVA: 0x0003AE5D File Offset: 0x0003905D
		public virtual bool CanGenerateFeatureAt(DungeonData data, DungeonRoom room, IDungeonFeature feature, int x, int y)
		{
			return true;
		}

		// Token: 0x06004A0A RID: 18954 RVA: 0x0069B29F File Offset: 0x0069949F
		public virtual void GetBookshelfMinMaxSizes(int defaultMin, int defaultMax, out int min, out int max)
		{
			min = defaultMin;
			max = defaultMax;
		}

		// Token: 0x06004A0B RID: 18955 RVA: 0x0069B2A8 File Offset: 0x006994A8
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

		// Token: 0x06004A0C RID: 18956 RVA: 0x0069B314 File Offset: 0x00699514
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

		// Token: 0x06004A0D RID: 18957 RVA: 0x0069B378 File Offset: 0x00699578
		public int GetPlatformStyle(UnifiedRandom genRand)
		{
			int num = (this.PlatformItemTypes == null || this.PlatformItemTypes.Length == 0) ? -1 : this.PlatformItemTypes[genRand.Next(this.PlatformItemTypes.Length)];
			if (num >= 0)
			{
				return (int)ItemID.Sets.DerivedPlacementDetails[num].tileStyle;
			}
			return -1;
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x0069B3C8 File Offset: 0x006995C8
		public int GetWindowPlatformStyle(UnifiedRandom genRand)
		{
			int num = (this.WindowPlatformItemTypes == null || this.WindowPlatformItemTypes.Length == 0) ? -1 : this.WindowPlatformItemTypes[genRand.Next(this.WindowPlatformItemTypes.Length)];
			if (num >= 0)
			{
				return (int)ItemID.Sets.DerivedPlacementDetails[num].tileStyle;
			}
			return -1;
		}

		// Token: 0x0400737A RID: 29562
		public byte Style;

		// Token: 0x0400737B RID: 29563
		public int UnbreakableWallProgressionTier = -1;

		// Token: 0x0400737C RID: 29564
		public ushort BrickTileType;

		// Token: 0x0400737D RID: 29565
		public ushort? BrickGrassTileType;

		// Token: 0x0400737E RID: 29566
		public ushort BrickCrackedTileType;

		// Token: 0x0400737F RID: 29567
		public ushort BrickWallType;

		// Token: 0x04007380 RID: 29568
		public ushort[] ExtraTileTypes;

		// Token: 0x04007381 RID: 29569
		public byte? TilePaintColor;

		// Token: 0x04007382 RID: 29570
		public byte? WallPaintColor;

		// Token: 0x04007383 RID: 29571
		public ushort WindowGlassWallType;

		// Token: 0x04007384 RID: 29572
		public ushort WindowClosedGlassWallType;

		// Token: 0x04007385 RID: 29573
		public ushort WindowEdgeWallType;

		// Token: 0x04007386 RID: 29574
		public int[] WindowPlatformItemTypes;

		// Token: 0x04007387 RID: 29575
		public ushort[] ExtraWallTypes;

		// Token: 0x04007388 RID: 29576
		public ushort PitTrapTileType;

		// Token: 0x04007389 RID: 29577
		public int LiquidType = -1;

		// Token: 0x0400738A RID: 29578
		public int LockedBiomeChestType;

		// Token: 0x0400738B RID: 29579
		public int LockedBiomeChestStyle;

		// Token: 0x0400738C RID: 29580
		public int BiomeChestItemType;

		// Token: 0x0400738D RID: 29581
		public int BiomeChestLootItemType;

		// Token: 0x0400738E RID: 29582
		public int[] ChestItemTypes;

		// Token: 0x0400738F RID: 29583
		public int[] DoorItemTypes;

		// Token: 0x04007390 RID: 29584
		public int[] PlatformItemTypes;

		// Token: 0x04007391 RID: 29585
		public int[] ChandelierItemTypes;

		// Token: 0x04007392 RID: 29586
		public int[] LanternItemTypes;

		// Token: 0x04007393 RID: 29587
		public int[] TableItemTypes;

		// Token: 0x04007394 RID: 29588
		public int[] WorkbenchItemTypes;

		// Token: 0x04007395 RID: 29589
		public int[] CandleItemTypes;

		// Token: 0x04007396 RID: 29590
		public int[] VaseOrStatueItemTypes;

		// Token: 0x04007397 RID: 29591
		public int[] BookcaseItemTypes;

		// Token: 0x04007398 RID: 29592
		public int[] ChairItemTypes;

		// Token: 0x04007399 RID: 29593
		public int[] BedItemTypes;

		// Token: 0x0400739A RID: 29594
		public int[] PianoItemTypes;

		// Token: 0x0400739B RID: 29595
		public int[] DresserItemTypes;

		// Token: 0x0400739C RID: 29596
		public int[] SofaItemTypes;

		// Token: 0x0400739D RID: 29597
		public int[] BathtubItemTypes;

		// Token: 0x0400739E RID: 29598
		public int[] LampItemTypes;

		// Token: 0x0400739F RID: 29599
		public int[] CandelabraItemTypes;

		// Token: 0x040073A0 RID: 29600
		public int[] ClockItemTypes;

		// Token: 0x040073A1 RID: 29601
		public int[] BannerItemTypes;

		// Token: 0x040073A2 RID: 29602
		public bool EdgeDither;

		// Token: 0x040073A3 RID: 29603
		public DungeonRoomType BiomeRoomType;

		// Token: 0x040073A4 RID: 29604
		public List<DungeonGenerationStyleData> SubStyles;
	}
}
