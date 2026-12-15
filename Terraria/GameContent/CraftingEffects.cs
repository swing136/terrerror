using System;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.Renderers;
using Terraria.ID;

namespace Terraria.GameContent
{
	// Token: 0x020004D9 RID: 1241
	public class CraftingEffects
	{
		// Token: 0x06002E42 RID: 11842 RVA: 0x005AF66C File Offset: 0x005AD86C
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

		// Token: 0x06002E43 RID: 11843 RVA: 0x005AF6A4 File Offset: 0x005AD8A4
		public static void OnCraftItemGranted(Recipe recipe, Item result, bool quickCraft)
		{
			PopupText.NewText(PopupTextContext.ItemCraft, result, Main.LocalPlayer.Center, recipe.createItem.stack, false, false);
			CraftingEffects.SpawnEffects_AfterGrantingItem(recipe, result, quickCraft);
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x005AF6CD File Offset: 0x005AD8CD
		public static void Update()
		{
			if (CraftingEffects._mouseItemGlow > 0f)
			{
				CraftingEffects._mouseItemGlow -= 0.035f;
			}
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x005AF6EB File Offset: 0x005AD8EB
		public static float GetGlow(Item cursorItem)
		{
			if (CraftingEffects._mouseItemGlow <= 0f || CraftingEffects._justCraftedItemType != cursorItem.type)
			{
				return 0f;
			}
			return CraftingEffects._mouseItemGlow;
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x005AF711 File Offset: 0x005AD911
		private static void SpawnEffects_BeforeGrantingItem(Recipe recipe, Item result)
		{
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x0000B7AA File Offset: 0x000099AA
		public static void SpawnEffects_AfterGrantingItem(Recipe recipe, Item result, bool quickCraft)
		{
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x005AF727 File Offset: 0x005AD927
		private static bool RecipeUsesCraftingStation(Recipe recipe, int tileId)
		{
			return recipe.requiredTile == tileId;
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x005AF734 File Offset: 0x005AD934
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

		// Token: 0x06002E4A RID: 11850 RVA: 0x005AF864 File Offset: 0x005ADA64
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

		// Token: 0x04005F5F RID: 24415
		private static int _justCraftedItemType;

		// Token: 0x04005F60 RID: 24416
		private static float _mouseItemGlow;
	}
}
