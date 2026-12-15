using System;
using System.Linq;

namespace Terraria.GameContent.FishDropRules
{
	// Token: 0x0200083B RID: 2107
	public abstract class AFishDropRulePopulator
	{
		// Token: 0x060042D2 RID: 17106 RVA: 0x00643608 File Offset: 0x00641808
		public AFishDropRulePopulator(FishDropRuleList list)
		{
			this._list = list;
		}

		// Token: 0x060042D3 RID: 17107 RVA: 0x00643C34 File Offset: 0x00641E34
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

		// Token: 0x060042D4 RID: 17108 RVA: 0x00643C78 File Offset: 0x00641E78
		protected void Add(FishRarityCondition tier, int chanceNominator, int chanceDenominator, int itemType, params AFishingCondition[] conditions)
		{
			this.Add(tier, chanceNominator, chanceDenominator, this.Group(new int[]
			{
				itemType
			}), conditions);
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x00643CA1 File Offset: 0x00641EA1
		protected void Add(FishRarityCondition tier, int chanceDenominator, int[] itemTypes, params AFishingCondition[] conditions)
		{
			this.Add(tier, 1, chanceDenominator, itemTypes, conditions);
		}

		// Token: 0x060042D6 RID: 17110 RVA: 0x00643CB0 File Offset: 0x00641EB0
		protected void Add(FishRarityCondition tier, int chanceDenominator, int itemType, params AFishingCondition[] conditions)
		{
			this.Add(tier, 1, chanceDenominator, this.Group(new int[]
			{
				itemType
			}), conditions);
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x00643CD8 File Offset: 0x00641ED8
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

		// Token: 0x060042D8 RID: 17112 RVA: 0x00643D20 File Offset: 0x00641F20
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

		// Token: 0x060042D9 RID: 17113 RVA: 0x00643D68 File Offset: 0x00641F68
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

		// Token: 0x060042DA RID: 17114 RVA: 0x00643E22 File Offset: 0x00642022
		protected void AddStopper(AFishingCondition condition)
		{
			this.Add(AFishDropRulePopulator.Rarity.Any, 1, new int[0], new AFishingCondition[]
			{
				condition
			});
		}

		// Token: 0x060042DB RID: 17115 RVA: 0x001F2F6D File Offset: 0x001F116D
		public int[] Group(params int[] itemTypes)
		{
			return itemTypes;
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x00643E40 File Offset: 0x00642040
		protected AFishingCondition[] Join(AFishingCondition[] original, params AFishingCondition[] additions)
		{
			return original.Concat(additions).ToArray<AFishingCondition>();
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x001F2F6D File Offset: 0x001F116D
		protected AFishingCondition[] Join(params AFishingCondition[] additions)
		{
			return additions;
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x00643E4E File Offset: 0x0064204E
		private static bool IsHardmode(bool state)
		{
			return Main.hardMode == state;
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x00643E58 File Offset: 0x00642058
		private static bool IsOriginalOcean(FishingContext context)
		{
			return context.Fisher.heightLevel <= 1 && (context.Fisher.X < 380 || context.Fisher.X > Main.maxTilesX - 380) && context.Fisher.waterTilesCount > 1000;
		}

		// Token: 0x04006E11 RID: 28177
		private FishDropRuleList _list;

		// Token: 0x04006E12 RID: 28178
		protected AFishingCondition HardMode = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => AFishDropRulePopulator.IsHardmode(true));

		// Token: 0x04006E13 RID: 28179
		protected AFishingCondition EarlyMode = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => AFishDropRulePopulator.IsHardmode(false));

		// Token: 0x04006E14 RID: 28180
		protected AFishingCondition InLava = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.inLava);

		// Token: 0x04006E15 RID: 28181
		protected AFishingCondition InHoney = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.inHoney);

		// Token: 0x04006E16 RID: 28182
		protected AFishingCondition Junk = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.junk);

		// Token: 0x04006E17 RID: 28183
		protected AFishingCondition Crate = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.crate);

