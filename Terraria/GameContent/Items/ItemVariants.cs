using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Items
{
	// Token: 0x02000942 RID: 2370
	public static class ItemVariants
	{
		// Token: 0x060048F6 RID: 18678 RVA: 0x00693660 File Offset: 0x00691860
		public static IEnumerable<ItemVariants.VariantEntry> GetVariants(int itemId)
		{
			if (!ItemVariants._variants.IndexInRange(itemId))
			{
				return Enumerable.Empty<ItemVariants.VariantEntry>();
			}
			IEnumerable<ItemVariants.VariantEntry> enumerable = ItemVariants._variants[itemId];
			return enumerable ?? Enumerable.Empty<ItemVariants.VariantEntry>();
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x00693694 File Offset: 0x00691894
		private static ItemVariants.VariantEntry GetEntry(int itemId, ItemVariant variant)
		{
			return ItemVariants.GetVariants(itemId).SingleOrDefault((ItemVariants.VariantEntry v) => v.Variant == variant);
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x006936C8 File Offset: 0x006918C8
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

		// Token: 0x060048F9 RID: 18681 RVA: 0x0069370E File Offset: 0x0069190E
		public static bool HasVariant(int itemId, ItemVariant variant)
		{
			return ItemVariants.GetEntry(itemId, variant) != null;
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x0069371C File Offset: 0x0069191C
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

		// Token: 0x060048FB RID: 18683 RVA: 0x00693794 File Offset: 0x00691994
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

		// Token: 0x0400722E RID: 29230
		private static List<ItemVariants.VariantEntry>[] _variants = new List<ItemVariants.VariantEntry>[(int)ItemID.Count];

		// Token: 0x0400722F RID: 29231
		public static ItemVariant StrongerVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Stronger", new object[0]));

		// Token: 0x04007230 RID: 29232
		public static ItemVariant WeakerVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Weaker", new object[0]));

		// Token: 0x04007231 RID: 29233
		public static ItemVariant RebalancedVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Rebalanced", new object[0]));

		// Token: 0x04007232 RID: 29234
		public static ItemVariant EnabledVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.Enabled", new object[0]));

		// Token: 0x04007233 RID: 29235
		public static ItemVariant DisabledBossSummonVariant = new ItemVariant(NetworkText.FromKey("ItemVariant.DisabledBossSummon", new object[0]));

		// Token: 0x04007234 RID: 29236
		public static ItemVariantCondition RemixWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.RemixWorld", new object[0]), () => Main.remixWorld);

		// Token: 0x04007235 RID: 29237
		public static ItemVariantCondition GetGoodWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.GetGoodWorld", new object[0]), () => Main.getGoodWorld);

		// Token: 0x04007236 RID: 29238
		public static ItemVariantCondition MechdusaWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.MechdusaWorld", new object[0]), () => SpecialSeedFeatures.Mechdusa);

		// Token: 0x04007237 RID: 29239
		public static ItemVariantCondition SkyblockWorld = new ItemVariantCondition(NetworkText.FromKey("ItemVariantCondition.SkyblockWorld", new object[0]), () => Main.skyblockWorld);

		// Token: 0x02000943 RID: 2371
		public class VariantEntry
		{
			// Token: 0x1700053A RID: 1338
			// (get) Token: 0x060048FC RID: 18684 RVA: 0x00693BAC File Offset: 0x00691DAC
			public IEnumerable<ItemVariantCondition> Conditions
			{
				get
				{
					return this._conditions;
				}
			}

			// Token: 0x060048FD RID: 18685 RVA: 0x00693BB4 File Offset: 0x00691DB4
			public VariantEntry(ItemVariant variant)
			{
				this.Variant = variant;
			}

			// Token: 0x060048FE RID: 18686 RVA: 0x00693BCE File Offset: 0x00691DCE
			internal void AddConditions(IEnumerable<ItemVariantCondition> conditions)
			{
				this._conditions.AddRange(conditions);
			}

			// Token: 0x060048FF RID: 18687 RVA: 0x00693BDC File Offset: 0x00691DDC
			public bool AnyConditionMet()
			{
				return this.Conditions.Any((ItemVariantCondition c) => c.IsMet());
			}

			// Token: 0x04007238 RID: 29240
			public readonly ItemVariant Variant;

			// Token: 0x04007239 RID: 29241
			private readonly List<ItemVariantCondition> _conditions = new List<ItemVariantCondition>();
		}
	}
}
