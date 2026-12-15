using System;
using System.Collections.Generic;
using Terraria.Utilities;

namespace Terraria.GameContent
{
	// Token: 0x020004ED RID: 1261
	public class FlexibleTileWand
	{
		// Token: 0x06002EEC RID: 12012 RVA: 0x005B1C92 File Offset: 0x005AFE92
		public static FlexibleTileWand ExposedGem(int itemId, int style)
		{
			return FlexibleTileWand.CreateSingleTileWand(itemId, 178, new int[]
			{
				style,
				style + 7,
				style + 14
			}).WithoutAmmoIcon().WithoutAmmoConsumption();
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x005B1CC0 File Offset: 0x005AFEC0
		public FlexibleTileWand WithoutAmmoIcon()
		{
			this.ShowsHoverAmmoIcon = false;
			return this;
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x005B1CCA File Offset: 0x005AFECA
		public FlexibleTileWand WithoutAmmoConsumption()
		{
			this.ConsumesAmmoItem = false;
			return this;
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x005B1CD4 File Offset: 0x005AFED4
		public FlexibleTileWand WithConsumingFavorites()
		{
			this.CanConsumeFavorites = true;
			return this;
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x005B1CE0 File Offset: 0x005AFEE0
		public void AddVariation(int itemType, int tileIdToPlace, int tileStyleToPlace)
		{
			FlexibleTileWand.OptionBucket optionBucket;
			if (!this._options.TryGetValue(itemType, out optionBucket))
			{
				optionBucket = (this._options[itemType] = new FlexibleTileWand.OptionBucket(itemType));
			}
			optionBucket.Options.Add(new FlexibleTileWand.PlacementOption
			{
				TileIdToPlace = tileIdToPlace,
				TileStyleToPlace = tileStyleToPlace
			});
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x005B1D34 File Offset: 0x005AFF34
		public void AddVariations(int itemType, int tileIdToPlace, params int[] stylesToPlace)
		{
			foreach (int tileStyleToPlace in stylesToPlace)
			{
				this.AddVariation(itemType, tileIdToPlace, tileStyleToPlace);
			}
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x005B1D5C File Offset: 0x005AFF5C
		public void AddVariationsWithOffset(int itemType, int tileIdToPlace, int offset, params int[] stylesToPlace)
		{
			for (int i = 0; i < stylesToPlace.Length; i++)
			{
				int tileStyleToPlace = offset + stylesToPlace[i];
				this.AddVariation(itemType, tileIdToPlace, tileStyleToPlace);
			}
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x005B1D88 File Offset: 0x005AFF88
		public void AddVariations_ByRow(int itemType, int tileIdToPlace, int variationsPerRow, params int[] rows)
		{
			for (int i = 0; i < rows.Length; i++)
			{
				for (int j = 0; j < variationsPerRow; j++)
				{
					int tileStyleToPlace = rows[i] * variationsPerRow + j;
					this.AddVariation(itemType, tileIdToPlace, tileStyleToPlace);
				}
			}
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x005B1DC4 File Offset: 0x005AFFC4
		public bool TryGetPlacementOption(Player player, int randomSeed, int selectCycleOffset, out FlexibleTileWand.PlacementOption option, out Item itemToConsume)
		{
			option = null;
			itemToConsume = null;
			Item[] inventory = player.inventory;
			int num = 1;
			for (int i = 0; i < 58 + num; i++)
			{
				if (i < 50 || i >= 54)
				{
					Item item = inventory[i];
					FlexibleTileWand.OptionBucket optionBucket;
					if (!item.IsAir && (this.CanConsumeFavorites || !item.favorited) && this._options.TryGetValue(item.type, out optionBucket))
					{
						this._random.SetSeed(randomSeed);
						option = optionBucket.GetOptionWithCycling(selectCycleOffset);
						itemToConsume = item;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x005B1E4C File Offset: 0x005B004C
		public static FlexibleTileWand CreateRubblePlacerLarge()
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			int tileIdToPlace = 647;
			flexibleTileWand.AddVariations(154, tileIdToPlace, new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5,
				6
			});
			flexibleTileWand.AddVariations(3, tileIdToPlace, new int[]
			{
				7,
				8,
				9,
				10,
				11,
				12,
				13,
				14,
				15
			});
			flexibleTileWand.AddVariations(71, tileIdToPlace, new int[]
			{
				16,
				17
			});
			flexibleTileWand.AddVariations(72, tileIdToPlace, new int[]
			{
				18,
				19
			});
			flexibleTileWand.AddVariations(73, tileIdToPlace, new int[]
			{
				20,
				21
			});
			flexibleTileWand.AddVariations(9, tileIdToPlace, new int[]
			{
				22,
				23,
				24,
				25
			});
			flexibleTileWand.AddVariations(593, tileIdToPlace, new int[]
			{
				26,
				27,
				28,
				29,
				30,
				31
			});
			flexibleTileWand.AddVariations(183, tileIdToPlace, new int[]
			{
				32,
				33,
				34
			});
			tileIdToPlace = 648;
			flexibleTileWand.AddVariations(195, tileIdToPlace, new int[]
			{
				0,
				1,
				2
			});
			flexibleTileWand.AddVariations(195, tileIdToPlace, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(174, tileIdToPlace, new int[]
			{
				6,
				7,
				8
			});
			flexibleTileWand.AddVariation(4144, 706, 0);
			flexibleTileWand.AddVariations(150, tileIdToPlace, new int[]
			{
				9,
				10,
				11,
				12,
				13
			});
			flexibleTileWand.AddVariations(3, tileIdToPlace, new int[]
			{
				14,
				15,
				16
			});
			flexibleTileWand.AddVariations(989, tileIdToPlace, new int[]
			{
				17
			});
			flexibleTileWand.AddVariations(1101, tileIdToPlace, new int[]
			{
				18,
				19,
				20
			});
			flexibleTileWand.AddVariations(9, tileIdToPlace, new int[]
			{
				21,
				22
			});
			flexibleTileWand.AddVariations(9, tileIdToPlace, new int[]
			{
				23,
				24,
				25,
				26,
				27,
				28
			});
			flexibleTileWand.AddVariations(3271, tileIdToPlace, new int[]
			{
				29,
				30,
				31,
				32,
				33,
				34
			});
			flexibleTileWand.AddVariations(3086, tileIdToPlace, new int[]
			{
				35,
				36,
				37,
				38,
				39,
				40
			});
			flexibleTileWand.AddVariations(3081, tileIdToPlace, new int[]
			{
				41,
				42,
				43,
				44,
				45,
				46
			});
			flexibleTileWand.AddVariations(62, tileIdToPlace, new int[]
			{
				47,
				48,
				49
			});
			flexibleTileWand.AddVariations(62, tileIdToPlace, new int[]
			{
				50,
				51
			});
			flexibleTileWand.AddVariations(154, tileIdToPlace, new int[]
			{
				52,
				53,
				54
			});
			tileIdToPlace = 651;
			flexibleTileWand.AddVariations(195, tileIdToPlace, new int[]
			{
				0,
				1,
				2
			});
			flexibleTileWand.AddVariations(62, tileIdToPlace, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(331, tileIdToPlace, new int[]
			{
				6,
				7,
				8
			});
			flexibleTileWand.AddVariation(501, 704, 0);
			tileIdToPlace = 705;
			flexibleTileWand.AddVariations(276, tileIdToPlace, new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5,
				6,
				7,
				8
			});
			flexibleTileWand.AddVariations(369, tileIdToPlace, new int[]
			{
				9,
				10,
				11,
				12,
				13,
				14,
				15,
				16,
				17
			});
			flexibleTileWand.AddVariations(2171, tileIdToPlace, new int[]
			{
				18,
				19,
				20,
				21,
				22,
				23,
				24,
				25,
				26
			});
			flexibleTileWand.AddVariations(59, tileIdToPlace, new int[]
			{
				27,
				28,
				29,
				30,
				31,
				32,
				33,
				34,
				35
			});
			return flexibleTileWand;
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x005B21D0 File Offset: 0x005B03D0
		public static FlexibleTileWand CreateRubblePlacerMedium()
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			ushort tileIdToPlace = 652;
			flexibleTileWand.AddVariations(195, (int)tileIdToPlace, new int[]
			{
				0,
				1,
				2
			});
			flexibleTileWand.AddVariations(62, (int)tileIdToPlace, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(331, (int)tileIdToPlace, new int[]
			{
				6,
				7,
				8,
				9,
				10,
				11
			});
			tileIdToPlace = 649;
			flexibleTileWand.AddVariations(3, (int)tileIdToPlace, new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(154, (int)tileIdToPlace, new int[]
			{
				6,
				7,
				8,
				9,
				10
			});
			flexibleTileWand.AddVariations(154, (int)tileIdToPlace, new int[]
			{
				11,
				12,
				13,
				14,
				15
			});
			flexibleTileWand.AddVariations(71, (int)tileIdToPlace, new int[]
			{
				16
			});
			flexibleTileWand.AddVariations(72, (int)tileIdToPlace, new int[]
			{
				17
			});
			flexibleTileWand.AddVariations(73, (int)tileIdToPlace, new int[]
			{
				18
			});
			flexibleTileWand.AddVariations(181, (int)tileIdToPlace, new int[]
			{
				19
			});
			flexibleTileWand.AddVariations(180, (int)tileIdToPlace, new int[]
			{
				20
			});
			flexibleTileWand.AddVariations(177, (int)tileIdToPlace, new int[]
			{
				21
			});
			flexibleTileWand.AddVariations(179, (int)tileIdToPlace, new int[]
			{
				22
			});
			flexibleTileWand.AddVariations(178, (int)tileIdToPlace, new int[]
			{
				23
			});
			flexibleTileWand.AddVariations(182, (int)tileIdToPlace, new int[]
			{
				24
			});
			flexibleTileWand.AddVariations(593, (int)tileIdToPlace, new int[]
			{
				25,
				26,
				27,
				28,
				29,
				30
			});
			flexibleTileWand.AddVariations(9, (int)tileIdToPlace, new int[]
			{
				31,
				32,
				33
			});
			flexibleTileWand.AddVariations(150, (int)tileIdToPlace, new int[]
			{
				34,
				35,
				36,
				37
			});
			flexibleTileWand.AddVariations(3, (int)tileIdToPlace, new int[]
			{
				38,
				39,
				40
			});
			flexibleTileWand.AddVariations(3271, (int)tileIdToPlace, new int[]
			{
				41,
				42,
				43,
				44,
				45,
				46
			});
			flexibleTileWand.AddVariations(3086, (int)tileIdToPlace, new int[]
			{
				47,
				48,
				49,
				50,
				51,
				52
			});
			flexibleTileWand.AddVariations(3081, (int)tileIdToPlace, new int[]
			{
				53,
				54,
				55,
				56,
				57,
				58
			});
			flexibleTileWand.AddVariations(62, (int)tileIdToPlace, new int[]
			{
				59,
				60,
				61
			});
			flexibleTileWand.AddVariations(169, (int)tileIdToPlace, new int[]
			{
				62,
				63,
				65,
				66,
				67
			});
			flexibleTileWand.AddVariations(276, (int)tileIdToPlace, new int[]
			{
				64
			});
			flexibleTileWand.AddVariations(1291, 702, new int[]
			{
				0,
				1,
				2
			});
			flexibleTileWand.AddVariations(5667, 751, new int[1]);
			return flexibleTileWand;
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x005B24A0 File Offset: 0x005B06A0
		public static FlexibleTileWand CreateRubblePlacerSmall()
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			ushort tileIdToPlace = 650;
			flexibleTileWand.AddVariations(3, (int)tileIdToPlace, new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(2, (int)tileIdToPlace, new int[]
			{
				6,
				7,
				8,
				9,
				10,
				11
			});
			flexibleTileWand.AddVariations(154, (int)tileIdToPlace, new int[]
			{
				12,
				13,
				14,
				15,
				16,
				17,
				18,
				19
			});
			flexibleTileWand.AddVariations(154, (int)tileIdToPlace, new int[]
			{
				20,
				21,
				22,
				23,
				24,
				25,
				26,
				27
			});
			flexibleTileWand.AddVariations(9, (int)tileIdToPlace, new int[]
			{
				28,
				29,
				30,
				31,
				32
			});
			flexibleTileWand.AddVariations(9, (int)tileIdToPlace, new int[]
			{
				33,
				34,
				35
			});
			flexibleTileWand.AddVariations(593, (int)tileIdToPlace, new int[]
			{
				36,
				37,
				38,
				39,
				40,
				41
			});
			flexibleTileWand.AddVariations(664, (int)tileIdToPlace, new int[]
			{
				42,
				43,
				44,
				45,
				46,
				47
			});
			flexibleTileWand.AddVariations(150, (int)tileIdToPlace, new int[]
			{
				48,
				49,
				50,
				51,
				52,
				53
			});
			flexibleTileWand.AddVariations(3271, (int)tileIdToPlace, new int[]
			{
				54,
				55,
				56,
				57,
				58,
				59
			});
			flexibleTileWand.AddVariations(3086, (int)tileIdToPlace, new int[]
			{
				60,
				61,
				62,
				63,
				64,
				65
			});
			flexibleTileWand.AddVariations(3081, (int)tileIdToPlace, new int[]
			{
				66,
				67,
				68,
				69,
				70,
				71
			});
			flexibleTileWand.AddVariations(62, (int)tileIdToPlace, new int[]
			{
				72
			});
			flexibleTileWand.AddVariations(169, (int)tileIdToPlace, new int[]
			{
				73,
				74,
				76,
				78,
				79,
				80,
				81
			});
			flexibleTileWand.AddVariations(276, (int)tileIdToPlace, new int[]
			{
				75,
				77
			});
			flexibleTileWand.AddVariation(5114, 700, 0);
			flexibleTileWand.AddVariation(5333, 701, 0);
			flexibleTileWand.AddVariations(208, 703, new int[]
			{
				6,
				7
			});
			flexibleTileWand.AddVariations(331, 703, new int[]
			{
				8
			});
			flexibleTileWand.AddVariations(223, 703, new int[]
			{
				9
			});
			flexibleTileWand.AddVariation(165, 707, 5);
			return flexibleTileWand;
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x005B26DB File Offset: 0x005B08DB
		public static FlexibleTileWand CreateSingleTileWand(int itemIdToConsume, int TileTypeToplace, params int[] stylesToPlace)
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			flexibleTileWand.AddVariations(itemIdToConsume, TileTypeToplace, stylesToPlace);
			return flexibleTileWand;
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x005B26EC File Offset: 0x005B08EC
		public static FlexibleTileWand CreateMiteyTitey()
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			ushort tileIdToPlace = 693;
			flexibleTileWand.AddVariations(664, (int)tileIdToPlace, new int[]
			{
				0,
				1,
				2
			});
			flexibleTileWand.AddVariations(3, (int)tileIdToPlace, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(1124, (int)tileIdToPlace, new int[]
			{
				9,
				10,
				11
			});
			flexibleTileWand.AddVariations(409, (int)tileIdToPlace, new int[]
			{
				12,
				13,
				14
			});
			flexibleTileWand.AddVariations(61, (int)tileIdToPlace, new int[]
			{
				15,
				16,
				17
			});
			flexibleTileWand.AddVariations(836, (int)tileIdToPlace, new int[]
			{
				18,
				19,
				20
			});
			flexibleTileWand.AddVariations(3271, (int)tileIdToPlace, new int[]
			{
				21,
				22,
				23
			});
			flexibleTileWand.AddVariations(3086, (int)tileIdToPlace, new int[]
			{
				24,
				25,
				26
			});
			flexibleTileWand.AddVariations(3081, (int)tileIdToPlace, new int[]
			{
				27,
				28,
				29
			});
			flexibleTileWand.AddVariations(834, (int)tileIdToPlace, new int[]
			{
				30,
				31,
				32
			});
			flexibleTileWand.AddVariations(833, (int)tileIdToPlace, new int[]
			{
				33,
				34,
				35
			});
			flexibleTileWand.AddVariations(835, (int)tileIdToPlace, new int[]
			{
				36,
				37,
				38
			});
			int offset = 39;
			flexibleTileWand.AddVariationsWithOffset(3, (int)tileIdToPlace, offset, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariationsWithOffset(1124, (int)tileIdToPlace, offset, new int[]
			{
				9,
				10,
				11
			});
			flexibleTileWand.AddVariationsWithOffset(409, (int)tileIdToPlace, offset, new int[]
			{
				12,
				13,
				14
			});
			flexibleTileWand.AddVariationsWithOffset(61, (int)tileIdToPlace, offset, new int[]
			{
				15,
				16,
				17
			});
			flexibleTileWand.AddVariationsWithOffset(836, (int)tileIdToPlace, offset, new int[]
			{
				18,
				19,
				20
			});
			flexibleTileWand.AddVariationsWithOffset(3271, (int)tileIdToPlace, offset, new int[]
			{
				21,
				22,
				23
			});
			flexibleTileWand.AddVariationsWithOffset(3086, (int)tileIdToPlace, offset, new int[]
			{
				24,
				25,
				26
			});
			flexibleTileWand.AddVariationsWithOffset(3081, (int)tileIdToPlace, offset, new int[]
			{
				27,
				28,
				29
			});
			tileIdToPlace = 694;
			flexibleTileWand.AddVariations(664, (int)tileIdToPlace, new int[]
			{
				0,
				1,
				2
			});
			flexibleTileWand.AddVariations(3, (int)tileIdToPlace, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariations(150, (int)tileIdToPlace, new int[]
			{
				6,
				7,
				8
			});
			flexibleTileWand.AddVariations(409, (int)tileIdToPlace, new int[]
			{
				12,
				13,
				14
			});
			flexibleTileWand.AddVariations(61, (int)tileIdToPlace, new int[]
			{
				15,
				16,
				17
			});
			flexibleTileWand.AddVariations(836, (int)tileIdToPlace, new int[]
			{
				18,
				19,
				20
			});
			flexibleTileWand.AddVariations(3271, (int)tileIdToPlace, new int[]
			{
				21,
				22,
				23
			});
			flexibleTileWand.AddVariations(3086, (int)tileIdToPlace, new int[]
			{
				24,
				25,
				26
			});
			flexibleTileWand.AddVariations(3081, (int)tileIdToPlace, new int[]
			{
				27,
				28,
				29
			});
			flexibleTileWand.AddVariations(834, (int)tileIdToPlace, new int[]
			{
				30,
				31,
				32
			});
			flexibleTileWand.AddVariations(833, (int)tileIdToPlace, new int[]
			{
				33,
				34,
				35
			});
			flexibleTileWand.AddVariations(835, (int)tileIdToPlace, new int[]
			{
				36,
				37,
				38
			});
			flexibleTileWand.AddVariationsWithOffset(3, (int)tileIdToPlace, offset, new int[]
			{
				3,
				4,
				5
			});
			flexibleTileWand.AddVariationsWithOffset(409, (int)tileIdToPlace, offset, new int[]
			{
				12,
				13,
				14
			});
			flexibleTileWand.AddVariationsWithOffset(61, (int)tileIdToPlace, offset, new int[]
			{
				15,
				16,
				17
			});
			flexibleTileWand.AddVariationsWithOffset(836, (int)tileIdToPlace, offset, new int[]
			{
				18,
				19,
				20
			});
			flexibleTileWand.AddVariationsWithOffset(3271, (int)tileIdToPlace, offset, new int[]
			{
				21,
				22,
				23
			});
			flexibleTileWand.AddVariationsWithOffset(3086, (int)tileIdToPlace, offset, new int[]
			{
				24,
				25,
				26
			});
			flexibleTileWand.AddVariationsWithOffset(3081, (int)tileIdToPlace, offset, new int[]
			{
				27,
				28,
				29
			});
			return flexibleTileWand;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x005B2B68 File Offset: 0x005B0D68
		public static FlexibleTileWand CreatePortableKiln()
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			int variationsPerRow = 3;
			int tileIdToPlace = 653;
			flexibleTileWand.AddVariations_ByRow(133, tileIdToPlace, variationsPerRow, new int[]
			{
				0,
				1,
				2,
				3
			});
			flexibleTileWand.AddVariations_ByRow(664, tileIdToPlace, variationsPerRow, new int[]
			{
				4,
				5,
				6
			});
			flexibleTileWand.AddVariations_ByRow(4564, tileIdToPlace, variationsPerRow, new int[]
			{
				7,
				8,
				9
			});
			flexibleTileWand.AddVariations_ByRow(154, tileIdToPlace, variationsPerRow, new int[]
			{
				10,
				11,
				12
			});
			flexibleTileWand.AddVariations_ByRow(173, tileIdToPlace, variationsPerRow, new int[]
			{
				13,
				14,
				15
			});
			flexibleTileWand.AddVariations_ByRow(61, tileIdToPlace, variationsPerRow, new int[]
			{
				16,
				17,
				18
			});
			flexibleTileWand.AddVariations_ByRow(150, tileIdToPlace, variationsPerRow, new int[]
			{
				19,
				20,
				21
			});
			flexibleTileWand.AddVariations_ByRow(836, tileIdToPlace, variationsPerRow, new int[]
			{
				22,
				23,
				24
			});
			flexibleTileWand.AddVariations_ByRow(3272, tileIdToPlace, variationsPerRow, new int[]
			{
				25,
				26,
				27
			});
			flexibleTileWand.AddVariations_ByRow(1101, tileIdToPlace, variationsPerRow, new int[]
			{
				28,
				29,
				30
			});
			flexibleTileWand.AddVariations_ByRow(3081, tileIdToPlace, variationsPerRow, new int[]
			{
				31,
				32,
				33
			});
			flexibleTileWand.AddVariations_ByRow(3271, tileIdToPlace, variationsPerRow, new int[]
			{
				34,
				35,
				36
			});
			return flexibleTileWand;
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x005B2D1C File Offset: 0x005B0F1C
		// Note: this type is marked as 'beforefieldinit'.
		static FlexibleTileWand()
		{
			int itemIdToConsume = 5472;
			int tileTypeToplace = 698;
			int[] array = new int[3];
			array[0] = 1;
			array[1] = 2;
			FlexibleTileWand.DeadCellsDisplayJar = FlexibleTileWand.CreateSingleTileWand(itemIdToConsume, tileTypeToplace, array).WithoutAmmoIcon().WithoutAmmoConsumption();
			FlexibleTileWand.Amethyst = FlexibleTileWand.ExposedGem(181, 0);
			FlexibleTileWand.Topaz = FlexibleTileWand.ExposedGem(180, 1);
			FlexibleTileWand.Sapphire = FlexibleTileWand.ExposedGem(177, 2);
			FlexibleTileWand.Emerald = FlexibleTileWand.ExposedGem(179, 3);
			FlexibleTileWand.Ruby = FlexibleTileWand.ExposedGem(178, 4);
			FlexibleTileWand.Diamond = FlexibleTileWand.ExposedGem(182, 5);
			FlexibleTileWand.Amber = FlexibleTileWand.ExposedGem(999, 6);
			FlexibleTileWand.Explosives = FlexibleTileWand.CreateSingleTileWand(580, 141, new int[]
			{
				0,
				1
			}).WithoutAmmoIcon().WithoutAmmoConsumption();
			FlexibleTileWand.CrystalShard = FlexibleTileWand.CreateSingleTileWand(502, 129, new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5,
				6,
				7,
				8,
				9,
				10,
				11,
				12,
				13,
				14,
				15,
				16,
				17
			}).WithoutAmmoIcon().WithoutAmmoConsumption();
			FlexibleTileWand.GiantTiki = FlexibleTileWand.CreateSingleTileWand(6147, 753, new int[]
			{
				0,
				1,
				2
			}).WithoutAmmoIcon().WithoutAmmoConsumption();
		}

		// Token: 0x04005F51 RID: 24401
		public static FlexibleTileWand RubblePlacementSmall = FlexibleTileWand.CreateRubblePlacerSmall();

		// Token: 0x04005F52 RID: 24402
		public static FlexibleTileWand RubblePlacementMedium = FlexibleTileWand.CreateRubblePlacerMedium();

		// Token: 0x04005F53 RID: 24403
		public static FlexibleTileWand RubblePlacementLarge = FlexibleTileWand.CreateRubblePlacerLarge();

		// Token: 0x04005F54 RID: 24404
		public static FlexibleTileWand MiteyTitey = FlexibleTileWand.CreateMiteyTitey();

		// Token: 0x04005F55 RID: 24405
		public static FlexibleTileWand SandCastleBucket = FlexibleTileWand.CreateSingleTileWand(169, 552, new int[]
		{
			0,
			1,
			2,
			3
		}).WithoutAmmoIcon();

		// Token: 0x04005F56 RID: 24406
		public static FlexibleTileWand GardenGnome = FlexibleTileWand.CreateSingleTileWand(4609, 567, new int[]
		{
			0,
			1,
			2,
			3,
			4
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F57 RID: 24407
		public static FlexibleTileWand Coral = FlexibleTileWand.CreateSingleTileWand(275, 81, new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F58 RID: 24408
		public static FlexibleTileWand Seashell = FlexibleTileWand.CreateSingleTileWand(2625, 324, new int[]
		{
			0,
			1,
			2
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F59 RID: 24409
		public static FlexibleTileWand Starfish = FlexibleTileWand.CreateSingleTileWand(2626, 324, new int[]
		{
			3,
			4,
			5
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F5A RID: 24410
		public static FlexibleTileWand LightningWhelkShell = FlexibleTileWand.CreateSingleTileWand(4072, 324, new int[]
		{
			6,
			7,
			8
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F5B RID: 24411
		public static FlexibleTileWand TulipShell = FlexibleTileWand.CreateSingleTileWand(4073, 324, new int[]
		{
			9,
			10,
			11
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F5C RID: 24412
		public static FlexibleTileWand JunoniaShell = FlexibleTileWand.CreateSingleTileWand(4071, 324, new int[]
		{
			12,
			13,
			14
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F5D RID: 24413
		public static FlexibleTileWand JackoLantern = FlexibleTileWand.CreateSingleTileWand(1813, 35, new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F5E RID: 24414
		public static FlexibleTileWand Catacomb = FlexibleTileWand.CreateSingleTileWand(1417, 241, new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F5F RID: 24415
		public static FlexibleTileWand Present = FlexibleTileWand.CreateSingleTileWand(1869, 36, new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			7
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F60 RID: 24416
		public static FlexibleTileWand PartyPresent = FlexibleTileWand.CreateSingleTileWand(3749, 457, new int[]
		{
			0,
			1,
			2,
			3,
			4
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F61 RID: 24417
		public static FlexibleTileWand Book = FlexibleTileWand.CreateSingleTileWand(149, 50, new int[]
		{
			0,
			1,
			2,
			3,
			4
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F62 RID: 24418
		public static FlexibleTileWand LawnFlamingo = FlexibleTileWand.CreateSingleTileWand(4420, 545, new int[]
		{
			0,
			1
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04005F63 RID: 24419
		public static FlexibleTileWand PortableKiln = FlexibleTileWand.CreatePortableKiln();

		// Token: 0x04005F64 RID: 24420
		public static FlexibleTileWand DeadCellsDisplayJar;

		// Token: 0x04005F65 RID: 24421
		public static FlexibleTileWand Amethyst;

		// Token: 0x04005F66 RID: 24422
		public static FlexibleTileWand Topaz;

		// Token: 0x04005F67 RID: 24423
		public static FlexibleTileWand Sapphire;

		// Token: 0x04005F68 RID: 24424
		public static FlexibleTileWand Emerald;

		// Token: 0x04005F69 RID: 24425
		public static FlexibleTileWand Ruby;

		// Token: 0x04005F6A RID: 24426
		public static FlexibleTileWand Diamond;

		// Token: 0x04005F6B RID: 24427
		public static FlexibleTileWand Amber;

		// Token: 0x04005F6C RID: 24428
		public static FlexibleTileWand Explosives;

		// Token: 0x04005F6D RID: 24429
		public static FlexibleTileWand CrystalShard;

		// Token: 0x04005F6E RID: 24430
		public static FlexibleTileWand GiantTiki;

		// Token: 0x04005F6F RID: 24431
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x04005F70 RID: 24432
		private Dictionary<int, FlexibleTileWand.OptionBucket> _options = new Dictionary<int, FlexibleTileWand.OptionBucket>();

		// Token: 0x04005F71 RID: 24433
		public bool ConsumesAmmoItem = true;

		// Token: 0x04005F72 RID: 24434
		public bool ShowsHoverAmmoIcon = true;

		// Token: 0x04005F73 RID: 24435
		public bool CanConsumeFavorites = true;

		// Token: 0x020004EE RID: 1262
		private class OptionBucket
		{
			// Token: 0x06002EFD RID: 12029 RVA: 0x005B30F4 File Offset: 0x005B12F4
			public OptionBucket(int itemTypeToConsume)
			{
				this.ItemTypeToConsume = itemTypeToConsume;
				this.Options = new List<FlexibleTileWand.PlacementOption>();
			}

			// Token: 0x06002EFE RID: 12030 RVA: 0x005B310E File Offset: 0x005B130E
			public FlexibleTileWand.PlacementOption GetRandomOption(UnifiedRandom random)
			{
				return this.Options[random.Next(this.Options.Count)];
			}

			// Token: 0x06002EFF RID: 12031 RVA: 0x005B312C File Offset: 0x005B132C
			public FlexibleTileWand.PlacementOption GetOptionWithCycling(int cycleOffset)
			{
				int count = this.Options.Count;
				int index = (cycleOffset % count + count) % count;
				return this.Options[index];
			}

			// Token: 0x04005F74 RID: 24436
			public int ItemTypeToConsume;

			// Token: 0x04005F75 RID: 24437
			public List<FlexibleTileWand.PlacementOption> Options;
		}

		// Token: 0x020004EF RID: 1263
		public class PlacementOption
		{
			// Token: 0x04005F76 RID: 24438
			public int TileIdToPlace;

			// Token: 0x04005F77 RID: 24439
			public int TileStyleToPlace;
		}
	}
}
