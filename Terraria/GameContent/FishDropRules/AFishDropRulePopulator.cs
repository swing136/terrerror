using System;
using System.Linq;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x0200094A RID: 2378
	public abstract class AFishDropRulePopulator
	{
		// Token: 0x06004914 RID: 18708 RVA: 0x00693E38 File Offset: 0x00692038
		public AFishDropRulePopulator(FishDropRuleList list)
		{
			this._list = list;
		}

		// Token: 0x06004915 RID: 18709 RVA: 0x00694464 File Offset: 0x00692664
		protected void Add(FishRarityCondition tier, int chanceNominator, int chanceDenominator, int[] itemTypes, params AFishingCondition[] conditions)
		{
			FishDropRule rule = new FishDropRule
			{
				PossibleItems = itemTypes,
				ChanceNumerator = chanceNominator,
				ChanceDenominator = chanceDenominator,
				Rarity = tier,
				Conditions = conditions
			};
			this._list.Add(rule);
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x006944A8 File Offset: 0x006926A8
		protected void Add(FishRarityCondition tier, int chanceNominator, int chanceDenominator, int itemType, params AFishingCondition[] conditions)
		{
			this.Add(tier, chanceNominator, chanceDenominator, this.Group(new int[]
			{
				itemType
			}), conditions);
		}

		// Token: 0x06004917 RID: 18711 RVA: 0x006944D1 File Offset: 0x006926D1
		protected void Add(FishRarityCondition tier, int chanceDenominator, int[] itemTypes, params AFishingCondition[] conditions)
		{
			this.Add(tier, 1, chanceDenominator, itemTypes, conditions);
		}

		// Token: 0x06004918 RID: 18712 RVA: 0x006944E0 File Offset: 0x006926E0
		protected void Add(FishRarityCondition tier, int chanceDenominator, int itemType, params AFishingCondition[] conditions)
		{
			this.Add(tier, 1, chanceDenominator, this.Group(new int[]
			{
				itemType
			}), conditions);
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x00694508 File Offset: 0x00692708
		protected void AddQuestFish(FishRarityCondition tier, int chanceDenominator, int itemType, params AFishingCondition[] conditions)
		{
			FishingConditions.QuestFishCondition questFishCondition = new FishingConditions.QuestFishCondition
			{
				CheckedType = itemType
			};
			this.Add(tier, 1, chanceDenominator, this.Group(new int[]
			{
				itemType
			}), this.Join(conditions, new AFishingCondition[]
			{
				questFishCondition
			}));
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x00694550 File Offset: 0x00692750
		protected void AddQuestFishForRemix(FishRarityCondition tier, int chanceDenominator, int itemType, params AFishingCondition[] conditions)
		{
			FishingConditions.QuestFishConditionRemix questFishConditionRemix = new FishingConditions.QuestFishConditionRemix
			{
				CheckedType = itemType
			};
			this.Add(tier, 1, chanceDenominator, this.Group(new int[]
			{
				itemType
			}), this.Join(conditions, new AFishingCondition[]
			{
				questFishConditionRemix
			}));
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x00694598 File Offset: 0x00692798
		protected void AddWithHardmode(FishRarityCondition tier, int chanceDenominator, int itemTypeEarly, int itemTypeHard, params AFishingCondition[] conditions)
		{
			FishDropRule rule = new FishDropRule
			{
				PossibleItems = new int[]
				{
					itemTypeEarly
				},
				ChanceNumerator = 1,
				ChanceDenominator = chanceDenominator,
				Rarity = tier,
				Conditions = this.Join(conditions, new AFishingCondition[]
				{
					this.EarlyMode
				})
			};
			this._list.Add(rule);
			FishDropRule rule2 = new FishDropRule
			{
				PossibleItems = new int[]
				{
					itemTypeHard
				},
				ChanceNumerator = 1,
				ChanceDenominator = chanceDenominator,
				Rarity = tier,
				Conditions = this.Join(conditions, new AFishingCondition[]
				{
					this.HardMode
				})
			};
			this._list.Add(rule2);
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x00694652 File Offset: 0x00692852
		protected void AddStopper(AFishingCondition condition)
		{
			this.Add(AFishDropRulePopulator.Rarity.Any, 1, new int[0], new AFishingCondition[]
			{
				condition
			});
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x0020C069 File Offset: 0x0020A269
		public int[] Group(params int[] itemTypes)
		{
			return itemTypes;
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x00694670 File Offset: 0x00692870
		protected AFishingCondition[] Join(AFishingCondition[] original, params AFishingCondition[] additions)
		{
			return original.Concat(additions).ToArray<AFishingCondition>();
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x0020C069 File Offset: 0x0020A269
		protected AFishingCondition[] Join(params AFishingCondition[] additions)
		{
			return additions;
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x0069467E File Offset: 0x0069287E
		private static bool IsHardmode(bool state)
		{
			return Main.hardMode == state;
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x00694688 File Offset: 0x00692888
		private static bool IsOriginalOcean(FishingContext context)
		{
			return context.Fisher.heightLevel <= 1 && (context.Fisher.X < 380 || context.Fisher.X > Main.maxTilesX - 380) && context.Fisher.waterTilesCount > 1000;
		}

		// Token: 0x04007246 RID: 29254
		private FishDropRuleList _list;

		// Token: 0x04007247 RID: 29255
		protected AFishingCondition HardMode = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => AFishDropRulePopulator.IsHardmode(true));

		// Token: 0x04007248 RID: 29256
		protected AFishingCondition EarlyMode = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => AFishDropRulePopulator.IsHardmode(false));

		// Token: 0x04007249 RID: 29257
		protected AFishingCondition InLava = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.inLava);

		// Token: 0x0400724A RID: 29258
		protected AFishingCondition InHoney = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.inHoney);

		// Token: 0x0400724B RID: 29259
		protected AFishingCondition Junk = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.junk);

		// Token: 0x0400724C RID: 29260
		protected AFishingCondition Crate = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.crate);

		// Token: 0x0400724D RID: 29261
		protected AFishingCondition AnyEnemies = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.rolledEnemySpawn > 0);

		// Token: 0x0400724E RID: 29262
		protected AFishingCondition CanFishInLava = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.CanFishInLava);

		// Token: 0x0400724F RID: 29263
		protected AFishingCondition Dungeon = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneDungeon && NPC.downedBoss3);

		// Token: 0x04007250 RID: 29264
		protected AFishingCondition Beach = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneBeach);

		// Token: 0x04007251 RID: 29265
		protected AFishingCondition Hallow = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneHallow);

		// Token: 0x04007252 RID: 29266
		protected AFishingCondition GlowingMushrooms = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneGlowshroom);

		// Token: 0x04007253 RID: 29267
		protected AFishingCondition TrueDesert = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneDesert);

		// Token: 0x04007254 RID: 29268
		protected AFishingCondition TrueSnow = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneSnow);

		// Token: 0x04007255 RID: 29269
		protected AFishingCondition Remix = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => Main.remixWorld);

		// Token: 0x04007256 RID: 29270
		protected AFishingCondition Height1 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 1);

		// Token: 0x04007257 RID: 29271
		protected AFishingCondition Height1And2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 1 || context.Fisher.heightLevel == 2);

		// Token: 0x04007258 RID: 29272
		protected AFishingCondition HeightAbove1 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel > 1);

		// Token: 0x04007259 RID: 29273
		protected AFishingCondition HeightAboveAnd1 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel >= 1);

		// Token: 0x0400725A RID: 29274
		protected AFishingCondition HeightUnder2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel < 2);

		// Token: 0x0400725B RID: 29275
		protected AFishingCondition HeightAbove2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel > 2);

		// Token: 0x0400725C RID: 29276
		protected AFishingCondition Height0 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 0);

		// Token: 0x0400725D RID: 29277
		protected AFishingCondition Height2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 2);

		// Token: 0x0400725E RID: 29278
		protected AFishingCondition Height3 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 3);

		// Token: 0x0400725F RID: 29279
		protected AFishingCondition UnderRockLayer = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => (double)context.Fisher.Y >= Main.rockLayer);

		// Token: 0x04007260 RID: 29280
		protected AFishingCondition Corruption = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledCorruption);

		// Token: 0x04007261 RID: 29281
		protected AFishingCondition Crimson = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledCrimson);

		// Token: 0x04007262 RID: 29282
		protected AFishingCondition Jungle = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledJungle);

		// Token: 0x04007263 RID: 29283
		protected AFishingCondition Snow = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledSnow);

		// Token: 0x04007264 RID: 29284
		protected AFishingCondition Desert = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledDesert);

		// Token: 0x04007265 RID: 29285
		protected AFishingCondition RolledHallowDesert = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledInfectedDesert && context.Player.ZoneHallow);

		// Token: 0x04007266 RID: 29286
		protected AFishingCondition OriginalOcean = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => AFishDropRulePopulator.IsOriginalOcean(context));

		// Token: 0x04007267 RID: 29287
		protected AFishingCondition RemixOcean = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledRemixOcean);

		// Token: 0x04007268 RID: 29288
		protected AFishingCondition Ocean = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledRemixOcean || AFishDropRulePopulator.IsOriginalOcean(context));

		// Token: 0x04007269 RID: 29289
		protected AFishingCondition Water1000 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.waterTilesCount > 1000);

		// Token: 0x0400726A RID: 29290
		protected AFishingCondition BloodMoon = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => Main.bloodMoon);

		// Token: 0x0400726B RID: 29291
		protected AFishingCondition DidNotUseCombatBook = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => !NPC.combatBookWasUsed);

		// Token: 0x0200094B RID: 2379
		private class DelegateFishingCondition : AFishingCondition
		{
			// Token: 0x06004922 RID: 18722 RVA: 0x006946E1 File Offset: 0x006928E1
			public DelegateFishingCondition(AFishDropRulePopulator.DelegateFishingCondition.MatchCondition innerCondition)
			{
				this._condition = innerCondition;
			}

			// Token: 0x06004923 RID: 18723 RVA: 0x006946F0 File Offset: 0x006928F0
			public override bool Matches(FishingContext context)
			{
				return this._condition(context);
			}

			// Token: 0x0400726C RID: 29292
			private AFishDropRulePopulator.DelegateFishingCondition.MatchCondition _condition;

			// Token: 0x0200094C RID: 2380
			// (Invoke) Token: 0x06004925 RID: 18725
			public delegate bool MatchCondition(FishingContext context);
		}

		// Token: 0x0200094D RID: 2381
		private class DelegateFishingRarityCondition : FishRarityCondition
		{
			// Token: 0x06004928 RID: 18728 RVA: 0x006946FE File Offset: 0x006928FE
			public DelegateFishingRarityCondition(AFishDropRulePopulator.DelegateFishingRarityCondition.MatchCondition innerCondition)
			{
				this._condition = innerCondition;
			}

			// Token: 0x06004929 RID: 18729 RVA: 0x0069470D File Offset: 0x0069290D
			public override bool Matches(FishingContext context)
			{
				return this._condition(context);
			}

			// Token: 0x0400726D RID: 29293
			private AFishDropRulePopulator.DelegateFishingRarityCondition.MatchCondition _condition;

			// Token: 0x0200094E RID: 2382
			// (Invoke) Token: 0x0600492B RID: 18731
			public delegate bool MatchCondition(FishingContext context);
		}

		// Token: 0x0200094F RID: 2383
		protected class Rarity
		{
			// Token: 0x0400726E RID: 29294
			public static FishRarityCondition Any = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => true)
			{
				HackedIsAny = true,
				FrequencyOfAppearanceForVisuals = 1f
			};

			// Token: 0x0400726F RID: 29295
			public static FishRarityCondition Legendary = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.legendary)
			{
				FrequencyOfAppearanceForVisuals = 0.1f
			};

			// Token: 0x04007270 RID: 29296
			public static FishRarityCondition VeryRare = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.veryrare)
			{
				FrequencyOfAppearanceForVisuals = 0.25f
			};

			// Token: 0x04007271 RID: 29297
			public static FishRarityCondition Rare = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.rare)
			{
				FrequencyOfAppearanceForVisuals = 0.4f
			};

			// Token: 0x04007272 RID: 29298
			public static FishRarityCondition Uncommon = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.uncommon)
			{
				FrequencyOfAppearanceForVisuals = 0.8f
			};

			// Token: 0x04007273 RID: 29299
			public static FishRarityCondition Common = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.common)
			{
				FrequencyOfAppearanceForVisuals = 1f
			};

			// Token: 0x04007274 RID: 29300
			public static FishRarityCondition BombRarityOfNotLegendaryAndNotVeryRareAndUncommon = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => !context.Fisher.legendary && !context.Fisher.veryrare && context.Fisher.uncommon)
			{
				FrequencyOfAppearanceForVisuals = 0.6f
			};

			// Token: 0x04007275 RID: 29301
			public static FishRarityCondition UncommonOrCommon = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.uncommon || context.Fisher.common)
			{
				FrequencyOfAppearanceForVisuals = 1f
			};
		}
	}
}
