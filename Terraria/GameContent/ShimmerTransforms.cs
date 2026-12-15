using System;
using Terraria.Enums;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x0200053B RID: 1339
	public static class ShimmerTransforms
	{
		// Token: 0x0600306E RID: 12398 RVA: 0x005BB808 File Offset: 0x005B9A08
		public static int GetDecraftingRecipeIndex(int type)
		{
			int num = ItemID.Sets.IsCrafted[type];
			if (num < 0)
			{
				return -1;
			}
			if (WorldGen.crimson && ItemID.Sets.IsCraftedCrimson[type] >= 0)
			{
				return ItemID.Sets.IsCraftedCrimson[type];
			}
			if (!WorldGen.crimson && ItemID.Sets.IsCraftedCorruption[type] >= 0)
			{
				return ItemID.Sets.IsCraftedCorruption[type];
			}
			return num;
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x005BB856 File Offset: 0x005B9A56
		public static bool IsItemTransformLocked(int type)
		{
			return !NPC.downedMoonlord && ItemID.Sets.ShimmerPostMoonlord[type];
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x005BB86B File Offset: 0x005B9A6B
		public static bool IsItemDecraftLocked(int type)
		{
			return ShimmerTransforms.IsRecipeIndexDecraftLocked(ShimmerTransforms.GetDecraftingRecipeIndex(type));
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x005BB878 File Offset: 0x005B9A78
		public static bool IsRecipeIndexDecraftLocked(int recipeIndex)
		{
			return recipeIndex >= 0 && ((!NPC.downedBoss3 && ShimmerTransforms.RecipeSets.PostSkeletron[recipeIndex]) || (!NPC.downedGolemBoss && ShimmerTransforms.RecipeSets.PostGolem[recipeIndex]));
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x005BB8A8 File Offset: 0x005B9AA8
		public static bool IsItemDecraftableAndIsDecraftUnlocked(Item item)
		{
			if (item == null)
			{
				return false;
			}
			int decraftingRecipeIndex = ShimmerTransforms.GetDecraftingRecipeIndex(item.GetShimmerEquivalentType(true));
			return !ShimmerTransforms.IsRecipeIndexDecraftLocked(decraftingRecipeIndex) && decraftingRecipeIndex >= 0 && item.stack / Main.recipe[decraftingRecipeIndex].createItem.stack > 0;
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x005BB8F4 File Offset: 0x005B9AF4
		public static void UpdateRecipeSets()
		{
			ShimmerTransforms.RecipeSets.PostSkeletron = Utils.MapArray<Recipe, bool>(Main.recipe, (Recipe r) => r.ContainsIngredient(154));
			ShimmerTransforms.RecipeSets.PostGolem = Utils.MapArray<Recipe, bool>(Main.recipe, (Recipe r) => r.ContainsIngredient(1101));
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x005BB960 File Offset: 0x005B9B60
		public static int GetTransformToItem(int type)
		{
			int num = ItemID.Sets.ShimmerTransformToItem[type];
			if (num > 0)
			{
				return num;
			}
			if (ContentSamples.ItemsByType[type].createTile == 139)
			{
				int placeStyle = ContentSamples.ItemsByType[type].placeStyle;
				if (placeStyle == 90)
				{
					return 5538;
				}
				if (placeStyle == 89)
				{
					return 5579;
				}
				if (placeStyle == 97)
				{
					return 5638;
				}
				if (placeStyle == 96)
				{
					return 5639;
				}
				return 576;
			}
			else
			{
				if (type == 3461)
				{
					return ShimmerTransforms.GetLunarBrickTransformFromMoonPhase(Main.GetMoonPhase());
				}
				return 0;
			}
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x005BB9EC File Offset: 0x005B9BEC
		private static int GetLunarBrickTransformFromMoonPhase(MoonPhase moonPhase)
		{
			switch (moonPhase)
			{
			case MoonPhase.Full:
				return 5408;
			case MoonPhase.ThreeQuartersAtLeft:
				return 5401;
			case MoonPhase.HalfAtLeft:
				return 5403;
			case MoonPhase.QuarterAtLeft:
				return 5402;
			default:
				return 5406;
			case MoonPhase.QuarterAtRight:
				return 5407;
			case MoonPhase.HalfAtRight:
				return 5405;
			case MoonPhase.ThreeQuartersAtRight:
				return 5404;
			}
		}

		// Token: 0x0200053C RID: 1340
		public static class RecipeSets
		{
			// Token: 0x0400607B RID: 24699
			public static bool[] PostSkeletron;

			// Token: 0x0400607C RID: 24700
			public static bool[] PostGolem;
		}
	}
}
