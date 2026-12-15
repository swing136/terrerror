using System;
using Microsoft.Xna.Framework;

namespace Terraria.ID
{
	// Token: 0x02000415 RID: 1045
	public static class Colors
	{
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x00575060 File Offset: 0x00573260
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

		// Token: 0x06002ADD RID: 10973 RVA: 0x005750BD File Offset: 0x005732BD
		public static Color AlphaDarken(Color input)
		{
			return input * ((float)Main.mouseTextColor / 255f);
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x005750D4 File Offset: 0x005732D4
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

		// Token: 0x04002BF1 RID: 11249
		public static readonly Color RarityAmber = new Color(255, 175, 0);

		// Token: 0x04002BF2 RID: 11250
		public static readonly Color RarityTrash = new Color(130, 130, 130);

		// Token: 0x04002BF3 RID: 11251
		public static readonly Color RarityNormal = Color.White;

		// Token: 0x04002BF4 RID: 11252
		public static readonly Color RarityBlue = new Color(150, 150, 255);

		// Token: 0x04002BF5 RID: 11253
		public static readonly Color RarityGreen = new Color(150, 255, 150);

		// Token: 0x04002BF6 RID: 11254
		public static readonly Color RarityOrange = new Color(255, 200, 150);

		// Token: 0x04002BF7 RID: 11255
		public static readonly Color RarityRed = new Color(255, 150, 150);

		// Token: 0x04002BF8 RID: 11256
		public static readonly Color RarityPink = new Color(255, 150, 255);

		// Token: 0x04002BF9 RID: 11257
		public static readonly Color RarityPurple = new Color(210, 160, 255);

		// Token: 0x04002BFA RID: 11258
		public static readonly Color RarityLime = new Color(150, 255, 10);

		// Token: 0x04002BFB RID: 11259
		public static readonly Color RarityYellow = new Color(255, 255, 10);

		// Token: 0x04002BFC RID: 11260
		public static readonly Color RarityCyan = new Color(5, 200, 255);

		// Token: 0x04002BFD RID: 11261
		public static readonly Color CoinPlatinum = new Color(220, 220, 198);

		// Token: 0x04002BFE RID: 11262
		public static readonly Color CoinGold = new Color(224, 201, 92);

		// Token: 0x04002BFF RID: 11263
		public static readonly Color CoinSilver = new Color(181, 192, 193);

		// Token: 0x04002C00 RID: 11264
		public static readonly Color CoinCopper = new Color(246, 138, 96);

		// Token: 0x04002C01 RID: 11265
		public static readonly Color AmbientNPCGastropodLight = new Color(102, 0, 63);

		// Token: 0x04002C02 RID: 11266
		public static readonly Color JourneyMode = Color.Lerp(Color.HotPink, Color.White, 0.1f);

		// Token: 0x04002C03 RID: 11267
		public static readonly Color Mediumcore = new Color(1f, 0.6f, 0f);

		// Token: 0x04002C04 RID: 11268
		public static readonly Color Hardcore = new Color(1f, 0.15f, 0.1f);

		// Token: 0x04002C05 RID: 11269
		public static readonly Color LanternBG = new Color(120, 50, 20);

		// Token: 0x04002C06 RID: 11270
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

		// Token: 0x04002C07 RID: 11271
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

		// Token: 0x04002C08 RID: 11272
		public static readonly Color FancyUIFatButtonMouseOver = Main.OurFavoriteColor;

		// Token: 0x04002C09 RID: 11273
		public static readonly Color InventoryDefaultColor = new Color(63, 65, 151, 255);

		// Token: 0x04002C0A RID: 11274
		public static readonly Color InventoryDefaultColorWithOpacity = new Color(63, 65, 151, 255) * 0.785f;
	}
}
