using System;
using Microsoft.Xna.Framework;

namespace Terraria.ID
{
	// Token: 0x0200040E RID: 1038
	public static class Colors
	{
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06002982 RID: 10626 RVA: 0x0056994C File Offset: 0x00567B4C
		public static Color CurrentLiquidColor
		{
			get
			{
				Color color = Color.Transparent;
				bool flag = true;
				for (int i = 0; i < 11; i++)
				{
					if (Main.liquidAlpha[i] > 0f)
					{
						if (flag)
						{
							flag = false;
							color = Colors._liquidColors[i];
						}
						else
						{
							color = Color.Lerp(color, Colors._liquidColors[i], Main.liquidAlpha[i]);
						}
					}
				}
				return color;
			}
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x005699A9 File Offset: 0x00567BA9
		public static Color AlphaDarken(Color input)
		{
			return input * ((float)Main.mouseTextColor / 255f);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x005699C0 File Offset: 0x00567BC0
		public static Color GetSelectionGlowColor(bool isTileSelected, int averageTileLighting)
		{
			Color result;
			if (isTileSelected)
			{
				result = new Color(averageTileLighting, averageTileLighting, averageTileLighting / 3, averageTileLighting);
			}
			else
			{
				result = new Color(averageTileLighting / 2, averageTileLighting / 2, averageTileLighting / 2, averageTileLighting);
			}
			return result;
		}

		// Token: 0x04002CAB RID: 11435
		public static readonly Color RarityAmber = new Color(255, 175, 0);

		// Token: 0x04002CAC RID: 11436
		public static readonly Color RarityTrash = new Color(130, 130, 130);

		// Token: 0x04002CAD RID: 11437
		public static readonly Color RarityNormal = Color.White;

		// Token: 0x04002CAE RID: 11438
		public static readonly Color RarityBlue = new Color(150, 150, 255);

		// Token: 0x04002CAF RID: 11439
		public static readonly Color RarityGreen = new Color(150, 255, 150);

		// Token: 0x04002CB0 RID: 11440
		public static readonly Color RarityOrange = new Color(255, 200, 150);

		// Token: 0x04002CB1 RID: 11441
		public static readonly Color RarityRed = new Color(255, 150, 150);

		// Token: 0x04002CB2 RID: 11442
		public static readonly Color RarityPink = new Color(255, 150, 255);

		// Token: 0x04002CB3 RID: 11443
		public static readonly Color RarityPurple = new Color(210, 160, 255);

		// Token: 0x04002CB4 RID: 11444
		public static readonly Color RarityLime = new Color(150, 255, 10);

		// Token: 0x04002CB5 RID: 11445
		public static readonly Color RarityYellow = new Color(255, 255, 10);

		// Token: 0x04002CB6 RID: 11446
		public static readonly Color RarityCyan = new Color(5, 200, 255);

		// Token: 0x04002CB7 RID: 11447
		public static readonly Color CoinPlatinum = new Color(220, 220, 198);

		// Token: 0x04002CB8 RID: 11448
		public static readonly Color CoinGold = new Color(224, 201, 92);

		// Token: 0x04002CB9 RID: 11449
		public static readonly Color CoinSilver = new Color(181, 192, 193);

		// Token: 0x04002CBA RID: 11450
		public static readonly Color CoinCopper = new Color(246, 138, 96);

		// Token: 0x04002CBB RID: 11451
		public static readonly Color AmbientNPCGastropodLight = new Color(102, 0, 63);

		// Token: 0x04002CBC RID: 11452
		public static readonly Color JourneyMode = Color.Lerp(Color.HotPink, Color.White, 0.1f);

		// Token: 0x04002CBD RID: 11453
		public static readonly Color Mediumcore = new Color(1f, 0.6f, 0f);

		// Token: 0x04002CBE RID: 11454
		public static readonly Color Hardcore = new Color(1f, 0.15f, 0.1f);

		// Token: 0x04002CBF RID: 11455
		public static readonly Color LanternBG = new Color(120, 50, 20);

		// Token: 0x04002CC0 RID: 11456
		public static readonly Color[] _waterfallColors = new Color[]
		{
			new Color(9, 61, 191),
			new Color(253, 32, 3),
			new Color(143, 143, 143),
			new Color(59, 29, 131),
			new Color(7, 145, 142),
			new Color(171, 11, 209),
			new Color(9, 137, 191),
			new Color(168, 106, 32),
			new Color(36, 60, 148),
			new Color(65, 59, 101),
			new Color(200, 0, 0),
			default(Color),
			default(Color),
			new Color(177, 54, 79),
			new Color(255, 156, 12),
			new Color(91, 34, 104),
			new Color(102, 104, 34),
			new Color(34, 43, 104),
			new Color(34, 104, 38),
			new Color(104, 34, 34),
			new Color(76, 79, 102),
			new Color(104, 61, 34)
		};

		// Token: 0x04002CC1 RID: 11457
		public static readonly Color[] _liquidColors = new Color[]
		{
			new Color(9, 61, 191),
			new Color(253, 32, 3),
			new Color(59, 29, 131),
			new Color(7, 145, 142),
			new Color(171, 11, 209),
			new Color(9, 137, 191),
			new Color(168, 106, 32),
			new Color(36, 60, 148),
			new Color(65, 59, 101),
			new Color(200, 0, 0),
			new Color(177, 54, 79),
			new Color(255, 156, 12)
		};

		// Token: 0x04002CC2 RID: 11458
		public static readonly Color FancyUIFatButtonMouseOver = Main.OurFavoriteColor;

		// Token: 0x04002CC3 RID: 11459
		public static readonly Color InventoryDefaultColor = new Color(63, 65, 151, 255);

		// Token: 0x04002CC4 RID: 11460
		public static readonly Color InventoryDefaultColorWithOpacity = new Color(63, 65, 151, 255) * 0.785f;
	}
}
