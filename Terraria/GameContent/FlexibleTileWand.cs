using System;
using System.Collections.Generic;
using Terraria.Utilities;

namespace Terraria.GameContent
{
	// Token: 0x02000534 RID: 1332
	public class FlexibleTileWand
	{
		// Token: 0x06003048 RID: 12360 RVA: 0x005B9D70 File Offset: 0x005B7F70
		public static FlexibleTileWand ExposedGem(int itemId, int style)
		{
			return FlexibleTileWand.CreateSingleTileWand(itemId, 178, new int[]
			{
				style,
				style + 7,
				style + 14
			}).WithoutAmmoIcon().WithoutAmmoConsumption();
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x005B9D9E File Offset: 0x005B7F9E
		public FlexibleTileWand WithoutAmmoIcon()
		{
			this.ShowsHoverAmmoIcon = false;
			return this;
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x005B9DA8 File Offset: 0x005B7FA8
		public FlexibleTileWand WithoutAmmoConsumption()
		{
			this.ConsumesAmmoItem = false;
			return this;
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x005B9DB2 File Offset: 0x005B7FB2
		public FlexibleTileWand WithConsumingFavorites()
		{
			this.CanConsumeFavorites = true;
			return this;
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x005B9DBC File Offset: 0x005B7FBC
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

		// Token: 0x0600304D RID: 12365 RVA: 0x005B9E10 File Offset: 0x005B8010
		public void AddVariations(int itemType, int tileIdToPlace, params int[] stylesToPlace)
		{
			foreach (int tileStyleToPlace in stylesToPlace)
			{
				this.AddVariation(itemType, tileIdToPlace, tileStyleToPlace);
			}
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x005B9E38 File Offset: 0x005B8038
		public void AddVariationsWithOffset(int itemType, int tileIdToPlace, int offset, params int[] stylesToPlace)
		{
			for (int i = 0; i < stylesToPlace.Length; i++)
			{
				int tileStyleToPlace = offset + stylesToPlace[i];
				this.AddVariation(itemType, tileIdToPlace, tileStyleToPlace);
			}
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x005B9E64 File Offset: 0x005B8064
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

		// Token: 0x06003050 RID: 12368 RVA: 0x005B9EA0 File Offset: 0x005B80A0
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

		// Token: 0x06003051 RID: 12369 RVA: 0x005B9F28 File Offset: 0x005B8128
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

		// Token: 0x06003052 RID: 12370 RVA: 0x005BA2AC File Offset: 0x005B84AC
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

		// Token: 0x06003053 RID: 12371 RVA: 0x005BA57C File Offset: 0x005B877C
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

		// Token: 0x06003054 RID: 12372 RVA: 0x005BA7B7 File Offset: 0x005B89B7
		public static FlexibleTileWand CreateSingleTileWand(int itemIdToConsume, int TileTypeToplace, params int[] stylesToPlace)
		{
			FlexibleTileWand flexibleTileWand = new FlexibleTileWand();
			flexibleTileWand.AddVariations(itemIdToConsume, TileTypeToplace, stylesToPlace);
			return flexibleTileWand;
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x005BA7C8 File Offset: 0x005B89C8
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

		// Token: 0x06003056 RID: 12374 RVA: 0x005BAC44 File Offset: 0x005B8E44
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

		// Token: 0x06003058 RID: 12376 RVA: 0x005BADF8 File Offset: 0x005B8FF8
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

		// Token: 0x0400604C RID: 24652
		public static FlexibleTileWand RubblePlacementSmall = FlexibleTileWand.CreateRubblePlacerSmall();

		// Token: 0x0400604D RID: 24653
		public static FlexibleTileWand RubblePlacementMedium = FlexibleTileWand.CreateRubblePlacerMedium();

		// Token: 0x0400604E RID: 24654
		public static FlexibleTileWand RubblePlacementLarge = FlexibleTileWand.CreateRubblePlacerLarge();

		// Token: 0x0400604F RID: 24655
		public static FlexibleTileWand MiteyTitey = FlexibleTileWand.CreateMiteyTitey();

		// Token: 0x04006050 RID: 24656
		public static FlexibleTileWand SandCastleBucket = FlexibleTileWand.CreateSingleTileWand(169, 552, new int[]
		{
			0,
			1,
			2,
			3
		}).WithoutAmmoIcon();

		// Token: 0x04006051 RID: 24657
		public static FlexibleTileWand GardenGnome = FlexibleTileWand.CreateSingleTileWand(4609, 567, new int[]
		{
			0,
			1,
			2,
			3,
			4
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006052 RID: 24658
		public static FlexibleTileWand Coral = FlexibleTileWand.CreateSingleTileWand(275, 81, new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006053 RID: 24659
		public static FlexibleTileWand Seashell = FlexibleTileWand.CreateSingleTileWand(2625, 324, new int[]
		{
			0,
			1,
			2
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006054 RID: 24660
		public static FlexibleTileWand Starfish = FlexibleTileWand.CreateSingleTileWand(2626, 324, new int[]
		{
			3,
			4,
			5
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006055 RID: 24661
		public static FlexibleTileWand LightningWhelkShell = FlexibleTileWand.CreateSingleTileWand(4072, 324, new int[]
		{
			6,
			7,
			8
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006056 RID: 24662
		public static FlexibleTileWand TulipShell = FlexibleTileWand.CreateSingleTileWand(4073, 324, new int[]
		{
			9,
			10,
			11
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006057 RID: 24663
		public static FlexibleTileWand JunoniaShell = FlexibleTileWand.CreateSingleTileWand(4071, 324, new int[]
		{
			12,
			13,
			14
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x04006058 RID: 24664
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

		// Token: 0x04006059 RID: 24665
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

		// Token: 0x0400605A RID: 24666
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

		// Token: 0x0400605B RID: 24667
		public static FlexibleTileWand PartyPresent = FlexibleTileWand.CreateSingleTileWand(3749, 457, new int[]
		{
			0,
			1,
			2,
			3,
			4
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x0400605C RID: 24668
		public static FlexibleTileWand Book = FlexibleTileWand.CreateSingleTileWand(149, 50, new int[]
		{
			0,
			1,
			2,
			3,
			4
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x0400605D RID: 24669
		public static FlexibleTileWand LawnFlamingo = FlexibleTileWand.CreateSingleTileWand(4420, 545, new int[]
		{
			0,
			1
		}).WithoutAmmoIcon().WithoutAmmoConsumption();

		// Token: 0x0400605E RID: 24670
		public static FlexibleTileWand PortableKiln = FlexibleTileWand.CreatePortableKiln();

		// Token: 0x0400605F RID: 24671
		public static FlexibleTileWand DeadCellsDisplayJar;

		// Token: 0x04006060 RID: 24672
		public static FlexibleTileWand Amethyst;

		// Token: 0x04006061 RID: 24673
		public static FlexibleTileWand Topaz;

		// Token: 0x04006062 RID: 24674
		public static FlexibleTileWand Sapphire;

		// Token: 0x04006063 RID: 24675
		public static FlexibleTileWand Emerald;

		// Token: 0x04006064 RID: 24676
		public static FlexibleTileWand Ruby;

		// Token: 0x04006065 RID: 24677
		public static FlexibleTileWand Diamond;

		// Token: 0x04006066 RID: 24678
		public static FlexibleTileWand Amber;

		// Token: 0x04006067 RID: 24679
		public static FlexibleTileWand Explosives;

		// Token: 0x04006068 RID: 24680
		public static FlexibleTileWand CrystalShard;

		// Token: 0x04006069 RID: 24681
		public static FlexibleTileWand GiantTiki;

		// Token: 0x0400606A RID: 24682
		private UnifiedRandom _random = new UnifiedRandom();

		// Token: 0x0400606B RID: 24683
		private Dictionary<int, FlexibleTileWand.OptionBucket> _options = new Dictionary<int, FlexibleTileWand.OptionBucket>();

		// Token: 0x0400606C RID: 24684
		public bool ConsumesAmmoItem = true;

		// Token: 0x0400606D RID: 24685
		public bool ShowsHoverAmmoIcon = true;

		// Token: 0x0400606E RID: 24686
		public bool CanConsumeFavorites = true;

		// Token: 0x02000535 RID: 1333
		private class OptionBucket
		{
			// Token: 0x06003059 RID: 12377 RVA: 0x005BB1D0 File Offset: 0x005B93D0
			public OptionBucket(int itemTypeToConsume)
			{
				this.ItemTypeToConsume = itemTypeToConsume;
				this.Options = new List<FlexibleTileWand.PlacementOption>();
			}

			// Token: 0x0600305A RID: 12378 RVA: 0x005BB1EA File Offset: 0x005B93EA
			public FlexibleTileWand.PlacementOption GetRandomOption(UnifiedRandom random)
			{
				return this.Options[random.Next(this.Options.Count)];
			}

			// Token: 0x0600305B RID: 12379 RVA: 0x005BB208 File Offset: 0x005B9408
			public FlexibleTileWand.PlacementOption GetOptionWithCycling(int cycleOffset)
			{
				int count = this.Options.Count;
				int index = (cycleOffset % count + count) % count;
				return this.Options[index];
			}

			// Token: 0x0400606F RID: 24687
			public int ItemTypeToConsume;

			// Token: 0x04006070 RID: 24688
			public List<FlexibleTileWand.PlacementOption> Options;
		}

		// Token: 0x02000536 RID: 1334
		public class PlacementOption
		{
			// Token: 0x04006071 RID: 24689
			public int TileIdToPlace;

			// Token: 0x04006072 RID: 24690
			public int TileStyleToPlace;
		}
	}
}