		// Token: 0x04006E18 RID: 28184
		protected AFishingCondition AnyEnemies = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.rolledEnemySpawn > 0);

		// Token: 0x04006E19 RID: 28185
		protected AFishingCondition CanFishInLava = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.CanFishInLava);

		// Token: 0x04006E1A RID: 28186
		protected AFishingCondition Dungeon = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneDungeon && NPC.downedBoss3);

		// Token: 0x04006E1B RID: 28187
		protected AFishingCondition Beach = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneBeach);

		// Token: 0x04006E1C RID: 28188
		protected AFishingCondition Hallow = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneHallow);

		// Token: 0x04006E1D RID: 28189
		protected AFishingCondition GlowingMushrooms = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneGlowshroom);

		// Token: 0x04006E1E RID: 28190
		protected AFishingCondition TrueDesert = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneDesert);

		// Token: 0x04006E1F RID: 28191
		protected AFishingCondition TrueSnow = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Player.ZoneSnow);

		// Token: 0x04006E20 RID: 28192
		protected AFishingCondition Remix = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => Main.remixWorld);

		// Token: 0x04006E21 RID: 28193
		protected AFishingCondition Height1 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 1);

		// Token: 0x04006E22 RID: 28194
		protected AFishingCondition Height1And2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 1 || context.Fisher.heightLevel == 2);

		// Token: 0x04006E23 RID: 28195
		protected AFishingCondition HeightAbove1 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel > 1);

		// Token: 0x04006E24 RID: 28196
		protected AFishingCondition HeightAboveAnd1 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel >= 1);

		// Token: 0x04006E25 RID: 28197
		protected AFishingCondition HeightUnder2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel < 2);

		// Token: 0x04006E26 RID: 28198
		protected AFishingCondition HeightAbove2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel > 2);

		// Token: 0x04006E27 RID: 28199
		protected AFishingCondition Height0 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 0);

		// Token: 0x04006E28 RID: 28200
		protected AFishingCondition Height2 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 2);

		// Token: 0x04006E29 RID: 28201
		protected AFishingCondition Height3 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.heightLevel == 3);

		// Token: 0x04006E2A RID: 28202
		protected AFishingCondition UnderRockLayer = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => (double)context.Fisher.Y >= Main.rockLayer);

		// Token: 0x04006E2B RID: 28203
		protected AFishingCondition Corruption = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledCorruption);

		// Token: 0x04006E2C RID: 28204
		protected AFishingCondition Crimson = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledCrimson);

		// Token: 0x04006E2D RID: 28205
		protected AFishingCondition Jungle = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledJungle);

		// Token: 0x04006E2E RID: 28206
		protected AFishingCondition Snow = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledSnow);

		// Token: 0x04006E2F RID: 28207
		protected AFishingCondition Desert = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledDesert);

		// Token: 0x04006E30 RID: 28208
		protected AFishingCondition RolledHallowDesert = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledInfectedDesert && context.Player.ZoneHallow);

		// Token: 0x04006E31 RID: 28209
		protected AFishingCondition OriginalOcean = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => AFishDropRulePopulator.IsOriginalOcean(context));

		// Token: 0x04006E32 RID: 28210
		protected AFishingCondition RemixOcean = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledRemixOcean);

		// Token: 0x04006E33 RID: 28211
		protected AFishingCondition Ocean = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.RolledRemixOcean || AFishDropRulePopulator.IsOriginalOcean(context));

		// Token: 0x04006E34 RID: 28212
		protected AFishingCondition Water1000 = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => context.Fisher.waterTilesCount > 1000);

		// Token: 0x04006E35 RID: 28213
		protected AFishingCondition BloodMoon = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => Main.bloodMoon);

		// Token: 0x04006E36 RID: 28214
		protected AFishingCondition DidNotUseCombatBook = new AFishDropRulePopulator.DelegateFishingCondition((FishingContext context) => !NPC.combatBookWasUsed);

		// Token: 0x0200083C RID: 2108
		private class DelegateFishingCondition : AFishingCondition
		{
			// Token: 0x060042E0 RID: 17120 RVA: 0x00643EB1 File Offset: 0x006420B1
			public DelegateFishingCondition(AFishDropRulePopulator.DelegateFishingCondition.MatchCondition innerCondition)
			{
				this._condition = innerCondition;
			}

			// Token: 0x060042E1 RID: 17121 RVA: 0x00643EC0 File Offset: 0x006420C0
			public override bool Matches(FishingContext context)
			{
				return this._condition(context);
			}

			// Token: 0x04006E37 RID: 28215
			private AFishDropRulePopulator.DelegateFishingCondition.MatchCondition _condition;

			// Token: 0x0200083D RID: 2109
			// (Invoke) Token: 0x060042E3 RID: 17123
			public delegate bool MatchCondition(FishingContext context);
		}

		// Token: 0x0200083E RID: 2110
		private class DelegateFishingRarityCondition : FishRarityCondition
		{
			// Token: 0x060042E6 RID: 17126 RVA: 0x00643ECE File Offset: 0x006420CE
			public DelegateFishingRarityCondition(AFishDropRulePopulator.DelegateFishingRarityCondition.MatchCondition innerCondition)
			{
				this._condition = innerCondition;
			}

			// Token: 0x060042E7 RID: 17127 RVA: 0x00643EDD File Offset: 0x006420DD
			public override bool Matches(FishingContext context)
			{
				return this._condition(context);
			}

			// Token: 0x04006E38 RID: 28216
			private AFishDropRulePopulator.DelegateFishingRarityCondition.MatchCondition _condition;

			// Token: 0x0200083F RID: 2111
			// (Invoke) Token: 0x060042E9 RID: 17129
			public delegate bool MatchCondition(FishingContext context);
		}

		// Token: 0x02000840 RID: 2112
		protected class Rarity
		{
			// Token: 0x04006E39 RID: 28217
			public static FishRarityCondition Any = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => true)
			{
				HackedIsAny = true,
				FrequencyOfAppearanceForVisuals = 1f
			};

			// Token: 0x04006E3A RID: 28218
			public static FishRarityCondition Legendary = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.legendary)
			{
				FrequencyOfAppearanceForVisuals = 0.1f
			};

			// Token: 0x04006E3B RID: 28219
			public static FishRarityCondition VeryRare = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.veryrare)
			{
				FrequencyOfAppearanceForVisuals = 0.25f
			};

			// Token: 0x04006E3C RID: 28220
			public static FishRarityCondition Rare = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.rare)
			{
				FrequencyOfAppearanceForVisuals = 0.4f
			};

			// Token: 0x04006E3D RID: 28221
			public static FishRarityCondition Uncommon = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.uncommon)
			{
				FrequencyOfAppearanceForVisuals = 0.8f
			};

			// Token: 0x04006E3E RID: 28222
			public static FishRarityCondition Common = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.common)
			{
				FrequencyOfAppearanceForVisuals = 1f
			};

			// Token: 0x04006E3F RID: 28223
			public static FishRarityCondition BombRarityOfNotLegendaryAndNotVeryRareAndUncommon = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => !context.Fisher.legendary && !context.Fisher.veryrare && context.Fisher.uncommon)
			{
				FrequencyOfAppearanceForVisuals = 0.6f
			};

			// Token: 0x04006E40 RID: 28224
			public static FishRarityCondition UncommonOrCommon = new AFishDropRulePopulator.DelegateFishingRarityCondition((FishingContext context) => context.Fisher.uncommon || context.Fisher.common)
			{
				FrequencyOfAppearanceForVisuals = 1f
			};
		}
	}
}
