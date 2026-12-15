using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000825 RID: 2085
	public static class ItemVariants
	{
		// Token: 0x06004266 RID: 16998 RVA: 0x006421D8 File Offset: 0x006403D8
		public static IEnumerable<ItemVariants.VariantEntry> GetVariants(int itemId)
		{
			if (!ItemVariants._variants.IndexInRange(itemId))
			{
				return Enumerable.Empty<ItemVariants.VariantEntry>();
			}
			IEnumerable<ItemVariants.VariantEntry> enumerable = ItemVariants._variants[itemId];
			return enumerable ?? Enumerable.Empty<ItemVariants.VariantEntry>();
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x0064220C File Offset: 0x0064040C
		private static ItemVariants.VariantEntry GetEntry(int itemId, ItemVariant variant)
		{
			return ItemVariants.GetVariants(itemId).SingleOrDefault((ItemVariants.VariantEntry v) => v.Variant == variant);
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x00642240 File Offset: 0x00640440
		public static void AddVariant(int itemId, ItemVariant variant, params ItemVariantCondition[] conditions)
		{
			ItemVariants.VariantEntry variantEntry = ItemVariants.GetEntry(itemId, variant);
			if (variantEntry == null)
			{
				List<ItemVariants.VariantEntry> list = ItemVariants._variants[itemId];
				if (list == null)
				{
					list = (ItemVariants._variants[itemId] = new List<ItemVariants.VariantEntry>());
				}
				list.Add(variantEntry = new ItemVariants.VariantEntry(variant));
			}
			variantEntry.AddConditions(conditions);
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x00642286 File Offset: 0x00640486
		public static bool HasVariant(int itemId, ItemVariant variant)
		{
			return ItemVariants.GetEntry(itemId, variant) != null;
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x00642294 File Offset: 0x00640494
		public static ItemVariant SelectVariant(int itemId)
		{
			if (!ItemVariants._variants.IndexInRange(itemId))
			{
				return null;
			}
			List<ItemVariants.VariantEntry> list = ItemVariants._variants[itemId];
			if (list == null)
			{
				return null;
			}
			foreach (ItemVariants.VariantEntry variantEntry in list)
			{
				if (variantEntry.AnyConditionMet())
				{
					return variantEntry.Variant;
				}
			}
			return null;
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x0064230C File Offset: 0x0064050C
		static ItemVariants()
		{
			ItemVariants.AddVariant(112, ItemVariants.StrongerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(157, ItemVariants.StrongerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(1319, ItemVariants.StrongerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(1325, ItemVariants.StrongerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(3069, ItemVariants.StrongerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5147, ItemVariants.StrongerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(517, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(683, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(725, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(1314, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(2623, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5279, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5280, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5281, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5282, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5283, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(5284, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.RemixWorld
			});
			ItemVariants.AddVariant(197, ItemVariants.RebalancedVariant, new ItemVariantCondition[]
			{
				ItemVariants.GetGoodWorld
			});
			ItemVariants.AddVariant(4060, ItemVariants.RebalancedVariant, new ItemVariantCondition[]
			{
				ItemVariants.GetGoodWorld
			});
			ItemVariants.AddVariant(556, ItemVariants.DisabledBossSummonVariant, new ItemVariantCondition[]
			{
				ItemVariants.MechdusaWorld
			});
			ItemVariants.AddVariant(557, ItemVariants.DisabledBossSummonVariant, new ItemVariantCondition[]
			{
				ItemVariants.MechdusaWorld
			});
			ItemVariants.AddVariant(544, ItemVariants.DisabledBossSummonVariant, new ItemVariantCondition[]
			{
				ItemVariants.MechdusaWorld
			});
			ItemVariants.AddVariant(5334, ItemVariants.EnabledVariant, new ItemVariantCondition[]
			{
				ItemVariants.MechdusaWorld
			});
			ItemVariants.AddVariant(5687, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.SkyblockWorld
			});
			ItemVariants.AddVariant(5688, ItemVariants.WeakerVariant, new ItemVariantCondition[]
			{
				ItemVariants.SkyblockWorld
			});
		}

		// Token: 0x04006DE3 RID: 28131
		private static List<ItemVariants.VariantEntry>[] _variants = new List<ItemVariants.VariantEntry>[(int)ItemID.Count];

		// Token: 0x04006DE4 RID: 28132
		public static ItemVariant StrongerVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Stronger", new object[0]));

		// Token: 0x04006DE5 RID: 28133
		public static ItemVariant WeakerVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Weaker", new object[0]));

		// Token: 0x04006DE6 RID: 28134
		public static ItemVariant RebalancedVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Rebalanced", new object[0]));

		// Token: 0x04006DE7 RID: 28135
		public static ItemVariant EnabledVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Enabled", new object[0]));

		// Token: 0x04006DE8 RID: 28136
		public static ItemVariant DisabledBossSummonVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.DisabledBossSummon", new object[0]));

		// Token: 0x04006DE9 RID: 28137
		public static ItemVariantCondition RemixWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.RemixWorld", new object[0]), () => Main.remixWorld);

		// Token: 0x04006DEA RID: 28138
		public static ItemVariantCondition GetGoodWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.GetGoodWorld", new object[0]), () => Main.getGoodWorld);

		// Token: 0x04006DEB RID: 28139
		public static ItemVariantCondition MechdusaWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.MechdusaWorld", new object[0]), () => SpecialSeedFeatures.Mechdusa);

		// Token: 0x04006DEC RID: 28140
		public static ItemVariantCondition SkyblockWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.SkyblockWorld", new object[0]), () => Main.skyblockWorld);

		// Token: 0x02000826 RID: 2086
		public class VariantEntry
		{
			// Token: 0x170004E6 RID: 1254
			// (get) Token: 0x0600426C RID: 17004 RVA: 0x00642724 File Offset: 0x00640924
			public IEnumerable<ItemVariantCondition> Conditions
			{
				get
				{
					return this._conditions;
				}
			}

			// Token: 0x0600426D RID: 17005 RVA: 0x0064272C File Offset: 0x0064092C
			public VariantEntry(ItemVariant variant)
			{
				this.Variant = variant;
			}

			// Token: 0x0600426E RID: 17006 RVA: 0x00642746 File Offset: 0x00640946
			internal void AddConditions(IEnumerable<ItemVariantCondition> conditions)
			{
				this._conditions.AddRange(conditions);
			}

			// Token: 0x0600426F RID: 17007 RVA: 0x00642754 File Offset: 0x00640954
			public bool AnyConditionMet()
			{
				return this.Conditions.Any((ItemVariantCondition c) => c.IsMet());
			}

			// Token: 0x04006DED RID: 28141
			public readonly ItemVariant Variant;

			// Token: 0x04006DEE RID: 28142
			private readonly List<ItemVariantCondition> _conditions = new List<ItemVariantCondition>();
		}
	}
}
