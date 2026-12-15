using System;

namespace Terraria.Graphics.Capture
{
	// Token: 0x02000464 RID: 1124
	public class CaptureBiome
	{
		// Token: 0x06002AF0 RID: 10992 RVA: 0x0058DE87 File Offset: 0x0058C087
		public CaptureBiome(int backgroundIndex, int waterStyle, CaptureBiome.TileColorStyle tileColorStyle = CaptureBiome.TileColorStyle.Normal)
		{
			this.BackgroundIndex = backgroundIndex;
			this.WaterStyle = waterStyle;
			this.TileColor = tileColorStyle;
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x0058DEA4 File Offset: 0x0058C0A4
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

		// Token: 0x06002AF2 RID: 10994 RVA: 0x0058DF58 File Offset: 0x0058C158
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

		// Token: 0x06002AF3 RID: 10995 RVA: 0x0058DF98 File Offset: 0x0058C198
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

		// Token: 0x06002AF4 RID: 10996 RVA: 0x0058E038 File Offset: 0x0058C238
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

		// Token: 0x04005C07 RID: 23559
		public static readonly CaptureBiome DefaultPurity = new CaptureBiome(0, 0, CaptureBiome.TileColorStyle.Normal);

		// Token: 0x04005C08 RID: 23560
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

		// Token: 0x04005C09 RID: 23561
		public readonly int WaterStyle;

		// Token: 0x04005C0A RID: 23562
		public readonly int BackgroundIndex;

		// Token: 0x04005C0B RID: 23563
		public readonly CaptureBiome.TileColorStyle TileColor;

		// Token: 0x02000465 RID: 1125
		public enum TileColorStyle
		{
			// Token: 0x04005C0D RID: 23565
			Normal,
			// Token: 0x04005C0E RID: 23566
			Jungle,
			// Token: 0x04005C0F RID: 23567
			Crimson,
			// Token: 0x04005C10 RID: 23568
			Corrupt,
			// Token: 0x04005C11 RID: 23569
			Mushroom
		}

		// Token: 0x02000466 RID: 1126
		public class Sets
		{
			// Token: 0x02000467 RID: 1127
			public class WaterStyles
			{
				// Token: 0x04005C12 RID: 23570
				public const int BloodMoon = 9;
			}
		}

		// Token: 0x02000468 RID: 1128
		public class Styles
		{
			// Token: 0x04005C13 RID: 23571
			public static CaptureBiome Purity = new CaptureBiome(0, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C14 RID: 23572
			public static CaptureBiome Purity2 = new CaptureBiome(10, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C15 RID: 23573
			public static CaptureBiome Purity3 = new CaptureBiome(11, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C16 RID: 23574
			public static CaptureBiome Purity4 = new CaptureBiome(12, 0, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C17 RID: 23575
			public static CaptureBiome Corruption = new CaptureBiome(1, 2, CaptureBiome.TileColorStyle.Corrupt);

			// Token: 0x04005C18 RID: 23576
			public static CaptureBiome Jungle = new CaptureBiome(3, 3, CaptureBiome.TileColorStyle.Jungle);

			// Token: 0x04005C19 RID: 23577
			public static CaptureBiome Hallow = new CaptureBiome(6, 4, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C1A RID: 23578
			public static CaptureBiome Snow = new CaptureBiome(7, 5, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C1B RID: 23579
			public static CaptureBiome Desert = new CaptureBiome(2, 6, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C1C RID: 23580
			public static CaptureBiome DirtLayer = new CaptureBiome(0, 7, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C1D RID: 23581
			public static CaptureBiome RockLayer = new CaptureBiome(0, 8, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C1E RID: 23582
			public static CaptureBiome BloodMoon = new CaptureBiome(0, 9, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C1F RID: 23583
			public static CaptureBiome Crimson = new CaptureBiome(8, 10, CaptureBiome.TileColorStyle.Crimson);

			// Token: 0x04005C20 RID: 23584
			public static CaptureBiome UndergroundDesert = new CaptureBiome(2, 12, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C21 RID: 23585
			public static CaptureBiome Ocean = new CaptureBiome(4, 13, CaptureBiome.TileColorStyle.Normal);

			// Token: 0x04005C22 RID: 23586
			public static CaptureBiome Mushroom = new CaptureBiome(9, 7, CaptureBiome.TileColorStyle.Mushroom);
		}

		// Token: 0x02000469 RID: 1129
		private enum BiomeChoiceIndex
		{
			// Token: 0x04005C24 RID: 23588
			AutomatedForPlayer = -1,
			// Token: 0x04005C25 RID: 23589
			Purity = 1,
			// Token: 0x04005C26 RID: 23590
			Corruption,
			// Token: 0x04005C27 RID: 23591
			Jungle,
			// Token: 0x04005C28 RID: 23592
			Hallow,
			// Token: 0x04005C29 RID: 23593
			Snow,
			// Token: 0x04005C2A RID: 23594
			Desert,
			// Token: 0x04005C2B RID: 23595
			DirtLayer,
			// Token: 0x04005C2C RID: 23596
			RockLayer,
			// Token: 0x04005C2D RID: 23597
			Crimson,
			// Token: 0x04005C2E RID: 23598
			UndergroundDesert,
			// Token: 0x04005C2F RID: 23599
			Ocean,
			// Token: 0x04005C30 RID: 23600
			Mushroom
		}
	}
}
