using System;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.Renderers;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x020004DA RID: 1242
	public class CraftingEffects
	{
		// Token: 0x06002E9C RID: 11932 RVA: 0x005AF26C File Offset: 0x005AD46C
		public static void OnCraft(Recipe recipe, bool quickCraft)
		{
			CraftingEffects._justCraftedItemType = recipe.createItem.type;
			Item createItem = recipe.createItem;
			CraftingEffects.SpawnEffects_BeforeGrantingItem(recipe, createItem);
			if (!quickCraft)
			{
				CraftingEffects._mouseItemGlow = 1f;
			}
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x005AF2A4 File Offset: 0x005AD4A4
		public static void OnCraftItemGranted(Recipe recipe, Item result, bool quickCraft)
		{
			PopupText.NewText(PopupTextContext.ItemCraft, result, Main.LocalPlayer.Center, recipe.createItem.stack, false, false);
			CraftingEffects.SpawnEffects_AfterGrantingItem(recipe, result, quickCraft);
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x005AF2CD File Offset: 0x005AD4CD
		public static void Update()
		{
			if (CraftingEffects._mouseItemGlow > 0f)
			{
				CraftingEffects._mouseItemGlow -= 0.035f;
			}
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x005AF2EB File Offset: 0x005AD4EB
		public static float GetGlow(Item cursorItem)
		{
			if (CraftingEffects._mouseItemGlow <= 0f || CraftingEffects._justCraftedItemType != cursorItem.type)
			{
				return 0f;
			}
			return CraftingEffects._mouseItemGlow;
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x005AF311 File Offset: 0x005AD511
		private static void SpawnEffects_BeforeGrantingItem(Recipe recipe, Item result)
		{
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x0001997E File Offset: 0x00017B7E
		public static void SpawnEffects_AfterGrantingItem(Recipe recipe, Item result, bool quickCraft)
		{
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x005AF327 File Offset: 0x005AD527
		private static bool RecipeUsesCraftingStation(Recipe recipe, int tileId)
		{
			return recipe.requiredTile == tileId;
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x005AF334 File Offset: 0x005AD534
		public static CraftingEffectDetails GetEffectDetails(Item newItem)
		{
			int rare = newItem.rare;
			CraftingEffectDetails result = default(CraftingEffectDetails);
			result.Rarity = rare;
			if ((newItem.healLife > 0 || newItem.healMana > 0 || newItem.buffType > 0 || ItemID.Sets.IsFood[newItem.type] || ItemID.Sets.SortingPriorityPotionsBuffs[newItem.type] != -1) & newItem.consumable)
			{
				result.Style = PopupEffectStyle.Potion;
				result.Intensity = rare;
			}
			bool flag = newItem.CanHavePrefixes() || newItem.accessory || newItem.bodySlot != -1 || newItem.headSlot != -1 || newItem.legSlot != -1 || (newItem.shoot != 0 && Main.projHook[newItem.shoot]) || newItem.mountType != -1;
			if (flag)
			{
				result.Style = PopupEffectStyle.Metal;
				result.Intensity = rare;
			}
			if (flag && newItem.magic)
			{
				result.Style = PopupEffectStyle.MagicWeapon;
				result.Intensity = rare;
			}
			if (flag && newItem.melee)
			{
				result.Style = PopupEffectStyle.MeleeWeapon;
				result.Intensity = rare;
			}
			if (flag && newItem.ranged)
			{
				result.Style = PopupEffectStyle.RangedWeapon;
				result.Intensity = rare;
			}
			return result;
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x005AF464 File Offset: 0x005AD664
		private static void CreateBubbleParticles(int n)
		{
			for (float num = 0f; num < 2f; num += 0.083333336f)
			{
				float num2 = 15f;
				float f = 6.2831855f * (num + Main.rand.NextFloat());
				FadingParticle fadingParticle = ParticleOrchestrator._poolFading.RequestParticle();
				fadingParticle.SetBasicInfo(TextureAssets.Bubble, null, f.ToRotationVector2() * (2f + 3f * Main.rand.NextFloat()), Main.MouseScreen + f.ToRotationVector2() * (10f + 40f * Main.rand.NextFloat()));
				fadingParticle.SetTypeInfo(num2, true);
				fadingParticle.AccelerationPerFrame = fadingParticle.Velocity * (-1f / num2);
				fadingParticle.LocalPosition -= fadingParticle.Velocity * 4f;
				fadingParticle.FadeInNormalizedTime = 0.2f;
				fadingParticle.FadeOutNormalizedTime = 0.7f;
				fadingParticle.Scale = Vector2.One;
				Main.ParticleSystem_OverInventory.Add(fadingParticle);
			}
		}

		// Token: 0x04005F23 RID: 24355
		private static int _justCraftedItemType;

		// Token: 0x04005F24 RID: 24356
		private static float _mouseItemGlow;
	}
}
