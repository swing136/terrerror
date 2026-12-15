using System;
using Terraria.Enums;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x02000553 RID: 1363
	public static class ShimmerTransforms
	{
		// Token: 0x060030F1 RID: 12529 RVA: 0x005BB9C8 File Offset: 0x005B9BC8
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

		// Token: 0x060030F2 RID: 12530 RVA: 0x005BBA16 File Offset: 0x005B9C16
		public static bool IsItemTransformLocked(int type)
		{
			return !NPC.downedMoonlord && ItemID.Sets.ShimmerPostMoonlord[type];
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x005BBA2B File Offset: 0x005B9C2B
		public static bool IsItemDecraftLocked(int type)
		{
			return ShimmerTransforms.IsRecipeIndexDecraftLocked(ShimmerTransforms.GetDecraftingRecipeIndex(type));
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x005BBA38 File Offset: 0x005B9C38
		public static bool IsRecipeIndexDecraftLocked(int recipeIndex)
		{
			return recipeIndex >= 0 && ((!NPC.downedBoss3 && ShimmerTransforms.RecipeSets.PostSkeletron[recipeIndex]) || (!NPC.downedGolemBoss && ShimmerTransforms.RecipeSets.PostGolem[recipeIndex]));
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x005BBA68 File Offset: 0x005B9C68
		public static bool IsItemDecraftableAndIsDecraftUnlocked(Item item)
		{
			if (item == null)
			{
				return false;
			}
			int decraftingRecipeIndex = ShimmerTransforms.GetDecraftingRecipeIndex(item.GetShimmerEquivalentType(true));
			return !ShimmerTransforms.IsRecipeIndexDecraftLocked(decraftingRecipeIndex) && decraftingRecipeIndex >= 0 && item.stack / Main.recipe[decraftingRecipeIndex].createItem.stack > 0;
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x005BBAB4 File Offset: 0x005B9CB4
		public static void UpdateRecipeSets()
		{
			ShimmerTransforms.RecipeSets.PostSkeletron = Utils.MapArray<Recipe, bool>(Main.recipe, (Recipe r) => r.ContainsIngredient(154));
			ShimmerTransforms.RecipeSets.PostGolem = Utils.MapArray<Recipe, bool>(Main.recipe, (Recipe r) => r.ContainsIngredient(1101));
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x005BBB20 File Offset: 0x005B9D20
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

		// Token: 0x060030F8 RID: 12536 RVA: 0x005BBBAC File Offset: 0x005B9DAC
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

		// Token: 0x02000554 RID: 1364
		public static class RecipeSets
		{
			// Token: 0x0400608E RID: 24718
			public static bool[] PostSkeletron;

			// Token: 0x0400608F RID: 24719
			public static bool[] PostGolem;
		}
	}
}
