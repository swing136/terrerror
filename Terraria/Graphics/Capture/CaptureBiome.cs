using System;

namespace Terraria.Graphics.Capture
{
	// Token: 0x0200046D RID: 1133
	public class CaptureBiome
	{
		// Token: 0x06002C00 RID: 11264 RVA: 0x00598C3B File Offset: 0x00596E3B
		public CaptureBiome(int backgroundIndex, int waterStyle, CaptureBiome.TileColorStyle tileColorStyle = CaptureBiome.TileColorStyle.Normal)
		{
			this.BackgroundIndex = backgroundIndex;
			this.WaterStyle = waterStyle;
			this.TileColor = tileColorStyle;
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x00598C58 File Offset: 0x00596E58
		public static CaptureBiome GetCaptureBiome(int biomeChoice)
		{
			switch (biomeChoice)
			{
			case 1:
				return CaptureBiome.GetPurityForPlayer();
			case 2:
				return CaptureBiome.Styles.Corruption;
			case 3:
				return CaptureBiome.Styles.Jungle;
			case 4:
				return CaptureBiome.Styles.Hallow;
			case 5:
				return CaptureBiome.Styles.Snow;
			case 6:
				return CaptureBiome.Styles.Desert;
			case 7:
				return CaptureBiome.Styles.DirtLayer;
			case 8:
				return CaptureBiome.Styles.RockLayer;
			case 9:
				return CaptureBiome.Styles.Crimson;
			case 10:
				return CaptureBiome.Styles.UndergroundDesert;
			case 11:
				return CaptureBiome.Styles.Ocean;
			case 12:
				return CaptureBiome.Styles.Mushroom;
			}
			CaptureBiome biomeByLocation = CaptureBiome.GetBiomeByLocation();
			if (biomeByLocation != null)
			{
				return biomeByLocation;
			}
			CaptureBiome biomeByWater = CaptureBiome.GetBiomeByWater();
			if (biomeByWater != null)
			{
				return biomeByWater;
			}
			return CaptureBiome.GetPurityForPlayer();
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x00598D0C File Offset: 0x00596F0C
		private static CaptureBiome GetBiomeByWater()
		{
			int num = Main.CalculateWaterStyle(true);
			for (int i = 0; i < CaptureBiome.BiomesByWaterStyle.Length; i++)
			{
				CaptureBiome captureBiome = CaptureBiome.BiomesByWaterStyle[i];
				if (captureBiome != null && captureBiome.WaterStyle == num)
				{
					return captureBiome;
				}
			}
			return null;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x00598D4C File Offset: 0x00596F4C
		private static CaptureBiome GetBiomeByLocation()
		{
			switch (Main.GetPreferredBGStyleForPlayer())
			{
			case 0:
				return CaptureBiome.Styles.Purity;
			case 1:
				return CaptureBiome.Styles.Corruption;
			case 2:
			case 5:
			case 13:
			case 14:
				return CaptureBiome.Styles.Desert;
			case 3:
				return CaptureBiome.Styles.Jungle;
			case 4:
				return CaptureBiome.Styles.Ocean;
			case 6:
				return CaptureBiome.Styles.Hallow;
			case 7:
				return CaptureBiome.Styles.Snow;
			case 8:
				return CaptureBiome.Styles.Crimson;
			case 9:
				return CaptureBiome.Styles.Mushroom;
			case 10:
				return CaptureBiome.Styles.Purity2;
			case 11:
				return CaptureBiome.Styles.Purity3;
			case 12:
				return CaptureBiome.Styles.Purity4;
			default:
				return null;
			}
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x00598DEC File Offset: 0x00596FEC
		private static CaptureBiome GetPurityForPlayer()
		{
			int num = (int)Main.LocalPlayer.Center.X / 16;
			if (num < Main.treeX[0])
			{
				return CaptureBiome.Styles.Purity;
			}
			if (num < Main.treeX[1])
			{
				return CaptureBiome.Styles.Purity2;
			}
			if (num < Main.treeX[2])
			{
				return CaptureBiome.Styles.Purity3;
			}
			return CaptureBiome.Styles.Purity4;
		}

		// Token: 0x04005C96 RID: 23702
		public static readonly CaptureBiome DefaultPurity = new CaptureBiome(0, 0, CaptureBiome.TileColorStyle.Normal);

		// Token: 0x04005C97 RID: 23703
		public static CaptureBiome[] BiomesByWaterStyle = new CaptureBiome[]
		{
			null,
			null,
			CaptureBiome.Styles.Corruption,
			CaptureBiome.Styles.Jungle,
			CaptureBiome.Styles.Hallow,
			CaptureBiome.Styles.Snow,
			CaptureBiome.Styles.Desert,
			CaptureBiome.Styles.DirtLayer,
			CaptureBiome.Styles.RockLayer,
			CaptureBiome.Styles.BloodMoon,
			CaptureBiome.Styles.Crimson,
			null,
			CaptureBiome.Styles.UndergroundDesert,
			CaptureBiome.Styles.Ocean,
			CaptureBiome.Styles.Mushroom
		};

		// Token: 0x04005C98 RID: 23704
		public readonly int WaterStyle;

		// Token: 0x04005C99 RID: 23705
		public readonly int BackgroundIndex;

		// Token: 0x04005C9A RID: 23706
		public readonly CaptureBiome.TileColorStyle TileColor;

		// Token: 0x0200046E RID: 1134
		public enum TileColorStyle
		{
			// Token: 0x04005C9C RID: 23708
			Normal,
			// Token: 0x04005C9D RID: 23709
			Jungle,
			// Token: 0x04005C9E RID: 23710
			Crimson,
			// Token: 0x04005C9F RID: 23711
			Corrupt,
			// Token: 0x04005CA0 RID: 23712
			Mushroom
		}

		// Token: 0x0200046F RID: 1135
		public class Sets
		{
			// Token: 0x02000470 RID: 1136
			public class WaterStyles
			{
				// Token: 0x04005CA1 RID: 23713
				public const int BloodMoon = 9;
			}
		}

		// Token: 0x02000471 RID: 1137
		public class Styles
		{
			// Token: 0x04005CA2 RID: 23714
			public static CaptureBiome Purity = new CaptureBiome(0, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CA3 RID: 23715
			public static CaptureBiome Purity2 = new CaptureBiome(10, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CA4 RID: 23716
			public static CaptureBiome Purity3 = new CaptureBiome(11, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CA5 RID: 23717
			public static CaptureBiome Purity4 = new CaptureBiome(12, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CA6 RID: 23718
			public static CaptureBiome Corruption = new CaptureBiome(1, 2, CaptureBiome.TileColorStyle.Corrupt);

			// Token: 0x04005CA7 RID: 23719
			public static CaptureBiome Jungle = new CaptureBiome(3, 3, CaptureBiome.TileColorStyle.Jungle);

			// Token: 0x04005CA8 RID: 23720
			public static CaptureBiome Hallow = new CaptureBiome(6, 4, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CA9 RID: 23721
			public static CaptureBiome Snow = new CaptureBiome(7, 5, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CAA RID: 23722
			public static CaptureBiome Desert = new CaptureBiome(2, 6, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CAB RID: 23723
			public static CaptureBiome DirtLayer = new CaptureBiome(0, 7, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CAC RID: 23724
			public static CaptureBiome RockLayer = new CaptureBiome(0, 8, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CAD RID: 23725
			public static CaptureBiome BloodMoon = new CaptureBiome(0, 9, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CAE RID: 23726
			public static CaptureBiome Crimson = new CaptureBiome(8, 10, CaptureBiome.TileColorStyle.Crimson);

			// Token: 0x04005CAF RID: 23727
			public static CaptureBiome UndergroundDesert = new CaptureBiome(2, 12, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CB0 RID: 23728
			public static CaptureBiome Ocean = new CaptureBiome(4, 13, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005CB1 RID: 23729
			public static CaptureBiome Mushroom = new CaptureBiome(9, 7, CaptureBiome.TileColorStyle.Mushroom);
		}

		// Token: 0x02000472 RID: 1138
		private enum BiomeChoiceIndex
		{
			// Token: 0x04005CB3 RID: 23731
			AutomatedForPlayer = -1,
			// Token: 0x04005CB4 RID: 23732
			Purity = 1,
			// Token: 0x04005CB5 RID: 23733
			Corruption,
			// Token: 0x04005CB6 RID: 23734
			Jungle,
			// Token: 0x04005CB7 RID: 23735
			Hallow,
			// Token: 0x04005CB8 RID: 23736
			Snow,
			// Token: 0x04005CB9 RID: 23737
			Desert,
			// Token: 0x04005CBA RID: 23738
			DirtLayer,
			// Token: 0x04005CBB RID: 23739
			RockLayer,
			// Token: 0x04005CBC RID: 23740
			Crimson,
			// Token: 0x04005CBD RID: 23741
			UndergroundDesert,
			// Token: 0x04005CBE RID: 23742
			Ocean,
			// Token: 0x04005CBF RID: 23743
			Mushroom
		}
	}
}
