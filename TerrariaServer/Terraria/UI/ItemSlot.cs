using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Creative;
using Terraria.GameContent.Tile_Entities;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Chat;
using Terraria.GameInput;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Initializers;
using Terraria.Localization;
using Terraria.Testing;
using Terraria.UI.Chat;
using Terraria.UI.Gamepad;

namespace Terraria.UI
{
	// Token: 0x020001EA RID: 490
	public class ItemSlot
	{
		// Token: 0x06001C76 RID: 7286 RVA: 0x0050F87C File Offset: 0x0050DA7C
		static ItemSlot()
		{
			Color[,] array = new Color[3, 3];
			array[0, 0] = new Color(50, 106, 64);
			array[0, 1] = new Color(46, 106, 98);
			array[0, 2] = new Color(45, 85, 105);
			array[1, 0] = new Color(35, 106, 126);
			array[1, 1] = new Color(50, 89, 140);
			array[1, 2] = new Color(57, 70, 128);
			array[2, 0] = new Color(122, 63, 83);
			array[2, 1] = new Color(104, 46, 85);
			array[2, 2] = new Color(84, 37, 87);
			ItemSlot.LoadoutSlotColors = array;
			ItemSlot.OverdrawGlowSize = 1f;
			ItemSlot.OverdrawGlowColorMultiplier = Color.White;
			ItemSlot._dirtyHack = new Item[0];
			ItemSlot.canFavoriteAt[0] = true;
			ItemSlot.canFavoriteAt[1] = true;
			ItemSlot.canFavoriteAt[2] = true;
			ItemSlot.canFavoriteAt[32] = true;
			ItemSlot.retainFavoriteOnMoveAt[0] = true;
			ItemSlot.retainFavoriteOnMoveAt[1] = true;
			ItemSlot.retainFavoriteOnMoveAt[2] = true;
			ItemSlot.retainFavoriteOnMoveAt[32] = true;
			ItemSlot.retainFavoriteOnMoveAt[5] = true;
			ItemSlot.canLoadoutShareAt[8] = true;
			ItemSlot.canLoadoutShareAt[9] = true;
			ItemSlot.canLoadoutShareAt[10] = true;
			ItemSlot.canLoadoutShareAt[11] = true;
			ItemSlot.canLoadoutShareAt[12] = true;
			ItemSlot.canShareAt[0] = true;
			ItemSlot.canShareAt[1] = true;
			ItemSlot.canShareAt[2] = true;
			ItemSlot.canShareAt[32] = true;
			ItemSlot.canShareAt[15] = true;
			ItemSlot.canShareAt[4] = true;
			ItemSlot.canShareAt[32] = true;
			ItemSlot.canShareAt[5] = true;
			ItemSlot.canShareAt[6] = true;
			ItemSlot.canShareAt[7] = true;
			ItemSlot.canShareAt[27] = true;
			ItemSlot.canShareAt[26] = true;
			ItemSlot.canShareAt[23] = true;
			ItemSlot.canShareAt[24] = true;
			ItemSlot.canShareAt[39] = true;
			ItemSlot.canShareAt[25] = true;
			ItemSlot.canShareAt[38] = true;
			ItemSlot.canShareAt[22] = true;
			ItemSlot.canShareAt[35] = true;
			ItemSlot.canShareAt[3] = true;
			ItemSlot.canShareAt[8] = true;
			ItemSlot.canShareAt[9] = true;
			ItemSlot.canShareAt[10] = true;
			ItemSlot.canShareAt[11] = true;
			ItemSlot.canShareAt[12] = true;
			ItemSlot.canShareAt[33] = true;
			ItemSlot.canShareAt[16] = true;
			ItemSlot.canShareAt[20] = true;
			ItemSlot.canShareAt[18] = true;
			ItemSlot.canShareAt[19] = true;
			ItemSlot.canShareAt[17] = true;
			ItemSlot.canShareAt[29] = true;
			ItemSlot.canShareAt[34] = true;
			ItemSlot.canShareAt[30] = true;
			ItemSlot.canShareAt[41] = true;
			ItemSlot.canShareAt[42] = true;
			ItemSlot.canShareAt[43] = true;
			ItemSlot.canQuickDropAt[0] = true;
			ItemSlot.canQuickDropAt[1] = true;
			ItemSlot.canQuickDropAt[2] = true;
			ItemSlot.canQuickDropAt[6] = true;
			ItemSlot.canQuickDropAt[15] = true;
			ItemSlot.canQuickDropAt[4] = true;
			ItemSlot.canQuickDropAt[32] = true;
			ItemSlot.canQuickDropAt[3] = true;
			ItemSlot.hideNewAndShinyHighlightAt[13] = true;
			ItemSlot.hideNewAndShinyHighlightAt[21] = true;
			ItemSlot.hideNewAndShinyHighlightAt[37] = true;
			ItemSlot.hideNewAndShinyHighlightAt[14] = true;
			ItemSlot.hideNewAndShinyHighlightAt[22] = true;
			ItemSlot.hideNewAndShinyHighlightAt[35] = true;
			ItemSlot.canItemSwapAt[0] = true;
			ItemSlot.canItemSwapAt[4] = true;
			ItemSlot.canItemSwapAt[32] = true;
			ItemSlot.canItemSwapAt[3] = true;
			ItemSlot.canItemSwapAt[10] = true;
			ItemSlot.canItemSwapAt[8] = true;
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x0050FCA4 File Offset: 0x0050DEA4
		public static bool ShiftInUse
		{
			get
			{
				return Main.keyState.PressingShift() || ItemSlot.ShiftForcedOn;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x0050FCB9 File Offset: 0x0050DEB9
		public static bool ControlInUse
		{
			get
			{
				return Main.keyState.PressingControl();
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06001C79 RID: 7289 RVA: 0x0050FCC8 File Offset: 0x0050DEC8
		// (remove) Token: 0x06001C7A RID: 7290 RVA: 0x0050FCFC File Offset: 0x0050DEFC
		public static event ItemSlot.ItemTransferEvent OnItemTransferred;

		// Token: 0x06001C7B RID: 7291 RVA: 0x0050FD2F File Offset: 0x0050DF2F
		public static void AnnounceTransfer(ItemSlot.ItemTransferInfo info)
		{
			if (ItemSlot.OnItemTransferred != null)
			{
				ItemSlot.OnItemTransferred(info);
			}
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x0050FD44 File Offset: 0x0050DF44
		public static void PrepareForChest(Chest chest)
		{
			int maxItems = chest.maxItems;
			if (ItemSlot.inventoryGlowTimeChest.Length < maxItems)
			{
				Array.Resize<int>(ref ItemSlot.inventoryGlowTimeChest, maxItems);
			}
			if (ItemSlot.inventoryGlowHueChest.Length < maxItems)
			{
				Array.Resize<float>(ref ItemSlot.inventoryGlowHueChest, maxItems);
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0050FD84 File Offset: 0x0050DF84
		public static void SetGlowForChest(Chest chest)
		{
			ItemSlot.PrepareForChest(chest);
			int maxItems = chest.maxItems;
			for (int i = 0; i < maxItems; i++)
			{
				ItemSlot.SetGlow(i, -1f, true);
			}
			for (int j = 0; j < maxItems; j++)
			{
				CoinSlot.ForceSlotState(j, 3, chest.item[j]);
			}
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x0050FDD4 File Offset: 0x0050DFD4
		public static void SetGlow(int index, float hue, bool chest)
		{
			if (!chest)
			{
				ItemSlot.inventoryGlowTime[index] = 300;
				ItemSlot.inventoryGlowHue[index] = hue;
				return;
			}
			if (hue < 0f)
			{
				ItemSlot.inventoryGlowTimeChest[index] = 0;
				ItemSlot.inventoryGlowHueChest[index] = 0f;
				return;
			}
			ItemSlot.inventoryGlowTimeChest[index] = 300;
			ItemSlot.inventoryGlowHueChest[index] = hue;
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x0050FE2C File Offset: 0x0050E02C
		public static void UpdateInterface()
		{
			if (!Main.playerInventory || Main.player[Main.myPlayer].talkNPC == -1)
			{
				ItemSlot._customCurrencyForSavings = -1;
			}
			for (int i = 0; i < ItemSlot.inventoryGlowTime.Length; i++)
			{
				if (ItemSlot.inventoryGlowTime[i] > 0)
				{
					ItemSlot.inventoryGlowTime[i]--;
					if (ItemSlot.inventoryGlowTime[i] == 0)
					{
						ItemSlot.inventoryGlowHue[i] = 0f;
					}
				}
			}
			for (int j = 0; j < ItemSlot.inventoryGlowTimeChest.Length; j++)
			{
				if (ItemSlot.inventoryGlowTimeChest[j] > 0)
				{
					ItemSlot.inventoryGlowTimeChest[j]--;
					if (ItemSlot.inventoryGlowTimeChest[j] == 0 || ItemSlot.forceClearGlowsOnChest)
					{
						ItemSlot.inventoryGlowHueChest[j] = 0f;
					}
				}
			}
			ItemSlot.forceClearGlowsOnChest = false;
			for (int k = 0; k < ItemSlot.playerSlotPulseEffects.Length; k++)
			{
				ItemSlot.PulseEffect pulseEffect = ItemSlot.playerSlotPulseEffects[k];
				if (pulseEffect.itemInSlot != null)
				{
					ItemSlot.PulseEffect[] array = ItemSlot.playerSlotPulseEffects;
					int num = k;
					int num2 = array[num].time + 1;
					array[num].time = num2;
					if (num2 >= ItemSlot.PulseEffect.EffectDuration || pulseEffect.slotRef.Item.IsAir)
					{
						ItemSlot.playerSlotPulseEffects[k] = default(ItemSlot.PulseEffect);
					}
				}
			}
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x0050FF57 File Offset: 0x0050E157
		public static void IndicateBlockedSlot(PlayerItemSlotID.SlotReference slot)
		{
			ItemSlot.AddPulseEffect(slot, new Color(250, 40, 40, 255));
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x0050FF74 File Offset: 0x0050E174
		public static void AddPulseEffect(PlayerItemSlotID.SlotReference slot, Color color)
		{
			ItemSlot.PulseEffect pulseEffect = new ItemSlot.PulseEffect(slot, color);
			if (pulseEffect.itemInSlot.IsAir)
			{
				return;
			}
			ItemSlot.playerSlotPulseEffects[slot.SlotId] = pulseEffect;
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0050FFA9 File Offset: 0x0050E1A9
		public static void Handle(ref Item inv, int context = 0, bool allowInteract = true)
		{
			ItemSlot.singleSlotArray[0] = inv;
			ItemSlot.Handle(ItemSlot.singleSlotArray, context, 0, allowInteract);
			inv = ItemSlot.singleSlotArray[0];
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x0050FFCA File Offset: 0x0050E1CA
		public static bool HoverOverrideClick(Item inv, int context = 0)
		{
			ItemSlot.singleSlotArray[0] = inv;
			ItemSlot.OverrideHover(ItemSlot.singleSlotArray, context, 0);
			if (Main.cursorOverride >= 0 && Main.mouseLeftRelease && Main.mouseLeft)
			{
				ItemSlot.OverrideLeftClick(ItemSlot.singleSlotArray, context, 0);
				return true;
			}
			return false;
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00510006 File Offset: 0x0050E206
		public static void Handle(Item[] inv, int context = 0, int slot = 0, bool allowInteract = true)
		{
			ItemSlot.OverrideHover(inv, context, slot);
			if (allowInteract)
			{
				ItemSlot.LeftClick(inv, context, slot);
				ItemSlot.RightClick(inv, context, slot);
			}
			ItemSlot.MouseHover(inv, context, slot);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x0051002C File Offset: 0x0050E22C
		public static void OverrideHover(Item[] inv, int context = 0, int slot = 0)
		{
			if (!PlayerInput.UsingGamepad)
			{
				UILinkPointNavigator.SuggestUsage(ItemSlot.GetGamepadPointForSlot(inv, context, slot));
			}
			if (inv[slot].IsAir)
			{
				return;
			}
			if (Main.keyState.IsKeyDown(Main.FavoriteKey))
			{
				if (Main.drawingPlayerChat && ItemSlot.canShareAt[context])
				{
					Main.cursorOverride = 2;
					return;
				}
				if (ItemSlot.canFavoriteAt[context] || ItemSlot.canLoadoutShareAt[context])
				{
					Main.cursorOverride = 3;
					return;
				}
			}
			ItemSlot.AlternateClickAction? alternateClickAction = ItemSlot.GetAlternateClickAction(inv, context, slot);
			if (alternateClickAction != null)
			{
				Main.cursorOverride = alternateClickAction.Value.cursorOverride;
			}
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x005100BC File Offset: 0x0050E2BC
		public static ItemSlot.AlternateClickAction? GetAlternateClickAction(Item[] inv, int context, int slot)
		{
			Item item = inv[slot];
			if (item.IsAir || item.favorited)
			{
				return null;
			}
			bool flag = ItemSlot.Options.DisableLeftShiftTrashCan && !PlayerInput.UsingGamepad;
			if (ItemSlot.ControlInUse && !ItemSlot.Options.DisableQuickTrash && flag)
			{
				if (context <= 4 || context == 7 || context == 32)
				{
					return ItemSlot.AlternateClickAction.GetSellOrTrash(item);
				}
			}
			else if (ItemSlot.ShiftInUse)
			{
				if (Main.LocalPlayer.tileEntityAnchor.IsInValidUseTileEntity())
				{
					ItemSlot.AlternateClickAction? shiftClickAction = Main.LocalPlayer.tileEntityAnchor.GetTileEntity().GetShiftClickAction(inv, context, slot);
					if (shiftClickAction != null)
					{
						return shiftClickAction;
					}
				}
				switch (context)
				{
				case 0:
				case 1:
				case 2:
					if (Main.CreativeMenu.IsShowingResearchMenu())
					{
						if (context == 0)
						{
							return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferToChest);
						}
					}
					else if (Main.InReforgeMenu)
					{
						if (context == 0 && item.CanHavePrefixes())
						{
							return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferToChest);
						}
					}
					else if (Main.InGuideCraftMenu)
					{
						if (context == 0 && item.material)
						{
							return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferToChest);
						}
					}
					else if (Main.player[Main.myPlayer].chest != -1)
					{
						if (ChestUI.TryPlacingInChest(inv, slot, true, context))
						{
							return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferToChest);
						}
					}
					else if (!ItemSlot.Options.DisableQuickTrash && !flag)
					{
						return ItemSlot.AlternateClickAction.GetSellOrTrash(item);
					}
					break;
				case 3:
				case 4:
				case 32:
					if (Main.player[Main.myPlayer].ItemSpace(item).CanTakeItemToPersonalInventory)
					{
						return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferFromChest);
					}
					break;
				case 5:
				case 6:
				case 7:
				case 29:
					if (Main.player[Main.myPlayer].ItemSpace(inv[slot]).CanTakeItemToPersonalInventory)
					{
						return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.TransferToBackpack);
					}
					break;
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				case 33:
					if (Main.player[Main.myPlayer].ItemSpace(inv[slot]).CanTakeItemToPersonalInventory)
					{
						return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.Unequip);
					}
					break;
				}
			}
			return null;
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00510320 File Offset: 0x0050E520
		private static bool OverrideLeftClick(Item[] inv, int context = 0, int slot = 0)
		{
			if (Main.LocalPlayer.tileEntityAnchor.IsInValidUseTileEntity() && ItemSlot.ShiftInUse && Main.LocalPlayer.tileEntityAnchor.GetTileEntity().PerformShiftClickAction(inv, context, slot))
			{
				return true;
			}
			Item item = inv[slot];
			if (Main.cursorOverride == 2)
			{
				if (ChatManager.AddChatText(FontAssets.MouseText.Value, ItemTagHandler.GenerateTag(item), Vector2.One))
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				return true;
			}
			if (Main.cursorOverride == 3)
			{
				if (ItemSlot.canFavoriteAt[context])
				{
					ItemSlot.ToggleFavorited(item);
					return true;
				}
				if (ItemSlot.canLoadoutShareAt[context])
				{
					ItemSlot.ToggleLoadoutShare(inv, context, slot);
					return true;
				}
				return false;
			}
			else
			{
				if (Main.cursorOverride == 6)
				{
					Item item2 = item.DeepClone();
					if (!(ItemSlot.TryResearchingItem(ref item2, true) | ItemSlot.TryResearchingItem(ref Main.LocalPlayer.trashItem, false)))
					{
						SoundEngine.PlaySound(SoundID.TrashItem, -1, -1, 0f, 1f);
					}
					SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					Main.LocalPlayer.trashItem = item.Clone();
					ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(Main.LocalPlayer.trashItem, context, 6, 0));
					item.TurnToAir();
					if (context == 3 && Main.netMode == 1)
					{
						NetMessage.SendData(32, -1, -1, null, Main.LocalPlayer.chest, (float)slot, 0f, 0f, 0, 0, 0);
					}
					CoinSlot.ForceSlotState(slot, context, inv[slot]);
					return true;
				}
				if (Main.cursorOverride == 7)
				{
					if (context == 29)
					{
						Item item3 = new Item();
						item3.SetDefaults(inv[slot].type, null);
						item3.stack = (item3.OnlyNeedOneInInventory() ? 1 : item3.maxStack);
						item3.OnCreated(new JourneyDuplicationItemCreationContext());
						Player.GetItemLogger.Start();
						item3 = Main.LocalPlayer.GetItem(item3, GetItemSettings.QuickTransferFromSlot);
						Player.GetItemLogger.Stop();
						ItemSlot.DisplayTransfer_GetItem(inv, context, slot);
						SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
						return true;
					}
					Player.GetItemLogger.Start();
					inv[slot] = Main.LocalPlayer.GetItem(inv[slot], GetItemSettings.QuickTransferFromSlot);
					Player.GetItemLogger.Stop();
					ItemSlot.DisplayTransfer_GetItem(inv, context, slot);
					CoinSlot.ForceSlotState(slot, context, inv[slot]);
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					return true;
				}
				else
				{
					if (Main.cursorOverride == 8)
					{
						Player.GetItemLogger.Start();
						inv[slot] = Main.LocalPlayer.GetItem(inv[slot], GetItemSettings.QuickTransferFromSlot);
						Player.GetItemLogger.Stop();
						ItemSlot.DisplayTransfer_GetItem(inv, context, slot);
						if (Main.player[Main.myPlayer].chest > -1)
						{
							NetMessage.SendData(32, -1, -1, null, Main.player[Main.myPlayer].chest, (float)slot, 0f, 0f, 0, 0, 0);
						}
						CoinSlot.ForceSlotState(slot, context, inv[slot]);
						return true;
					}
					if (Main.cursorOverride == 9)
					{
						if (Main.CreativeMenu.IsShowingResearchMenu())
						{
							Main.CreativeMenu.SwapItem(ref inv[slot]);
							SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
							Main.CreativeMenu.SacrificeItemInSacrificeSlot();
						}
						else if (Main.InReforgeMenu)
						{
							if (item.stack <= 1)
							{
								Utils.Swap<Item>(ref inv[slot], ref Main.reforgeItem);
								ItemSlot.DisplayTransfer_TwoWay(inv, slot, context, Main.reforgeItem, 5);
								SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
							}
							else if (Main.reforgeItem.IsAir)
							{
								Main.reforgeItem = item.Clone();
								Main.reforgeItem.stack = 1;
								item.stack--;
								ItemSlot.DisplayTransfer_TwoWay(inv, slot, context, Main.reforgeItem, 5);
								SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
							}
						}
						else if (Main.InGuideCraftMenu)
						{
							Utils.Swap<Item>(ref inv[slot], ref Main.guideItem);
							ItemSlot.DisplayTransfer_TwoWay(inv, slot, context, Main.guideItem, 7);
							SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
						}
						else
						{
							ChestUI.TryPlacingInChest(inv, slot, false, context);
						}
						CoinSlot.ForceSlotState(slot, context, inv[slot]);
						return true;
					}
					if (Main.cursorOverride == 10)
					{
						Chest chest = Main.instance.shop[Main.npcShop];
						if (Main.LocalPlayer.SellItem(item, -1))
						{
							chest.AddItemToShop(item);
							ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(item, context, 15, 0));
							item.TurnToAir();
							SoundEngine.PlaySound(18, -1, -1, 1, 1f, 0f);
						}
						else if (item.value == 0)
						{
							chest.AddItemToShop(item);
							ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(item, context, 15, 0));
							item.TurnToAir();
							SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
						}
						return true;
					}
					return false;
				}
			}
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x005107C4 File Offset: 0x0050E9C4
		private static void ToggleFavorited(Item item)
		{
			item.favorited = !item.favorited;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x005107EA File Offset: 0x0050E9EA
		private static void ToggleLoadoutShare(Item[] inv, int context, int slot)
		{
			Item item = inv[slot];
			item.favorited = !item.favorited;
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			if (item.favorited)
			{
				Player.Settings.DisableLoadoutShareHint();
				ItemSlot.ClearSlotShareInOtherLoadouts(inv, context, slot);
			}
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x00510828 File Offset: 0x0050EA28
		private static void ClearSlotShareInOtherLoadouts(Item[] inv, int context, int slot)
		{
			foreach (EquipmentLoadout equipmentLoadout in Main.LocalPlayer.Loadouts)
			{
				Item[] array;
				if (inv == Main.LocalPlayer.armor)
				{
					array = equipmentLoadout.Armor;
				}
				else
				{
					if (inv != Main.LocalPlayer.dye)
					{
						Invariant.Assert(false, "Invalid inventory for loadout share action");
						return;
					}
					array = equipmentLoadout.Dye;
				}
				array[slot].favorited = false;
			}
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00510894 File Offset: 0x0050EA94
		public static void LeftClick(Item[] inv, int context = 0, int slot = 0)
		{
			if (Main.LocalPlayerHasPendingInventoryActions())
			{
				return;
			}
			Player player = Main.player[Main.myPlayer];
			inv[slot].newAndShiny = false;
			bool flag = Main.mouseLeftRelease && Main.mouseLeft;
			if (flag)
			{
				if (ItemSlot.OverrideLeftClick(inv, context, slot))
				{
					return;
				}
				if (player.itemAnimation != 0 || player.itemTime != 0)
				{
					return;
				}
			}
			int num = ItemSlot.PickItemMovementAction(inv, context, slot, Main.mouseItem);
			if (num != 3 && !flag)
			{
				return;
			}
			if (num == 0)
			{
				bool flag2 = false;
				if (context == 6 && Main.mouseItem.type != 0)
				{
					Item item = Main.mouseItem.DeepClone();
					if (ItemSlot.TryResearchingItem(ref item, true) | ItemSlot.TryResearchingItem(inv, slot, false))
					{
						flag2 = true;
					}
					inv[slot].SetDefaults(0, null);
				}
				ItemSlot.MouseItemSwap(ref inv[slot], context);
				if (inv[slot].stack > 0)
				{
					ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], 21, context, inv[slot].stack));
				}
				else
				{
					ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(Main.mouseItem, context, 21, Main.mouseItem.stack));
				}
				if (inv[slot].stack > 0)
				{
					if (context <= 17)
					{
						if (context == 0)
						{
							AchievementsHelper.NotifyItemPickup(player, inv[slot]);
							goto IL_13B;
						}
						if (context - 8 > 4 && context - 16 > 1)
						{
							goto IL_13B;
						}
					}
					else if (context != 25 && context != 27 && context != 33)
					{
						goto IL_13B;
					}
					AchievementsHelper.HandleOnEquip(player, inv[slot], context);
				}
				IL_13B:
				if (inv[slot].type == 0 || inv[slot].stack < 1)
				{
					inv[slot] = new Item();
				}
				if (Item.CanStack(Main.mouseItem, inv[slot]))
				{
					Utils.Swap<bool>(ref inv[slot].favorited, ref Main.mouseItem.favorited);
					if (inv[slot].stack != inv[slot].maxStack && Main.mouseItem.stack != Main.mouseItem.maxStack)
					{
						if (Main.mouseItem.stack + inv[slot].stack <= Main.mouseItem.maxStack)
						{
							inv[slot].stack += Main.mouseItem.stack;
							Main.mouseItem.stack = 0;
							ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], 21, context, inv[slot].stack));
						}
						else
						{
							int num2 = Main.mouseItem.maxStack - inv[slot].stack;
							inv[slot].stack += num2;
							Main.mouseItem.stack -= num2;
							ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], 21, context, num2));
						}
					}
				}
				if (Main.mouseItem.type == 0 || Main.mouseItem.stack < 1)
				{
					Main.mouseItem = new Item();
				}
				if (Main.mouseItem.type > 0 || inv[slot].type > 0)
				{
					if (context == 6 && Main.mouseItem.type == 0 && !flag2)
					{
						SoundEngine.PlaySound(SoundID.TrashItem, -1, -1, 0f, 1f);
					}
					SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
				}
				if (context == 3 && Main.netMode == 1)
				{
					NetMessage.SendData(32, -1, -1, null, player.chest, (float)slot, 0f, 0f, 0, 0, 0);
				}
				CoinSlot.ForceSlotState(slot, context, inv[slot]);
				return;
			}
			if (num == 1)
			{
				if (Main.mouseItem.stack == 1 && Main.mouseItem.type > 0 && inv[slot].type > 0 && inv[slot].IsNotTheSameAs(Main.mouseItem))
				{
					ItemSlot.MouseItemSwap(ref inv[slot], context);
					SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					if (inv[slot].stack > 0)
					{
						if (context <= 12)
						{
							if (context == 0)
							{
								AchievementsHelper.NotifyItemPickup(player, inv[slot]);
								goto IL_57E;
							}
							if (context - 8 > 4)
							{
								goto IL_57E;
							}
						}
						else if (context - 16 > 1 && context != 33)
						{
							goto IL_57E;
						}
						AchievementsHelper.HandleOnEquip(player, inv[slot], context);
					}
				}
				else if (Main.mouseItem.type == 0 && inv[slot].type > 0)
				{
					ItemSlot.MouseItemSwap(ref inv[slot], context);
					if (inv[slot].type == 0 || inv[slot].stack < 1)
					{
						inv[slot] = new Item();
					}
					if (Main.mouseItem.type == 0 || Main.mouseItem.stack < 1)
					{
						Main.mouseItem = new Item();
					}
					if (Main.mouseItem.type > 0 || inv[slot].type > 0)
					{
						SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					}
				}
				else if (Main.mouseItem.type > 0 && inv[slot].type == 0)
				{
					if (Main.mouseItem.stack == 1)
					{
						ItemSlot.MouseItemSwap(ref inv[slot], context);
						if (inv[slot].type == 0 || inv[slot].stack < 1)
						{
							inv[slot] = new Item();
						}
						if (Main.mouseItem.type == 0 || Main.mouseItem.stack < 1)
						{
							Main.mouseItem = new Item();
						}
						if (Main.mouseItem.type > 0 || inv[slot].type > 0)
						{
							SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
						}
					}
					else
					{
						inv[slot] = Main.mouseItem.Clone();
						Main.mouseItem.stack--;
						inv[slot].stack = 1;
						SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					}
					if (inv[slot].stack > 0)
					{
						if (context <= 17)
						{
							if (context == 0)
							{
								AchievementsHelper.NotifyItemPickup(player, inv[slot]);
								goto IL_57E;
							}
							if (context - 8 > 4 && context - 16 > 1)
							{
								goto IL_57E;
							}
						}
						else if (context != 25 && context != 27 && context != 33)
						{
							goto IL_57E;
						}
						AchievementsHelper.HandleOnEquip(player, inv[slot], context);
					}
				}
				IL_57E:
				if ((context == 23 || context == 24 || context == 39) && Main.netMode == 1)
				{
					NetMessage.SendData(121, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 0f, 0, 0, 0);
				}
				if (context == 38 && Main.netMode == 1)
				{
					NetMessage.SendData(121, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 3f, 0, 0, 0);
				}
				if (context == 26 && Main.netMode == 1)
				{
					NetMessage.SendData(124, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 0f, 0, 0, 0);
				}
				CoinSlot.ForceSlotState(slot, context, inv[slot]);
				return;
			}
			if (num == 2)
			{
				if (Main.mouseItem.stack == 1 && Main.mouseItem.dye > 0 && inv[slot].type > 0 && inv[slot].type != Main.mouseItem.type)
				{
					ItemSlot.MouseItemSwap(ref inv[slot], context);
					SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					if (inv[slot].stack > 0)
					{
						if (context <= 17)
						{
							if (context == 0)
							{
								AchievementsHelper.NotifyItemPickup(player, inv[slot]);
								goto IL_8B0;
							}
							if (context - 8 > 4 && context - 16 > 1)
							{
								goto IL_8B0;
							}
						}
						else if (context != 25 && context != 27 && context != 33)
						{
							goto IL_8B0;
						}
						AchievementsHelper.HandleOnEquip(player, inv[slot], context);
					}
				}
				else if (Main.mouseItem.type == 0 && inv[slot].type > 0)
				{
					ItemSlot.MouseItemSwap(ref inv[slot], context);
					if (inv[slot].type == 0 || inv[slot].stack < 1)
					{
						inv[slot] = new Item();
					}
					if (Main.mouseItem.type == 0 || Main.mouseItem.stack < 1)
					{
						Main.mouseItem = new Item();
					}
					if (Main.mouseItem.type > 0 || inv[slot].type > 0)
					{
						SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					}
				}
				else if (Main.mouseItem.dye > 0 && inv[slot].type == 0)
				{
					if (Main.mouseItem.stack == 1)
					{
						ItemSlot.MouseItemSwap(ref inv[slot], context);
						if (inv[slot].type == 0 || inv[slot].stack < 1)
						{
							inv[slot] = new Item();
						}
						if (Main.mouseItem.type == 0 || Main.mouseItem.stack < 1)
						{
							Main.mouseItem = new Item();
						}
						if (Main.mouseItem.type > 0 || inv[slot].type > 0)
						{
							SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
						}
					}
					else
					{
						Main.mouseItem.stack--;
						inv[slot].SetDefaults(Main.mouseItem.type, null);
						SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					}
					if (inv[slot].stack > 0)
					{
						if (context <= 17)
						{
							if (context == 0)
							{
								AchievementsHelper.NotifyItemPickup(player, inv[slot]);
								goto IL_8B0;
							}
							if (context - 8 > 4 && context - 16 > 1)
							{
								goto IL_8B0;
							}
						}
						else if (context != 25 && context != 27 && context != 33)
						{
							goto IL_8B0;
						}
						AchievementsHelper.HandleOnEquip(player, inv[slot], context);
					}
				}
				IL_8B0:
				if (context == 25 && Main.netMode == 1)
				{
					NetMessage.SendData(121, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 1f, 0, 0, 0);
				}
				if (context == 27 && Main.netMode == 1)
				{
					NetMessage.SendData(124, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 1f, 0, 0, 0);
					return;
				}
			}
			else
			{
				if (num == 3)
				{
					ItemSlot.HandleShopSlot(inv, slot, false, true);
					return;
				}
				if (num == 4)
				{
					Chest chest = Main.instance.shop[Main.npcShop];
					if (player.SellItem(Main.mouseItem, -1))
					{
						chest.AddItemToShop(Main.mouseItem);
						Main.mouseItem.SetDefaults(0, null);
						SoundEngine.PlaySound(18, -1, -1, 1, 1f, 0f);
						ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], 21, 15, 0));
					}
					else if (Main.mouseItem.value == 0)
					{
						chest.AddItemToShop(Main.mouseItem);
						Main.mouseItem.SetDefaults(0, null);
						SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
						ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], 21, 15, 0));
					}
					Main.stackSplit = 9999;
					return;
				}
				if (num == 5 && Main.mouseItem.IsAir)
				{
					SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
					Main.mouseItem.SetDefaults(inv[slot].type, null);
					Main.mouseItem.stack = (Main.mouseItem.OnlyNeedOneInInventory() ? 1 : Main.mouseItem.maxStack);
					Main.mouseItem.OnCreated(new JourneyDuplicationItemCreationContext());
					ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], 29, 21, 0));
				}
			}
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00511302 File Offset: 0x0050F502
		private static void MouseItemSwap(ref Item slot, int context)
		{
			Utils.Swap<Item>(ref slot, ref Main.mouseItem);
			if (!ItemSlot.retainFavoriteOnMoveAt[context])
			{
				slot.favorited = false;
				Main.mouseItem.favorited = false;
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x0051132B File Offset: 0x0050F52B
		private static void SwapClearFavorite(ref Item item1, ref Item item2)
		{
			item1.favorited = false;
			item2.favorited = false;
			Utils.Swap<Item>(ref item1, ref item2);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x00511344 File Offset: 0x0050F544
		private static bool TryResearchingItem(Item[] inv, int slot, bool onlySacrificeIfItWouldFinishResearch = false)
		{
			return ItemSlot.TryResearchingItem(ref inv[slot], onlySacrificeIfItWouldFinishResearch);
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00511354 File Offset: 0x0050F554
		private static bool TryResearchingItem(ref Item item, bool onlySacrificeIfItWouldFinishResearch = false)
		{
			if (!Main.IsJourneyMode)
			{
				return false;
			}
			if (item == null || item.IsAir)
			{
				return false;
			}
			int num;
			CreativeUI.ItemSacrificeResult itemSacrificeResult = Main.CreativeMenu.SacrificeItem(ref item, out num, false, onlySacrificeIfItWouldFinishResearch);
			if (itemSacrificeResult == CreativeUI.ItemSacrificeResult.CannotSacrifice)
			{
				return false;
			}
			if (itemSacrificeResult == CreativeUI.ItemSacrificeResult.SacrificedAndDone)
			{
				SoundEngine.PlaySound(64, -1, -1, 1, 1f, 0f);
			}
			else
			{
				SoundEngine.PlaySound(63, -1, -1, 1, 1f, 0f);
			}
			return true;
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x005113C0 File Offset: 0x0050F5C0
		public static bool ShouldHighlightSlotForMouseItem(int context, int slot, Item checkItem)
		{
			bool result = false;
			if (!checkItem.IsAir)
			{
				if (context == 8 || context == 9 || context == 10 || context == 11)
				{
					bool flag = slot >= 10;
					result = (checkItem.vanity == flag && Main.LocalPlayer.armor[slot].type != checkItem.type && Main.LocalPlayer.IsItemSlotUnlockedAndUsable(slot) && ItemSlot.CanEquipInArmorSlot(Main.LocalPlayer, checkItem, slot));
				}
				else if (context == 23)
				{
					result = ((checkItem.headSlot > 0 && slot == 0) || (checkItem.bodySlot > 0 && slot == 1) || (checkItem.legSlot > 0 && slot == 2));
				}
				else if (context == 26)
				{
					result = (checkItem.headSlot > -1);
				}
				else if (context == 12)
				{
					result = (Main.LocalPlayer.IsItemSlotUnlockedAndUsable(slot) && checkItem.dye > 0);
				}
				else if (context == 33 || context == 25 || context == 27)
				{
					result = (checkItem.dye > 0);
				}
				else if (context == 16)
				{
					result = (checkItem.mountType == -1 && Main.projHook[checkItem.shoot]);
				}
				else if (context == 17)
				{
					result = (checkItem.mountType != -1 && !MountID.Sets.Cart[checkItem.mountType]);
				}
				else if (context == 39)
				{
					result = (checkItem.mountType != -1);
				}
				else if (context == 19)
				{
					result = (checkItem.buffType > 0 && Main.vanityPet[checkItem.buffType] && !Main.lightPet[checkItem.buffType]);
				}
				else if (context == 18)
				{
					result = (checkItem.mountType != -1 && MountID.Sets.Cart[checkItem.mountType]);
				}
				else if (context == 20)
				{
					result = (checkItem.buffType > 0 && Main.lightPet[checkItem.buffType]);
				}
				else if (context == 24)
				{
					TEDisplayDoll tedisplayDoll = Main.LocalPlayer.tileEntityAnchor.GetTileEntity() as TEDisplayDoll;
					result = (checkItem.accessory && ItemSlot.CanEquipAccessoryInSlot(checkItem, true, tedisplayDoll.AccSlots, slot));
				}
				else if (context == 38)
				{
					result = TEDisplayDoll.AcceptedInWeaponSlot(checkItem);
				}
			}
			return result;
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x005115E4 File Offset: 0x0050F7E4
		public static void GetDimSlotForMouseItem(int context, int slot, Item checkItem, out float itemFade)
		{
			bool flag = false;
			itemFade = 1f;
			if (!checkItem.IsAir)
			{
				if (context == 8 || context == 9 || context == 10 || context == 11)
				{
					flag = (!Main.LocalPlayer.IsItemSlotUnlockedAndUsable(slot) || !ItemSlot.CanEquipInArmorSlot(Main.LocalPlayer, checkItem, slot));
				}
				else if (context == 23)
				{
					flag = ((checkItem.headSlot <= 0 || slot != 0) && (checkItem.bodySlot <= 0 || slot != 1) && (checkItem.legSlot <= 0 || slot != 2));
				}
				else if (context == 26)
				{
					flag = (checkItem.headSlot <= -1);
				}
				else if (context == 12)
				{
					flag = (!Main.LocalPlayer.IsItemSlotUnlockedAndUsable(slot) || checkItem.dye <= 0);
				}
				else if (context == 33 || context == 25 || context == 27)
				{
					flag = (checkItem.dye <= 0);
				}
				else if (context == 16)
				{
					flag = (checkItem.mountType != -1 || !Main.projHook[checkItem.shoot]);
				}
				else if (context == 17)
				{
					flag = (checkItem.mountType == -1 || MountID.Sets.Cart[checkItem.mountType]);
				}
				else if (context == 39)
				{
					flag = (checkItem.mountType == -1 || MountID.Sets.Cart[checkItem.mountType]);
				}
				else if (context == 19)
				{
					flag = (checkItem.buffType <= 0 || !Main.vanityPet[checkItem.buffType] || Main.lightPet[checkItem.buffType]);
				}
				else if (context == 18)
				{
					flag = (checkItem.mountType == -1 || !MountID.Sets.Cart[checkItem.mountType]);
				}
				else if (context == 20)
				{
					flag = (checkItem.buffType <= 0 || !Main.lightPet[checkItem.buffType]);
				}
				else if (context == 24)
				{
					TEDisplayDoll tedisplayDoll = Main.LocalPlayer.tileEntityAnchor.GetTileEntity() as TEDisplayDoll;
					flag = (!checkItem.accessory || !ItemSlot.CanEquipAccessoryInSlot(checkItem, true, tedisplayDoll.AccSlots, slot));
				}
				else if (context == 38)
				{
					flag = !TEDisplayDoll.AcceptedInWeaponSlot(checkItem);
				}
			}
			if (flag)
			{
				itemFade = 0.5f;
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00511810 File Offset: 0x0050FA10
		public static bool CanEquipInArmorSlot(Player player, Item checkItem, int slot)
		{
			bool flag = slot % 10 < 3;
			bool flag2 = slot < 10;
			if (flag)
			{
				switch (slot % 10)
				{
				case 0:
					if (checkItem.headSlot < 0)
					{
						return false;
					}
					break;
				case 1:
					if (checkItem.bodySlot < 0)
					{
						return false;
					}
					break;
				case 2:
					if (checkItem.legSlot < 0)
					{
						return false;
					}
					break;
				}
				if (flag2)
				{
					return ItemID.Sets.DualEquipArmor[checkItem.type] || !ItemSlot.HasSameItemInSlot(checkItem, ItemSlot.VanityArmorSlots(player));
				}
				return ItemID.Sets.DualEquipArmor[checkItem.type] || !ItemSlot.HasSameItemInSlot(checkItem, ItemSlot.ArmorSlots(player));
			}
			else
			{
				if (!checkItem.accessory)
				{
					return false;
				}
				if (flag2)
				{
					return ItemSlot.CanEquipAccessoryInSlot(checkItem, false, ItemSlot.AccSlots(player), slot) && !ItemSlot.HasSameItemInSlot(checkItem, ItemSlot.VanityAccSlots(player));
				}
				return ItemSlot.CanEquipAccessoryInSlot(checkItem, true, ItemSlot.VanityAccSlots(player), slot) && !ItemSlot.HasSameItemInSlot(checkItem, ItemSlot.AccSlots(player));
			}
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x005118FC File Offset: 0x0050FAFC
		public static int PickItemMovementAction(Item[] inv, int context, int slot, Item checkItem)
		{
			Player player = Main.player[Main.myPlayer];
			int result = -1;
			if (context == 0)
			{
				result = 0;
			}
			else if (context == 1)
			{
				if (checkItem.type == 0 || checkItem.type == 71 || checkItem.type == 72 || checkItem.type == 73 || checkItem.type == 74)
				{
					result = 0;
				}
			}
			else if (context == 2)
			{
				if (checkItem.FitsAmmoSlot())
				{
					result = 0;
				}
			}
			else if (context == 3)
			{
				result = 0;
			}
			else if (context == 4 || context == 32)
			{
				Item[] item = Main.LocalPlayer.GetCurrentContainer().item;
				if (!ChestUI.IsBlockedFromTransferIntoChest(checkItem, item))
				{
					result = 0;
				}
			}
			else if (context == 5)
			{
				if (checkItem.CanHavePrefixes() || checkItem.type == 0)
				{
					result = 1;
				}
			}
			else if (context == 6)
			{
				result = 0;
			}
			else if (context == 7)
			{
				if (checkItem.material || checkItem.type == 0)
				{
					result = 0;
				}
			}
			else if (context == 8 || context == 9 || context == 10 || context == 11)
			{
				if (checkItem.type == 0 || ItemSlot.CanEquipInArmorSlot(Main.LocalPlayer, checkItem, slot))
				{
					result = 1;
				}
			}
			else if (context == 23)
			{
				if (checkItem.type == 0 || (checkItem.headSlot > 0 && slot == 0) || (checkItem.bodySlot > 0 && slot == 1) || (checkItem.legSlot > 0 && slot == 2))
				{
					result = 1;
				}
			}
			else if (context == 26)
			{
				if (checkItem.type == 0 || checkItem.headSlot > 0)
				{
					result = 1;
				}
			}
			else if (context == 24)
			{
				TEDisplayDoll tedisplayDoll = Main.LocalPlayer.tileEntityAnchor.GetTileEntity() as TEDisplayDoll;
				if (checkItem.type == 0 || (checkItem.accessory && ItemSlot.CanEquipAccessoryInSlot(checkItem, true, tedisplayDoll.AccSlots, slot)))
				{
					result = 1;
				}
			}
			else if (context == 12 || context == 25 || context == 27 || context == 33)
			{
				result = 2;
			}
			else if (context == 15)
			{
				if (checkItem.type == 0 && inv[slot].type > 0)
				{
					result = 3;
				}
				else if (checkItem.type == inv[slot].type && checkItem.type > 0 && checkItem.stack < checkItem.maxStack && inv[slot].stack > 0)
				{
					result = 3;
				}
				else if (inv[slot].type == 0 && checkItem.type > 0 && (checkItem.type < 71 || checkItem.type > 74))
				{
					result = 4;
				}
			}
			else if (context == 16)
			{
				if (checkItem.type == 0 || Main.projHook[checkItem.shoot])
				{
					result = 1;
				}
			}
			else if (context == 17)
			{
				if (checkItem.type == 0 || (checkItem.mountType != -1 && !MountID.Sets.Cart[checkItem.mountType]))
				{
					result = 1;
				}
			}
			else if (context == 39)
			{
				if (checkItem.type == 0 || checkItem.mountType != -1)
				{
					result = 1;
				}
			}
			else if (context == 38)
			{
				if (checkItem.type == 0 || TEDisplayDoll.AcceptedInWeaponSlot(checkItem))
				{
					result = 1;
				}
			}
			else if (context == 19)
			{
				if (checkItem.type == 0 || (checkItem.buffType > 0 && Main.vanityPet[checkItem.buffType] && !Main.lightPet[checkItem.buffType]))
				{
					result = 1;
				}
			}
			else if (context == 18)
			{
				if (checkItem.type == 0 || (checkItem.mountType != -1 && MountID.Sets.Cart[checkItem.mountType]))
				{
					result = 1;
				}
			}
			else if (context == 20)
			{
				if (checkItem.type == 0 || (checkItem.buffType > 0 && Main.lightPet[checkItem.buffType]))
				{
					result = 1;
				}
			}
			else if (context == 29 && checkItem.type == 0 && inv[slot].type > 0)
			{
				result = 5;
			}
			if (context == 30)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x00511CBC File Offset: 0x0050FEBC
		public static void RightClick(Item[] inv, int context = 0, int slot = 0)
		{
			if (Main.LocalPlayerHasPendingInventoryActions())
			{
				return;
			}
			Player player = Main.player[Main.myPlayer];
			inv[slot].newAndShiny = false;
			if (player.itemAnimation > 0)
			{
				return;
			}
			if (context == 15)
			{
				ItemSlot.HandleShopSlot(inv, slot, true, false);
				return;
			}
			if (!Main.mouseRight)
			{
				return;
			}
			if (context == 6 || context == 34)
			{
				return;
			}
			if (Main.mouseItem.IsAir || !Item.CanStack(inv[slot], Main.mouseItem))
			{
				if (!PlayerInput.UsingGamepadUI && context == 0 && ItemID.Sets.OpenableBag[inv[slot].type])
				{
					if (Main.mouseRightRelease)
					{
						ItemSlot.TryOpenContainer(inv, context, slot, player);
					}
					return;
				}
				if (!PlayerInput.UsingGamepadUI && ItemSlot.canItemSwapAt[context] && inv[slot].stack == 1 && ItemID.Sets.HasItemSwap[inv[slot].type])
				{
					if (Main.mouseRightRelease)
					{
						ItemSlot.TryItemSwap(inv[slot]);
					}
					return;
				}
				if (context == 9 || context == 11)
				{
					if (Main.mouseRightRelease)
					{
						ItemSlot.SwapVanityEquip(inv, context, slot, player);
					}
					return;
				}
				if ((context == 0 || context == 4 || context == 32 || context == 3) && inv[slot].stack == 1 && !PlayerInput.UsingGamepadUI && (inv[slot].CanBeEquipped() || inv[slot].dye > 0))
				{
					if (Main.mouseRightRelease)
					{
						ItemSlot.SwapEquip(inv, context, slot);
					}
					return;
				}
			}
			if (Main.stackSplit <= 1 && !inv[slot].IsAir)
			{
				int num = Main.superFastStack + 1;
				for (int i = 0; i < num; i++)
				{
					if ((Item.CanStack(Main.mouseItem, inv[slot]) && Main.mouseItem.stack < Main.mouseItem.maxStack) || Main.mouseItem.type == 0)
					{
						ItemSlot.PickupItemIntoMouse(inv, context, slot, player);
						SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
						ItemSlot.RefreshStackSplitCooldown();
					}
				}
			}
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x00511E74 File Offset: 0x00510074
		public static void PickupItemIntoMouse(Item[] inv, int context, int slot, Player player)
		{
			if (Main.mouseItem.type == 0)
			{
				Main.mouseItem = inv[slot].Clone();
				if (context == 29)
				{
					Main.mouseItem.SetDefaults(Main.mouseItem.type, null);
					Main.mouseItem.OnCreated(new JourneyDuplicationItemCreationContext());
				}
				Main.mouseItem.stack = 0;
				if (inv[slot].favorited && inv[slot].stack == 1)
				{
					Main.mouseItem.favorited = true;
				}
				else
				{
					Main.mouseItem.favorited = false;
				}
				ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(inv[slot], context, 21, 0));
			}
			Main.mouseItem.stack++;
			if (context != 29)
			{
				inv[slot].stack--;
			}
			if (inv[slot].stack <= 0)
			{
				inv[slot] = new Item();
			}
			CoinSlot.ForceSlotState(slot, context, inv[slot]);
			if (context == 3 && Main.netMode == 1)
			{
				NetMessage.SendData(32, -1, -1, null, player.chest, (float)slot, 0f, 0f, 0, 0, 0);
			}
			if ((context == 23 || context == 24 || context == 39) && Main.netMode == 1)
			{
				NetMessage.SendData(121, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 0f, 0, 0, 0);
			}
			if (context == 25 && Main.netMode == 1)
			{
				NetMessage.SendData(121, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 1f, 0, 0, 0);
			}
			if (context == 38 && Main.netMode == 1)
			{
				NetMessage.SendData(121, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 3f, 0, 0, 0);
			}
			if (context == 26 && Main.netMode == 1)
			{
				NetMessage.SendData(124, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 0f, 0, 0, 0);
			}
			if (context == 27 && Main.netMode == 1)
			{
				NetMessage.SendData(124, -1, -1, null, Main.myPlayer, (float)player.tileEntityAnchor.interactEntityID, (float)slot, 1f, 0, 0, 0);
			}
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0051207F File Offset: 0x0051027F
		public static void RefreshStackSplitCooldown()
		{
			if (Main.stackSplit == 0)
			{
				Main.stackSplit = 30;
				return;
			}
			Main.stackSplit = Main.stackDelay;
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0051209C File Offset: 0x0051029C
		private static void TryOpenContainer(Item[] inv, int context, int slot, Player player)
		{
			Item item = inv[slot];
			Player.GetItemLogger.Start();
			bool flag = ItemSlot.TryOpenContainer_GrantItems(item, player);
			Player.GetItemLogger.Stop();
			ItemSlot.DisplayTransfer_GetItem(inv, context, slot);
			if (!flag)
			{
				return;
			}
			item.stack--;
			if (item.stack == 0)
			{
				item.SetDefaults(0, null);
			}
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			Main.stackSplit = 30;
			Main.mouseRightRelease = false;
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x00512114 File Offset: 0x00510314
		private static bool TryOpenContainer_GrantItems(Item item, Player player)
		{
			if (ItemID.Sets.BossBag[item.type])
			{
				player.OpenBossBag(item.type);
			}
			else if (ItemID.Sets.IsFishingCrate[item.type])
			{
				player.OpenFishingCrate(item.type);
			}
			else if (item.type == 3093)
			{
				player.OpenHerbBag(3093);
			}
			else if (item.type == 4345)
			{
				player.OpenCanofWorms(item.type);
			}
			else if (item.type == 4410)
			{
				player.OpenOyster(item.type);
			}
			else if (item.type == 1774)
			{
				player.OpenGoodieBag(1774);
			}
			else if (item.type == 6142)
			{
				player.OpenChilletEgg(6142);
			}
			else if (item.type == 3085)
			{
				if (!player.ConsumeItem(327, false, true))
				{
					return false;
				}
				player.OpenLockBox(3085);
			}
			else if (item.type == 4879)
			{
				if (!player.HasItemInInventoryOrOpenVoidBag(329))
				{
					return false;
				}
				player.OpenShadowLockbox(4879);
			}
			else if (item.type == 1869)
			{
				player.OpenPresent(1869);
			}
			else
			{
				if (item.type != 599 && item.type != 600 && item.type != 601)
				{
					return false;
				}
				player.OpenLegacyPresent(item.type);
			}
			return true;
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00512298 File Offset: 0x00510498
		private static void SwapVanityEquip(Item[] inv, int context, int slot, Player player)
		{
			if (Main.npcShop > 0)
			{
				return;
			}
			Item item = inv[slot - 10];
			if (inv[slot].IsAir && item.IsAir)
			{
				return;
			}
			if (context == 11)
			{
				if (!inv[slot].IsAir && !ItemSlot.CanEquipAccessoryInSlot(inv[slot], false, ItemSlot.AccSlots(Main.LocalPlayer), slot - 10))
				{
					return;
				}
				if (!item.IsAir && !ItemSlot.CanEquipAccessoryInSlot(item, true, ItemSlot.VanityAccSlots(Main.LocalPlayer), slot))
				{
					return;
				}
			}
			ItemSlot.SwapClearFavorite(ref inv[slot], ref inv[slot - 10]);
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			if (inv[slot].stack > 0)
			{
				if (context <= 12)
				{
					if (context == 0)
					{
						AchievementsHelper.NotifyItemPickup(player, inv[slot]);
						return;
					}
					if (context - 8 > 4)
					{
						return;
					}
				}
				else if (context - 16 > 1 && context != 33)
				{
					return;
				}
				AchievementsHelper.HandleOnEquip(player, inv[slot], context);
			}
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00512374 File Offset: 0x00510574
		private static void TryItemSwap(Item item)
		{
			int type = item.type;
			if (type <= 5330)
			{
				if (type <= 4346)
				{
					if (type == 2611)
					{
						goto IL_394;
					}
					if (type != 4131)
					{
						if (type != 4346)
						{
							return;
						}
						goto IL_1E0;
					}
				}
				else if (type <= 5060)
				{
					if (type == 4767)
					{
						goto IL_264;
					}
					if (type - 5059 > 1)
					{
						return;
					}
					item.ChangeItemType((item.type == 5059) ? 5060 : 5059);
					ItemSlot.AfterItemSwap(type, item.type);
					return;
				}
				else
				{
					if (type == 5309)
					{
						goto IL_290;
					}
					switch (type)
					{
					case 5323:
						goto IL_238;
					case 5324:
						item.ChangeItemType(5329);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					case 5325:
						break;
					case 5326:
					case 5327:
					case 5328:
						return;
					case 5329:
						item.ChangeItemType(5330);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					case 5330:
						item.ChangeItemType(5324);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					default:
						return;
					}
				}
				item.ChangeItemType((item.type == 5325) ? 4131 : 5325);
				ItemSlot.AfterItemSwap(type, item.type);
				return;
			}
			if (type <= 5455)
			{
				if (type <= 5391)
				{
					switch (type)
					{
					case 5358:
						item.ChangeItemType(5360);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					case 5359:
						item.ChangeItemType(5358);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					case 5360:
						item.ChangeItemType(5361);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					case 5361:
						item.ChangeItemType(5359);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					default:
						if (type != 5391)
						{
							return;
						}
						break;
					}
				}
				else
				{
					if (type == 5437)
					{
						item.ChangeItemType(5358);
						ItemSlot.AfterItemSwap(type, item.type);
						return;
					}
					switch (type)
					{
					case 5453:
						goto IL_264;
					case 5454:
						goto IL_290;
					case 5455:
						goto IL_238;
					default:
						return;
					}
				}
			}
			else if (type <= 6168)
			{
				if (type == 5526)
				{
					goto IL_394;
				}
				if (type != 6168)
				{
					return;
				}
				item.ChangeItemType(6169);
				ItemSlot.AfterItemSwap(type, item.type);
				return;
			}
			else
			{
				if (type == 6169)
				{
					item.ChangeItemType(6193);
					ItemSlot.AfterItemSwap(type, item.type);
					return;
				}
				switch (type)
				{
				case 6190:
				case 6195:
					item.ChangeItemType((item.type == 6190) ? 6195 : 6190);
					ItemSlot.AfterItemSwap(type, item.type);
					return;
				case 6191:
				case 6192:
					return;
				case 6193:
					item.ChangeItemType(6194);
					ItemSlot.AfterItemSwap(type, item.type);
					return;
				case 6194:
					item.ChangeItemType(6168);
					ItemSlot.AfterItemSwap(type, item.type);
					return;
				default:
					return;
				}
			}
			IL_1E0:
			item.ChangeItemType((item.type == 4346) ? 5391 : 4346);
			ItemSlot.AfterItemSwap(type, item.type);
			return;
			IL_238:
			item.ChangeItemType((item.type == 5323) ? 5455 : 5323);
			ItemSlot.AfterItemSwap(type, item.type);
			return;
			IL_264:
			item.ChangeItemType((item.type == 4767) ? 5453 : 4767);
			ItemSlot.AfterItemSwap(type, item.type);
			return;
			IL_290:
			item.ChangeItemType((item.type == 5309) ? 5454 : 5309);
			ItemSlot.AfterItemSwap(type, item.type);
			return;
			IL_394:
			item.ChangeItemType((item.type == 2611) ? 5526 : 2611);
			ItemSlot.AfterItemSwap(type, item.type);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x00512740 File Offset: 0x00510940
		private static void AfterItemSwap(int oldType, int newType)
		{
			if (newType == 5324 || newType == 5329 || newType == 5330 || newType == 4346 || newType == 5391 || newType == 5358 || newType == 5361 || newType == 5360 || newType == 5359 || newType == 2611 || newType == 5526 || newType == 6168 || newType == 6169 || newType == 6193 || newType == 6194)
			{
				SoundEngine.PlaySound(22, -1, -1, 1, 1f, 0f);
			}
			else
			{
				SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			}
			Main.stackSplit = 30;
			Main.mouseRightRelease = false;
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00512800 File Offset: 0x00510A00
		public static void HandleItemPickupAction<TItemInfo>(ItemSlot.ItemPickupAction<TItemInfo> action, TItemInfo entry, int slotItemType, int slotItemStack, ref int stackLimiter)
		{
			if (!Main.mouseItem.IsAir && slotItemType != Main.mouseItem.type)
			{
				return;
			}
			bool flag = stackLimiter == -1;
			if (Main.stackSplit > 1 || flag)
			{
				return;
			}
			if (stackLimiter == 0)
			{
				stackLimiter = slotItemStack;
			}
			int num = Math.Min(Main.superFastStack + 1, stackLimiter);
			stackLimiter -= num;
			if (stackLimiter == 0)
			{
				stackLimiter = -1;
			}
			action(entry, num);
			ItemSlot.RefreshStackSplitCooldown();
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x00512878 File Offset: 0x00510A78
		private static void HandleShopSlot(Item[] inv, int slot, bool rightClickIsValid, bool leftClickIsValid)
		{
			if (Main.cursorOverride == 2)
			{
				return;
			}
			Chest chest = Main.instance.shop[Main.npcShop];
			bool flag = (Main.mouseRight && rightClickIsValid) || (Main.mouseLeft && leftClickIsValid);
			if (Main.stackSplit <= 1 && flag && inv[slot].type > 0 && (Item.CanStack(Main.mouseItem, inv[slot]) || Main.mouseItem.type == 0))
			{
				int num = Main.superFastStack + 1;
				if (ItemSlot.CanBulkBuy(inv[slot]))
				{
					num *= ItemSlot.GetBulkBuyAmount(inv[slot]);
				}
				Player localPlayer = Main.LocalPlayer;
				for (int i = 0; i < num; i++)
				{
					if (Main.mouseItem.stack < Main.mouseItem.maxStack || Main.mouseItem.type == 0)
					{
						long num2;
						long price;
						localPlayer.GetItemExpectedPrice(inv[slot], out num2, out price);
						if (localPlayer.BuyItem(price, inv[slot].shopSpecialCurrency) && inv[slot].stack > 0)
						{
							if (i == 0)
							{
								if (inv[slot].value > 0)
								{
									SoundEngine.PlaySound(18, -1, -1, 1, 1f, 0f);
								}
								else
								{
									SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
								}
							}
							if (Main.mouseItem.type == 0)
							{
								Main.mouseItem.SetDefaults(inv[slot].type, null);
								if (inv[slot].prefix != 0)
								{
									Main.mouseItem.Prefix((int)inv[slot].prefix);
								}
								Main.mouseItem.stack = 0;
							}
							if (!inv[slot].buyOnce && inv[slot].shopSpecialCurrency == -1)
							{
								Main.shopSellbackHelper.Add(inv[slot]);
							}
							Main.mouseItem.stack++;
							ItemSlot.RefreshStackSplitCooldown();
							if (inv[slot].buyOnce)
							{
								Item item = inv[slot];
								int num3 = item.stack - 1;
								item.stack = num3;
								if (num3 <= 0)
								{
									inv[slot].SetDefaults(0, null);
								}
							}
							ItemSlot.AnnounceTransfer(new ItemSlot.ItemTransferInfo(Main.mouseItem, 15, 21, 0));
						}
					}
				}
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00512A75 File Offset: 0x00510C75
		public static void Draw(SpriteBatch spriteBatch, ref Item inv, int context, Vector2 position, Color lightColor = default(Color))
		{
			ItemSlot.singleSlotArray[0] = inv;
			ItemSlot.Draw(spriteBatch, ItemSlot.singleSlotArray, context, 0, position, lightColor);
			inv = ItemSlot.singleSlotArray[0];
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x00512A9C File Offset: 0x00510C9C
		public static void Draw(SpriteBatch spriteBatch, Item[] inv, int context, int slot, Vector2 position, Color lightColor = default(Color))
		{
			Player player = Main.player[Main.myPlayer];
			Item item = inv[slot];
			float inventoryScale = Main.inventoryScale;
			Color color = Color.White;
			if (lightColor != Color.Transparent)
			{
				color = lightColor;
			}
			bool flag = false;
			if (context == 36)
			{
				flag = true;
				context = 13;
			}
			else if (context == 13 && slot == player.selectedItem && !player.selectedItemState.HasActiveOverride)
			{
				flag = true;
			}
			bool flag2 = false;
			int num = 0;
			int gamepadPointForSlot = ItemSlot.GetGamepadPointForSlot(inv, context, slot);
			if (PlayerInput.UsingGamepadUI)
			{
				flag2 = (UILinkPointNavigator.CurrentPoint == gamepadPointForSlot);
				if (PlayerInput.SettingsForUI.PreventHighlightsForGamepad)
				{
					flag2 = false;
				}
				if (context == 0)
				{
					num = player.DpadRadial.GetDrawMode(slot);
					if (num > 0 && !PlayerInput.CurrentProfile.UsingDpadHotbar())
					{
						num = 0;
					}
				}
			}
			Texture2D value = TextureAssets.InventoryBack.Value;
			Color color2 = Main.inventoryBack;
			bool flag3 = false;
			bool highlightThingsForMouse = PlayerInput.SettingsForUI.HighlightThingsForMouse;
			if (!item.IsAir && item.favorited && ItemSlot.retainFavoriteOnMoveAt[context])
			{
				value = TextureAssets.InventoryBack10.Value;
				if (context == 32)
				{
					value = TextureAssets.InventoryBack19.Value;
				}
			}
			else if (!item.IsAir && (ItemSlot.DrawNewAndShinyHighlightOverride || (ItemSlot.Options.HighlightNewItems && item.newAndShiny && !ItemSlot.hideNewAndShinyHighlightAt[context] && !ItemID.Sets.NeverAppearsAsNewInInventory[item.type])))
			{
				value = TextureAssets.InventoryBack15.Value;
				float num2 = (float)Main.mouseTextColor / 255f;
				num2 = num2 * 0.2f + 0.8f;
				color2 = color2.MultiplyRGBA(new Color(num2, num2, num2));
			}
			else if (!highlightThingsForMouse && item.type > 0 && item.stack > 0 && num != 0 && context != 13 && context != 21 && context != 37 && context != 22 && context != 35)
			{
				value = TextureAssets.InventoryBack15.Value;
				float num3 = (float)Main.mouseTextColor / 255f;
				num3 = num3 * 0.2f + 0.8f;
				if (num == 1)
				{
					color2 = color2.MultiplyRGBA(new Color(num3, num3 / 2f, num3 / 2f));
				}
				else
				{
					color2 = color2.MultiplyRGBA(new Color(num3 / 2f, num3, num3 / 2f));
				}
			}
			else if (context == 0 && slot < 10)
			{
				value = TextureAssets.InventoryBack9.Value;
			}
			else if (context == 28)
			{
				value = TextureAssets.InventoryBack7.Value;
				color2 = Color.White;
			}
			else if (context == 16 || context == 17 || context == 19 || context == 18 || context == 20 || context == 17)
			{
				value = TextureAssets.InventoryBack3.Value;
			}
			else if (context == 10 || context == 8)
			{
				value = TextureAssets.InventoryBack13.Value;
				color2 = ItemSlot.GetColorByLoadout(slot, context);
			}
			else if (context == 24 || context == 23 || context == 39 || context == 38 || context == 26)
			{
				value = TextureAssets.InventoryBack8.Value;
			}
			else if (context == 11 || context == 9)
			{
				value = TextureAssets.InventoryBack13.Value;
				color2 = ItemSlot.GetColorByLoadout(slot, context);
			}
			else if (context == 25 || context == 27 || context == 33)
			{
				value = TextureAssets.InventoryBack12.Value;
			}
			else if (context == 12)
			{
				value = TextureAssets.InventoryBack13.Value;
				color2 = ItemSlot.GetColorByLoadout(slot, context);
			}
			else if (context == 3)
			{
				value = TextureAssets.InventoryBack5.Value;
			}
			else if (context == 4 || context == 32)
			{
				value = TextureAssets.InventoryBack2.Value;
			}
			else if (context == 7 || context == 5)
			{
				value = TextureAssets.InventoryBack4.Value;
			}
			else if (context == 6)
			{
				value = TextureAssets.InventoryBack7.Value;
			}
			else if (context == 13)
			{
				byte b = 200;
				if (slot == Main.LocalPlayer.selectedItemState.Hotbar)
				{
					value = TextureAssets.InventoryBack20.Value;
					b = byte.MaxValue;
				}
				if (flag)
				{
					value = TextureAssets.InventoryBack14.Value;
					b = byte.MaxValue;
				}
				color2 = new Color((int)b, (int)b, (int)b, (int)b);
			}
			else if (context == 14 || context == 21 || context == 37)
			{
				flag3 = true;
			}
			else if (context == 15)
			{
				value = TextureAssets.InventoryBack6.Value;
			}
			else if (context == 29)
			{
				color2 = new Color(53, 69, 127, 255);
				value = TextureAssets.InventoryBack18.Value;
			}
			else if (context == 34)
			{
				color2 = new Color(25, 44, 65, 180) * 0.9f;
				value = TextureAssets.InventoryBack18.Value;
			}
			else if (context == 30)
			{
				flag3 = !flag2;
			}
			else if (context == 22 || context == 42 || context == 43)
			{
				value = TextureAssets.InventoryBack4.Value;
				if (context == 42 || context == 43)
				{
					color2 = new Color(20, 40, 60, 180) * 0.9f;
					color2 = new Color(16, 36, 56, 180) * 0.9f;
					color2 = Utils.ShiftBlueToCyanTheme(color2);
					value = TextureAssets.InventoryBack18.Value;
					if (slot == 0)
					{
						value = TextureAssets.InventoryBack18.Value;
					}
				}
				if (ItemSlot.DrawGoldBGForCraftingMaterial)
				{
					ItemSlot.DrawGoldBGForCraftingMaterial = false;
					value = TextureAssets.InventoryBack14.Value;
					float num4 = (float)color2.A / 255f;
					if (num4 < 0.7f)
					{
						num4 = Utils.GetLerpValue(0f, 0.7f, num4, true);
					}
					else
					{
						num4 = 1f;
					}
					color2 = Color.White * num4;
				}
			}
			else if (context == 35)
			{
				value = TextureAssets.InventoryBack2.Value;
				if (ItemSlot.DrawGoldBGForCraftingMaterial)
				{
					ItemSlot.DrawGoldBGForCraftingMaterial = false;
					value = TextureAssets.InventoryBack14.Value;
					float num5 = (float)color2.A / 255f;
					if (num5 < 0.7f)
					{
						num5 = Utils.GetLerpValue(0f, 0.7f, num5, true);
					}
					else
					{
						num5 = 1f;
					}
					color2 = Color.White * num5;
				}
			}
			else if (context == 41)
			{
				color2 = new Color(20, 40, 60, 180) * 0.9f;
				color2 = new Color(16, 36, 56, 180) * 0.9f;
				color2 = Utils.ShiftBlueToCyanTheme(color2);
				value = TextureAssets.InventoryBack18.Value;
			}
			if ((context == 0 || context == 2) && ItemSlot.inventoryGlowTime[slot] > 0 && !inv[slot].favorited && !inv[slot].IsAir)
			{
				float scale = Main.invAlpha / 255f;
				Color value2 = new Color(63, 65, 151, 255) * scale;
				Color value3 = Main.hslToRgb(ItemSlot.inventoryGlowHue[slot], 1f, 0.5f, byte.MaxValue) * scale;
				float num6 = (float)ItemSlot.inventoryGlowTime[slot] / 300f;
				num6 *= num6;
				color2 = Color.Lerp(value2, value3, num6 / 2f);
				value = TextureAssets.InventoryBack13.Value;
			}
			if ((context == 4 || context == 32 || context == 3) && ItemSlot.inventoryGlowTimeChest[slot] > 0 && !inv[slot].favorited && !inv[slot].IsAir)
			{
				float scale2 = Main.invAlpha / 255f;
				Color value4 = new Color(130, 62, 102, 255) * scale2;
				if (context == 3)
				{
					value4 = new Color(104, 52, 52, 255) * scale2;
				}
				Color value5 = Main.hslToRgb(ItemSlot.inventoryGlowHueChest[slot], 1f, 0.5f, byte.MaxValue) * scale2;
				float num7 = (float)ItemSlot.inventoryGlowTimeChest[slot] / 300f;
				num7 *= num7;
				color2 = Color.Lerp(value4, value5, num7 / 2f);
				value = TextureAssets.InventoryBack13.Value;
			}
			if (flag2)
			{
				value = TextureAssets.InventoryBack14.Value;
				color2 = Color.White;
				if (item.favorited)
				{
					value = TextureAssets.InventoryBack17.Value;
				}
				if (context == 34)
				{
					color2 = Color.Gray;
				}
			}
			if (context == 41 || context == 43 || context == 42)
			{
				color2 = color2.MultiplyRGBA(lightColor);
			}
			if (context == 28 && Main.MouseScreen.Between(position, position + value.Size() * inventoryScale) && !player.mouseInterface)
			{
				value = TextureAssets.InventoryBack14.Value;
				color2 = Color.White;
			}
			CoinSlot.CoinDrawState coinDrawState;
			CoinSlot.UpdateDrawState(slot, context, item, out coinDrawState);
			float num8 = 1f;
			ItemSlot.GetDimSlotForMouseItem(context, slot, Main.mouseItem, out num8);
			color2 *= num8;
			if (!flag3)
			{
				spriteBatch.Draw(value, position, null, color2, 0f, default(Vector2), inventoryScale, SpriteEffects.None, 0f);
				if (context == 32 || context == 0 || context == 2 || context == 1)
				{
					int num9 = (context == 32) ? (slot + PlayerItemSlotID.Bank4_0) : slot;
					ItemSlot.PulseEffect pulseEffect = ItemSlot.playerSlotPulseEffects[num9];
					if (pulseEffect.IsActive)
					{
						float num10 = (float)ItemSlot.PulseEffect.EffectDuration;
						float num11 = 0.5f;
						float num12 = 3.1415927f;
						float num13 = (float)pulseEffect.time / num10;
						Color color3 = pulseEffect.color * (float)(0.5 + 0.2 * -(float)Math.Cos((double)num13 * 3.141592653589793 * 2.0 * (double)num11 + (double)num12));
						color3 *= 1f - num13 * num13 * num13 * num13;
						spriteBatch.Draw(TextureAssets.InventoryBack21.Value, position, null, color3, 0f, default(Vector2), inventoryScale, SpriteEffects.None, 0f);
					}
				}
				if (context == 41 && ItemSlot.DrawSelectionHighlightForGridSlot)
				{
					spriteBatch.Draw(TextureAssets.InventoryBack24.Value, position, null, Main.inventoryBack, 0f, default(Vector2), inventoryScale, SpriteEffects.None, 0f);
				}
			}
			if (ItemSlot.ShouldHighlightSlotForMouseItem(context, slot, Main.mouseItem))
			{
				Color color4 = color2;
				if (value == TextureAssets.InventoryBack3.Value)
				{
					color4 = new Color(50, 106, 46, (int)color2.A);
				}
				else if (value == TextureAssets.InventoryBack8.Value)
				{
					color4 = new Color(46, 106, 98, (int)color2.A);
				}
				else if (value == TextureAssets.InventoryBack12.Value)
				{
					color4 = new Color(45, 85, 105, (int)color2.A);
				}
				else if (value == TextureAssets.InventoryBack13.Value)
				{
					ItemSlot.TryGetSlotColor(Main.LocalPlayer.CurrentLoadoutIndex, context, out color4);
					color4.A = color2.A;
				}
				color4 *= 2f;
				spriteBatch.Draw(TextureAssets.InventoryBack22.Value, position, null, color4, 0f, default(Vector2), inventoryScale, SpriteEffects.None, 0f);
			}
			else if (!item.IsAir && item.favorited)
			{
				bool flag4 = ItemSlot.canLoadoutShareAt[context];
			}
			int num14 = -1;
			switch (context)
			{
			case 7:
				num14 = 18;
				break;
			case 8:
			case 23:
				if (slot == 0)
				{
					num14 = 0;
				}
				if (slot == 1)
				{
					num14 = 6;
				}
				if (slot == 2)
				{
					num14 = 12;
				}
				break;
			case 9:
				if (slot == 10)
				{
					num14 = 3;
				}
				if (slot == 11)
				{
					num14 = 9;
				}
				if (slot == 12)
				{
					num14 = 15;
				}
				break;
			case 10:
			case 24:
				num14 = 11;
				break;
			case 11:
				num14 = 2;
				break;
			case 12:
			case 25:
			case 27:
			case 33:
				num14 = 1;
				break;
			case 16:
				num14 = 4;
				break;
			case 17:
			case 39:
				num14 = 13;
				break;
			case 18:
				num14 = 7;
				break;
			case 19:
				num14 = 10;
				break;
			case 20:
				num14 = 17;
				break;
			case 26:
				num14 = 0;
				break;
			}
			int num15 = -1;
			float num16 = 1f;
			int num17 = -1;
			if (ItemSlot.canLoadoutShareAt[context])
			{
				int? num18;
				Item sharedLoadoutItem = ItemSlot.GetSharedLoadoutItem(context, slot, out num18);
				if (item.IsAir && num18 != null)
				{
					item = sharedLoadoutItem;
					num14 = -1;
					num16 = num8;
					num15 = num18.Value;
					num8 *= 0.6f;
				}
				else if (!item.IsAir && item.favorited)
				{
					num17 = Main.LocalPlayer.CurrentLoadoutIndex;
				}
			}
			if (item.IsAir && num14 != -1)
			{
				float num19 = 0.35f;
				Texture2D value6 = TextureAssets.Extra[54].Value;
				Rectangle rectangle = value6.Frame(3, 7, num14 % 3, num14 / 3, 0, 0);
				rectangle.Width -= 2;
				rectangle.Height -= 2;
				spriteBatch.Draw(value6, position + value.Size() / 2f * inventoryScale, new Rectangle?(rectangle), Color.White * (num19 * num8), 0f, rectangle.Size() / 2f, inventoryScale, SpriteEffects.None, 0f);
			}
			Vector2 vector = value.Size() * inventoryScale;
			bool flag5 = (item.type > 0 && item.stack > 0) || coinDrawState.fadeItem > 0;
			if (flag5)
			{
				ItemSlot.ItemDisplayKey key = new ItemSlot.ItemDisplayKey
				{
					Context = context,
					Slot = slot
				};
				ulong num20;
				if (ItemSlot._nextTickDrawAvailable.TryGetValue(key, out num20) && num20 > Main.EverLastingTicker)
				{
					flag5 = false;
				}
			}
			if (flag5)
			{
				float scale3;
				if (item.IsACoin || coinDrawState.fadeItem > 0)
				{
					scale3 = CoinSlot.DrawItemCoin(spriteBatch, position + vector / 2f - new Vector2(0f, coinDrawState.coinYOffset * inventoryScale), (coinDrawState.fadeItem > 0) ? coinDrawState.fadeItem : item.type, coinDrawState.coinAnimFrame, inventoryScale, 32f, color, num8 * coinDrawState.fadeScale);
				}
				else if (item.type == 3817)
				{
					scale3 = ItemSlot.DrawItemIcon(item, context, spriteBatch, position + vector / 2f - new Vector2(0f, coinDrawState.coinYOffset * inventoryScale), inventoryScale, 32f, color, num8, false);
				}
				else
				{
					scale3 = ItemSlot.DrawItemIcon(item, context, spriteBatch, position + vector / 2f, inventoryScale, 32f, color, num8, false);
				}
				if (Main.DoGlowingMouseItemDraw)
				{
					float glow = CraftingEffects.GetGlow(item);
					float num21 = glow;
					num21 *= num21;
					bool flag6 = true;
					if (!Main.FlashyEffectsInterface)
					{
						flag6 = false;
					}
					if (glow > 0f && flag6)
					{
						float num22 = Utils.Remap(num21, 1f, 0f, 1f, 2f, true);
						float fromValue = Utils.Remap((float)Main.stackCounter, 0f, 8f, 0f, 1f, true);
						if (Main.superFastStack > 0)
						{
							fromValue = 1f;
						}
						Utils.Remap(fromValue, 0f, 1f, 1f, 0.5f, true);
						num21 *= Utils.Remap(glow, 1f, 0.95f, 0.5f, 1f, true);
						MiscShaderData miscShaderData = GameShaders.Misc["MouseItem"];
						miscShaderData.UseSaturation(num21);
						miscShaderData.UseColor(Main.OurFavoriteColor);
						miscShaderData.Apply(null);
						if (item.IsACoin || coinDrawState.fadeItem > 0)
						{
							scale3 = CoinSlot.DrawItemCoin(spriteBatch, position + vector / 2f - new Vector2(0f, coinDrawState.coinYOffset * inventoryScale), (coinDrawState.fadeItem > 0) ? coinDrawState.fadeItem : item.type, coinDrawState.coinAnimFrame, inventoryScale * num22, 32f, color, num8 * coinDrawState.fadeScale);
						}
						else
						{
							scale3 = ItemSlot.DrawItemIcon(item, context, spriteBatch, position + vector / 2f, inventoryScale * num22, 32f, color, num8, false);
						}
						Main.pixelShader.CurrentTechnique.Passes[0].Apply();
					}
				}
				if (item.type == 5324 || item.type == 5329 || item.type == 5330)
				{
					Vector2 value7 = new Vector2(2f, -6f) * inventoryScale;
					int type = item.type;
					if (type != 5324)
					{
						if (type != 5329)
						{
							if (type == 5330)
							{
								Texture2D value8 = TextureAssets.Extra[257].Value;
								Rectangle rectangle2 = value8.Frame(3, 1, 0, 0, 0, 0);
								spriteBatch.Draw(value8, position + value7 + new Vector2(40f, 40f) * inventoryScale, new Rectangle?(rectangle2), color * num8, 0f, rectangle2.Size() / 2f, 1f, SpriteEffects.None, 0f);
							}
						}
						else
						{
							Texture2D value9 = TextureAssets.Extra[257].Value;
							Rectangle rectangle3 = value9.Frame(3, 1, 1, 0, 0, 0);
							spriteBatch.Draw(value9, position + value7 + new Vector2(40f, 40f) * inventoryScale, new Rectangle?(rectangle3), color * num8, 0f, rectangle3.Size() / 2f, 1f, SpriteEffects.None, 0f);
						}
					}
					else
					{
						Texture2D value10 = TextureAssets.Extra[257].Value;
						Rectangle rectangle4 = value10.Frame(3, 1, 2, 0, 0, 0);
						spriteBatch.Draw(value10, position + value7 + new Vector2(40f, 40f) * inventoryScale, new Rectangle?(rectangle4), color * num8, 0f, rectangle4.Size() / 2f, 1f, SpriteEffects.None, 0f);
					}
				}
				if (item.type == 6168 || item.type == 6169 || item.type == 6193 || item.type == 6194)
				{
					Texture2D value11 = TextureAssets.Extra[308].Value;
					Vector2 value12 = new Vector2(39f, 40f) * inventoryScale;
					int type = item.type;
					if (type <= 6169)
					{
						if (type != 6168)
						{
							if (type == 6169)
							{
								Rectangle rectangle5 = value11.Frame(1, 4, 0, 1, 0, 0);
								Vector2 origin = rectangle5.Size() / 2f;
								rectangle5.Height--;
								spriteBatch.Draw(value11, position + value12, new Rectangle?(rectangle5), color * num8, 0f, origin, inventoryScale, SpriteEffects.None, 0f);
							}
						}
						else
						{
							Rectangle rectangle6 = value11.Frame(1, 4, 0, 0, 0, 0);
							Vector2 origin2 = rectangle6.Size() / 2f;
							rectangle6.Height--;
							spriteBatch.Draw(value11, position + value12, new Rectangle?(rectangle6), color * num8, 0f, origin2, inventoryScale, SpriteEffects.None, 0f);
						}
					}
					else if (type != 6193)
					{
						if (type == 6194)
						{
							Rectangle rectangle7 = value11.Frame(1, 4, 0, 3, 0, 0);
							Vector2 origin3 = rectangle7.Size() / 2f;
							rectangle7.Height--;
							spriteBatch.Draw(value11, position + value12, new Rectangle?(rectangle7), color * num8, 0f, origin3, inventoryScale, SpriteEffects.None, 0f);
						}
					}
					else
					{
						Rectangle rectangle8 = value11.Frame(1, 4, 0, 2, 0, 0);
						Vector2 origin4 = rectangle8.Size() / 2f;
						rectangle8.Height--;
						spriteBatch.Draw(value11, position + value12, new Rectangle?(rectangle8), color * num8, 0f, origin4, inventoryScale, SpriteEffects.None, 0f);
					}
				}
				int num23 = -1;
				if (context == 13)
				{
					if (item.DD2Summon)
					{
						for (int i = 0; i < 58; i++)
						{
							if (inv[i].type == 3822)
							{
								num23 += inv[i].stack;
							}
						}
						if (num23 >= 0)
						{
							num23++;
						}
					}
					if (item.useAmmo > 0)
					{
						int useAmmo = item.useAmmo;
						num23 = 0;
						for (int j = 0; j < 58; j++)
						{
							if (inv[j].ammo == useAmmo)
							{
								num23 += inv[j].stack;
							}
						}
					}
					if (item.fishingPole > 0)
					{
						num23 = 0;
						for (int k = 0; k < 58; k++)
						{
							if (inv[k].bait > 0)
							{
								num23 += inv[k].stack;
							}
						}
					}
					if (item.tileWand > 0)
					{
						int tileWand = item.tileWand;
						num23 = 0;
						for (int l = 0; l < 58; l++)
						{
							if (inv[l].type == tileWand)
							{
								num23 += inv[l].stack;
							}
						}
					}
					int num24;
					if (player.TryGetFlexibleWandAvailableUsageCount(item, out num24))
					{
						num23 = num24;
					}
					else if (item.GetFlexibleTileWand() != null && item.GetFlexibleTileWand().ShowsHoverAmmoIcon)
					{
						num23 = 0;
					}
					int type = item.type;
					if (type - 1071 <= 1 || type - 1543 <= 1)
					{
						Item item2 = player.FindPaintOrCoating();
						if (item2 != null)
						{
							num23 = item2.stack;
						}
					}
					if (item.type == 509 || item.type == 851 || item.type == 850 || item.type == 3612 || item.type == 3625 || item.type == 3611)
					{
						num23 = 0;
						for (int m = 0; m < 58; m++)
						{
							if (inv[m].type == 530)
							{
								num23 += inv[m].stack;
							}
						}
					}
				}
				if (num23 != -1)
				{
					ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, num23.ToString(), position + new Vector2(8f, 30f) * inventoryScale, color, 0f, Vector2.Zero, new Vector2(inventoryScale * 0.8f), -1f, inventoryScale);
				}
				if (context != 37 && (item.stack > 1 || coinDrawState.stackTextDrawFadeOverload > 0f) && num23 == -1)
				{
					Vector2 vector2 = new Vector2(10f, (float)(26 + FontAssets.ItemStack.Value.LineSpacing));
					float num25 = inventoryScale * coinDrawState.stackTextScale;
					if (context == 43)
					{
						vector2 += new Vector2(-5f, 7f);
						num25 *= 1.2f;
					}
					float scale4 = (coinDrawState.stackTextDrawFadeOverload > 0f) ? coinDrawState.stackTextDrawFadeOverload : 1f;
					ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, item.stack.ToString(), position + vector2 * inventoryScale, color * scale4, 0f, new Vector2(0f, (float)FontAssets.ItemStack.Value.LineSpacing), new Vector2(num25), -1f, num25);
				}
				if (context == 13)
				{
					string text = string.Concat(slot + 1);
					if (text == "10")
					{
						text = "0";
					}
					ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, text, position + new Vector2(8f, 4f) * inventoryScale, color, 0f, Vector2.Zero, new Vector2(inventoryScale), -1f, inventoryScale);
				}
				if (context == 13 && item.potion)
				{
					Vector2 position2 = position + value.Size() * inventoryScale / 2f - TextureAssets.Cd.Value.Size() * inventoryScale / 2f;
					Color color5 = item.GetAlpha(color) * ((float)player.potionDelay / (float)player.potionDelayTime);
					spriteBatch.Draw(TextureAssets.Cd.Value, position2, null, color5, 0f, default(Vector2), scale3, SpriteEffects.None, 0f);
				}
				if (context == 13 && item.healMana > 0)
				{
					Vector2 position3 = position + value.Size() * inventoryScale / 2f - TextureAssets.Cd.Value.Size() * inventoryScale / 2f;
					Color color6 = item.GetAlpha(color) * Utils.Remap((float)player.manaPotionDelay, 300f, 0f, 1f, 0f, true);
					spriteBatch.Draw(TextureAssets.Cd.Value, position3, null, color6, 0f, default(Vector2), scale3, SpriteEffects.None, 0f);
				}
				if (context == 34)
				{
					Vector2 position4 = position + value.Size() * inventoryScale / 2f - TextureAssets.Cd.Value.Size() * inventoryScale / 2f;
					Color color7 = item.GetAlpha(color) * 0.5f;
					spriteBatch.Draw(TextureAssets.Cd.Value, position4, null, color7, 0f, default(Vector2), scale3, SpriteEffects.None, 0f);
				}
				if ((context == 10 || context == 18) && item.expertOnly && !Main.expertMode)
				{
					Vector2 position5 = position + value.Size() * inventoryScale / 2f - TextureAssets.Cd.Value.Size() * inventoryScale / 2f;
					Color white = Color.White;
					spriteBatch.Draw(TextureAssets.Cd.Value, position5, null, white * num8, 0f, default(Vector2), scale3, SpriteEffects.None, 0f);
				}
				if (num17 != -1)
				{
					float num26 = 0.7f;
					int num27 = (int)MathHelper.Clamp((float)(310 + num17), 310f, 312f);
					Texture2D value13 = TextureAssets.Extra[num27].Value;
					Rectangle value14 = value13.Frame(1, 1, 0, 0, 0, 0);
					float scale5 = 1f * inventoryScale;
					spriteBatch.Draw(value13, position, new Rectangle?(value14), Color.White * (num26 * num16), 0f, Vector2.Zero, scale5, SpriteEffects.None, 0f);
				}
				if (num15 != -1)
				{
					float num28 = 0.7f;
					int num29 = (int)MathHelper.Clamp((float)(313 + num15), 313f, 315f);
					Texture2D value15 = TextureAssets.Extra[num29].Value;
					Rectangle value16 = value15.Frame(1, 1, 0, 0, 0, 0);
					float scale6 = 1f * inventoryScale;
					spriteBatch.Draw(value15, position, new Rectangle?(value16), Color.White * (num28 * num16), 0f, Vector2.Zero, scale6, SpriteEffects.None, 0f);
				}
			}
			else if (context == 6)
			{
				Texture2D value17 = TextureAssets.Trash.Value;
				Vector2 position6 = position + value.Size() * inventoryScale / 2f - value17.Size() * inventoryScale / 2f;
				spriteBatch.Draw(value17, position6, null, new Color(100, 100, 100, 100), 0f, default(Vector2), inventoryScale, SpriteEffects.None, 0f);
			}
			if (context == 0 && slot < 10)
			{
				float num30 = inventoryScale;
				string text2 = string.Concat(slot + 1);
				if (text2 == "10")
				{
					text2 = "0";
				}
				Color baseColor = Main.inventoryBack;
				int num31 = 0;
				if (Main.player[Main.myPlayer].selectedItem == slot)
				{
					baseColor = Color.White;
					baseColor.A = 200;
					num31 -= 2;
					num30 *= 1.4f;
				}
				ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, text2, position + new Vector2(6f, (float)(4 + num31)) * inventoryScale, baseColor, 0f, Vector2.Zero, new Vector2(inventoryScale), -1f, inventoryScale);
			}
			if (gamepadPointForSlot != -1)
			{
				UILinkPointNavigator.SetPosition(gamepadPointForSlot, position + vector * 0.75f);
			}
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x0051479C File Offset: 0x0051299C
		public static Color GetColorByLoadout(int slot, int context)
		{
			Color color = Color.White;
			Color color2;
			if (ItemSlot.TryGetSlotColor(Main.LocalPlayer.CurrentLoadoutIndex, context, out color2))
			{
				color = color2;
			}
			Color value = new Color(color.ToVector4() * Main.inventoryBack.ToVector4());
			float num = Utils.Remap((float)(Main.timeForVisualEffects - ItemSlot._lastTimeForVisualEffectsThatLoadoutWasChanged), 0f, 30f, 0.5f, 0f, true);
			if (!Main.FlashyEffectsInterface)
			{
				num = 0f;
			}
			return Color.Lerp(value, Color.White, num * num * num);
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00514823 File Offset: 0x00512A23
		public static void RecordLoadoutChange()
		{
			ItemSlot._lastTimeForVisualEffectsThatLoadoutWasChanged = Main.timeForVisualEffects;
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x00514830 File Offset: 0x00512A30
		public static bool TryGetSlotColor(int loadoutIndex, int context, out Color color)
		{
			color = default(Color);
			if (loadoutIndex < 0 || loadoutIndex >= 3)
			{
				return false;
			}
			int num = -1;
			switch (context)
			{
			case 8:
			case 10:
				num = 0;
				break;
			case 9:
			case 11:
				num = 1;
				break;
			case 12:
				num = 2;
				break;
			}
			if (num == -1)
			{
				return false;
			}
			color = ItemSlot.LoadoutSlotColors[loadoutIndex, num];
			return true;
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x00514891 File Offset: 0x00512A91
		public static float ShiftHueByLoadout(float hue, int loadoutIndex)
		{
			return (hue + (float)loadoutIndex / 8f) % 1f;
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x005148A3 File Offset: 0x00512AA3
		public static Color GetLoadoutColor(int loadoutIndex)
		{
			return Main.hslToRgb(ItemSlot.ShiftHueByLoadout(0.41f, loadoutIndex), 0.7f, 0.5f, byte.MaxValue);
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x005148C4 File Offset: 0x00512AC4
		public static Item GetSharedLoadoutItem(int context, int slot, out int? sharedFromLoadout)
		{
			if (context != 12)
			{
				return Main.LocalPlayer.GetEffectiveArmor(slot, out sharedFromLoadout);
			}
			return Main.LocalPlayer.GetEffectiveDye(slot, out sharedFromLoadout);
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x005148E4 File Offset: 0x00512AE4
		public static float DrawItemIcon(Item item, int context, SpriteBatch spriteBatch, Vector2 screenPositionForItemCenter, float scale, float sizeLimit, Color environmentColor, float itemFade = 1f, bool flip = false)
		{
			Color secondColor = Color.White;
			Color secondColor2 = Color.White;
			int type = item.type;
			Main.instance.LoadItem(type);
			Texture2D value = TextureAssets.Item[type].Value;
			Rectangle rectangle = value.Frame(1, 1, 0, 0, 0, 0);
			DrawAnimation drawAnimation = Main.itemAnimations[type];
			if (drawAnimation != null)
			{
				int frameCounterOverride = -1;
				if (type == 5644 && context != 31 && !Main.LocalPlayer.AnyoneToSpectate())
				{
					frameCounterOverride = 0;
				}
				rectangle = drawAnimation.GetFrame(value, frameCounterOverride);
			}
			float num = 1f;
			if (context == 37)
			{
				secondColor = ItemSlot.OverdrawGlowColorMultiplier;
				secondColor2 = ItemSlot.OverdrawGlowColorMultiplier;
				environmentColor = Color.White;
				num = ItemSlot.OverdrawGlowSize;
			}
			Color newColor;
			float num2;
			ItemSlot.DrawItem_GetColorAndScale(item, scale, ref environmentColor, sizeLimit, ref rectangle, out newColor, out num2);
			SpriteEffects effects = SpriteEffects.None;
			if (flip)
			{
				effects = SpriteEffects.FlipHorizontally;
			}
			Vector2 origin = rectangle.Size() / 2f;
			Color value2 = item.GetAlpha(newColor).MultiplyRGBA(secondColor);
			spriteBatch.Draw(value, screenPositionForItemCenter, new Rectangle?(rectangle), value2 * itemFade, 0f, origin, num2 * num, effects, 0f);
			if (item.color != Color.Transparent)
			{
				Color newColor2 = environmentColor;
				if (context == 13)
				{
					newColor2.A = byte.MaxValue;
				}
				spriteBatch.Draw(value, screenPositionForItemCenter, new Rectangle?(rectangle), item.GetColor(newColor2).MultiplyRGBA(secondColor2) * itemFade, 0f, origin, num2 * num, effects, 0f);
			}
			if (item.glowMask != -1 && item.type != 3779 && item.type != 46 && item.type != 5462)
			{
				Rectangle rectangle2 = rectangle;
				Color color = Color.White;
				int type2 = item.type;
				if (type2 <= 5462)
				{
					if (type2 != 3858)
					{
						if (type2 != 5146)
						{
							if (type2 == 5462)
							{
								color = new Color(255, 140, 0, 5);
							}
						}
						else
						{
							color = new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB);
						}
					}
					else
					{
						color = new Color(255, 255, 255, 63) * 0.75f;
						rectangle2 = TextureAssets.GlowMask[233].Value.Frame(1, 3, 0, Main.LocalPlayer.miscCounter % 15 / 5, 0, 0);
						rectangle2.Height -= 2;
					}
				}
				else if (type2 <= 5671)
				{
					if (type2 != 5669)
					{
						if (type2 - 5670 <= 1)
						{
							color = Item.GetPhaseColor(item.shoot, false);
						}
					}
					else
					{
						float amount = Utils.WrappedLerp(0.5f, 1f, (float)(Main.LocalPlayer.miscCounter % 100) / 100f);
						color = Color.Lerp(color, new Color(180, 85, 30), amount);
						color.A = (byte)item.alpha;
					}
				}
				else if (type2 - 6148 <= 3 || type2 == 6174)
				{
					color = ItemSlot.GetTrustyPalGlowColor();
				}
				if (item.type == 5670 || item.type == 5671)
				{
					spriteBatch.Draw(TextureAssets.GlowMask[(int)item.glowMask].Value, screenPositionForItemCenter, new Rectangle?(rectangle2), color * itemFade, 0f, rectangle2.Size() / 2f, num2 * num, effects, 0f);
					color = Item.GetPhaseColor(item.shoot, true);
				}
				spriteBatch.Draw(TextureAssets.GlowMask[(int)item.glowMask].Value, screenPositionForItemCenter, new Rectangle?(rectangle2), color * itemFade, 0f, rectangle2.Size() / 2f, num2 * num, effects, 0f);
			}
			if (ItemID.Sets.TrapSigned[item.type])
			{
				Vector2 value3 = new Vector2(1f, -1f);
				Vector2 value4 = rectangle.Size() * 0.45f * value3 * num2 * num;
				spriteBatch.Draw(TextureAssets.Wire.Value, screenPositionForItemCenter + value4, new Rectangle?(new Rectangle(4, 58, 8, 8)), environmentColor * itemFade, 0f, new Vector2(4f), num2 * num, SpriteEffects.None, 0f);
			}
			if (ItemID.Sets.DrawUnsafeIndicator[item.type])
			{
				Vector2 value5 = new Vector2(1f, -1f);
				Vector2 value6 = (rectangle.Size() * 0.45f + new Vector2(-4f, -4f)) * value5 * num2 * num;
				Texture2D value7 = TextureAssets.Extra[258].Value;
				Rectangle rectangle3 = value7.Frame(1, 1, 0, 0, 0, 0);
				spriteBatch.Draw(value7, screenPositionForItemCenter + value6, new Rectangle?(rectangle3), environmentColor * itemFade, 0f, rectangle3.Size() / 2f, num2 * num, SpriteEffects.None, 0f);
			}
			if ((item.type == 5667 || item.type == 6174) && context == 13 && (Main.LocalPlayer.ownedProjectileCounts[1098] > 0 || Main.LocalPlayer.ownedProjectileCounts[1123] > 0))
			{
				Vector2 value8 = new Vector2(1f, -1f);
				TextureAssets.Extra[304].Value.Frame(1, 1, 0, 0, 0, 0);
				new Vector2(16f, 16f) * value8 * scale;
				Utils.DrawNotificationIcon(spriteBatch, screenPositionForItemCenter + new Vector2(14f, -8f) * scale, 0f, false, scale);
			}
			return num2;
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x00514ED8 File Offset: 0x005130D8
		public static Color GetTrustyPalGlowColor()
		{
			float num = Utils.WrappedLerp(0f, 1f, Main.GlobalTimeWrappedHourly / 3f % 1f);
			float scale = Utils.Remap(num, 0.2f, 1f, 0f, 1f, true);
			return Main.hslToRgb((0.04f + 0.07f * num) % 1f, 1f, 0.5f, 127) * 0.5f * scale;
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00514F58 File Offset: 0x00513158
		public static void DrawItem_GetColorAndScale(Item item, float scale, ref Color currentWhite, float sizeLimit, ref Rectangle frame, out Color itemLight, out float finalDrawScale)
		{
			itemLight = currentWhite;
			float num = 1f;
			ItemSlot.GetItemLight(ref itemLight, ref num, item, false, 1f);
			float num2 = 1f;
			if ((float)frame.Width > sizeLimit || (float)frame.Height > sizeLimit)
			{
				if (frame.Width > frame.Height)
				{
					num2 = sizeLimit / (float)frame.Width;
				}
				else
				{
					num2 = sizeLimit / (float)frame.Height;
				}
			}
			if (item.type == 5669 && sizeLimit == 20f)
			{
				num2 = 0.5f;
			}
			finalDrawScale = scale * num2 * num;
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00514FF0 File Offset: 0x005131F0
		public static int GetGamepadPointForSlot(Item[] inv, int context, int slot)
		{
			Player localPlayer = Main.LocalPlayer;
			int result = -1;
			switch (context)
			{
			case 0:
			case 1:
			case 2:
				result = slot;
				break;
			case 3:
			case 4:
			case 32:
				result = 400 + slot - ChestUI.StartingRowForDrawing * 10;
				break;
			case 5:
				result = 303;
				break;
			case 6:
				result = 300;
				break;
			case 7:
				result = (NewCraftingUI.Visible ? 20020 : 1500);
				break;
			case 8:
			case 9:
			case 10:
			case 11:
			{
				int num = slot;
				if (num % 10 == 9 && !localPlayer.CanDemonHeartAccessoryBeShown())
				{
					num--;
				}
				result = 100 + num;
				break;
			}
			case 12:
				if (inv == localPlayer.dye)
				{
					int num2 = slot;
					if (num2 % 10 == 9 && !localPlayer.CanDemonHeartAccessoryBeShown())
					{
						num2--;
					}
					result = 120 + num2;
				}
				break;
			case 15:
				result = 2700 + slot;
				break;
			case 16:
				result = 184;
				break;
			case 17:
				result = 183;
				break;
			case 18:
				result = 182;
				break;
			case 19:
				result = 180;
				break;
			case 20:
				result = 181;
				break;
			case 22:
				if (UILinkPointNavigator.Shortcuts.CRAFT_CurrentRecipeBig != -1)
				{
					result = 22000 + UILinkPointNavigator.Shortcuts.CRAFT_CurrentRecipeBig;
				}
				if (UILinkPointNavigator.Shortcuts.CRAFT_CurrentRecipeSmall != -1)
				{
					result = 1500 + UILinkPointNavigator.Shortcuts.CRAFT_CurrentRecipeSmall + 1;
				}
				break;
			case 23:
			case 24:
			case 39:
				result = 5100 + slot;
				break;
			case 25:
				result = 5109 + slot;
				break;
			case 26:
				result = 5000 + slot;
				break;
			case 27:
				result = 5002 + slot;
				break;
			case 29:
			case 34:
			case 41:
				result = 3000 + slot;
				if (UILinkPointNavigator.Shortcuts.ItemSlotShouldHighlightAsSelected)
				{
					result = UILinkPointNavigator.CurrentPoint;
				}
				break;
			case 30:
				result = 15000 + slot;
				break;
			case 33:
				if (inv == localPlayer.miscDyes)
				{
					result = 185 + slot;
				}
				break;
			case 35:
				if (UILinkPointNavigator.Shortcuts.CRAFT_CurrentRecipeSmall != -1)
				{
					result = 12000;
				}
				if (UILinkPointNavigator.Shortcuts.CRAFT_CurrentRecipeBig != -1)
				{
					result = 11100;
				}
				break;
			case 38:
				result = 5118;
				break;
			case 42:
				result = 20000;
				break;
			case 43:
				result = 20001 + UILinkPointNavigator.Shortcuts.NewCraftingUI_MaterialIndex;
				break;
			}
			return result;
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x0051526F File Offset: 0x0051346F
		public static void MouseHover(int context = 0)
		{
			ItemSlot.MouseHover(Main.HoverItem, context);
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x0051527C File Offset: 0x0051347C
		public static void MouseHover(Item item, int context = 0)
		{
			ItemSlot.singleSlotArray[0] = item;
			ItemSlot.MouseHover(ItemSlot.singleSlotArray, context, 0);
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00515294 File Offset: 0x00513494
		public static int GetBulkBuyAmount(Item item)
		{
			int num = 10;
			if (!item.buyOnce)
			{
				return num;
			}
			return Math.Min(num, item.stack);
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x005152BA File Offset: 0x005134BA
		public static bool CanBulkBuy(Item item)
		{
			return (item.isAShopItem || item.buyOnce) && ItemSlot.ShiftInUse;
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x005152D8 File Offset: 0x005134D8
		public static int GetBulkCraftAmount(Item item)
		{
			int num = item.maxStack / item.stack;
			if (num < 1)
			{
				num = 1;
			}
			return Math.Min(num, 10);
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00515304 File Offset: 0x00513504
		public static int EstimateDisplayStack(Item item)
		{
			int num = item.buyOnce ? 1 : item.stack;
			if (ItemSlot.CanBulkBuy(item))
			{
				int bulkBuyAmount = ItemSlot.GetBulkBuyAmount(item);
				return num * bulkBuyAmount;
			}
			if (Main.TryingToBulkCraft() && ((item.tooltipContext == 22 && item.tooltipSlot == 0) || item.tooltipContext == 42 || item.tooltipContext == 41))
			{
				return ItemSlot.GetBulkCraftAmount(item) * item.stack;
			}
			return num;
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00515374 File Offset: 0x00513574
		public static void MouseHover(Item[] inv, int context = 0, int slot = 0)
		{
			if (context == 6 && Main.hoverItemName == null)
			{
				Main.hoverItemName = Lang.inter[3].Value;
			}
			Item item = inv[slot];
			if (ItemSlot.canLoadoutShareAt[context] && item.IsAir)
			{
				int? num;
				item = ItemSlot.GetSharedLoadoutItem(context, slot, out num);
			}
			if (!item.IsAir)
			{
				ItemSlot._customCurrencyForSavings = item.shopSpecialCurrency;
				Main.hoverItemName = item.Name;
				if (item.stack > 1)
				{
					Main.hoverItemName = string.Concat(new object[]
					{
						Main.hoverItemName,
						" (",
						item.stack,
						")"
					});
				}
				Main.HoverItem = item.Clone();
				Main.HoverItem.tooltipContext = context;
				Main.HoverItem.tooltipSlot = slot;
				if (context == 8)
				{
					Main.HoverItem.wornArmor = true;
					return;
				}
				if (context == 11 || context == 9)
				{
					Main.HoverItem.social = true;
					return;
				}
				if (context == 15)
				{
					Main.HoverItem.buy = true;
					return;
				}
			}
			else
			{
				if (context == 10 || context == 11 || context == 24)
				{
					Main.hoverItemName = Lang.inter[9].Value;
				}
				if (context == 11)
				{
					Main.hoverItemName = Lang.inter[11].Value + " " + Main.hoverItemName;
				}
				if (context == 8 || context == 9 || context == 23 || context == 26)
				{
					if (slot == 0 || slot == 10 || context == 26)
					{
						Main.hoverItemName = Lang.inter[12].Value;
					}
					else if (slot == 1 || slot == 11)
					{
						Main.hoverItemName = Lang.inter[13].Value;
					}
					else if (slot == 2 || slot == 12)
					{
						Main.hoverItemName = Lang.inter[14].Value;
					}
					else if (slot >= 10)
					{
						Main.hoverItemName = Lang.inter[11].Value + " " + Main.hoverItemName;
					}
				}
				if (context == 12 || context == 25 || context == 27 || context == 33)
				{
					Main.hoverItemName = Lang.inter[57].Value;
				}
				if (context == 16)
				{
					Main.hoverItemName = Lang.inter[90].Value;
				}
				if (context == 17 || context == 39)
				{
					Main.hoverItemName = Lang.inter[91].Value;
				}
				if (context == 19)
				{
					Main.hoverItemName = Lang.inter[92].Value;
				}
				if (context == 18)
				{
					Main.hoverItemName = Lang.inter[93].Value;
				}
				if (context == 20)
				{
					Main.hoverItemName = Lang.inter[94].Value;
				}
				if (context == 38)
				{
					Main.hoverItemName = Language.GetTextValue("UI.DisplayDollWeapon");
				}
			}
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00515607 File Offset: 0x00513807
		public static void ResetInventoryStateCounters()
		{
			ItemSlot.dyeSwapCounter = 0;
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x0051560F File Offset: 0x0051380F
		public static void SwapEquip(ref Item inv, int context = 0)
		{
			ItemSlot.singleSlotArray[0] = inv;
			ItemSlot.SwapEquip(ItemSlot.singleSlotArray, context, 0);
			inv = ItemSlot.singleSlotArray[0];
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00515630 File Offset: 0x00513830
		public static bool CanSwapEquip(Item item)
		{
			return !item.IsAir && (item.dye > 0 || Main.projHook[item.shoot] || item.mountType != -1 || (item.buffType > 0 && (Main.lightPet[item.buffType] || Main.vanityPet[item.buffType])) || item.headSlot != -1 || item.bodySlot != -1 || item.legSlot != -1 || item.accessory);
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x005156B4 File Offset: 0x005138B4
		public static void SwapEquip(Item[] inv, int context, int slot)
		{
			Player player = Main.player[Main.myPlayer];
			if (inv[slot].IsAir)
			{
				return;
			}
			if (inv[slot].dye > 0)
			{
				bool flag;
				int toSlot;
				inv[slot] = ItemSlot.DyeSwap(inv[slot], out flag, out toSlot);
				if (flag)
				{
					Main.EquipPageSelected = 0;
					AchievementsHelper.HandleOnEquip(player, inv[slot], 12);
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.dye, 12, toSlot);
				}
			}
			else if (Main.projHook[inv[slot].shoot])
			{
				bool flag;
				inv[slot] = ItemSlot.EquipSwap(inv[slot], player.miscEquips, 4, out flag);
				if (flag)
				{
					Main.EquipPageSelected = 2;
					AchievementsHelper.HandleOnEquip(player, player.miscEquips[4], 16);
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.miscEquips, 16, 4);
				}
			}
			else if (inv[slot].mountType != -1 && !MountID.Sets.Cart[inv[slot].mountType])
			{
				bool flag;
				inv[slot] = ItemSlot.EquipSwap(inv[slot], player.miscEquips, 3, out flag);
				if (flag)
				{
					Main.EquipPageSelected = 2;
					AchievementsHelper.HandleOnEquip(player, inv[slot], 17);
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.miscEquips, 17, 3);
				}
			}
			else if (inv[slot].mountType != -1 && MountID.Sets.Cart[inv[slot].mountType])
			{
				bool flag;
				inv[slot] = ItemSlot.EquipSwap(inv[slot], player.miscEquips, 2, out flag);
				if (flag)
				{
					Main.EquipPageSelected = 2;
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.miscEquips, 18, 2);
				}
			}
			else if (inv[slot].buffType > 0 && Main.lightPet[inv[slot].buffType])
			{
				bool flag;
				inv[slot] = ItemSlot.EquipSwap(inv[slot], player.miscEquips, 1, out flag);
				if (flag)
				{
					Main.EquipPageSelected = 2;
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.miscEquips, 20, 1);
				}
			}
			else if (inv[slot].buffType > 0 && Main.vanityPet[inv[slot].buffType])
			{
				bool flag;
				inv[slot] = ItemSlot.EquipSwap(inv[slot], player.miscEquips, 0, out flag);
				if (flag)
				{
					Main.EquipPageSelected = 2;
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.miscEquips, 19, 0);
				}
			}
			else
			{
				int num = inv[slot].accessory ? (inv[slot].vanity ? 11 : 10) : (inv[slot].vanity ? 9 : 8);
				bool flag;
				int num2;
				inv[slot] = ItemSlot.ArmorSwap(inv[slot], out flag, out num2);
				if (flag)
				{
					Main.EquipPageSelected = 0;
					Item item = player.armor[num2];
					AchievementsHelper.HandleOnEquip(player, item, num);
					ItemSlot.DisplayTransfer_TwoWay(inv, context, slot, player.armor, num, num2);
				}
			}
			if (context == 3 && Main.netMode == 1)
			{
				NetMessage.SendData(32, -1, -1, null, player.chest, (float)slot, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00515958 File Offset: 0x00513B58
		public static void DisplayTransfer_GetItem(Item[] arrayFrom, int fromContext, int fromSlot)
		{
			Vector2 position = UILinkPointNavigator.GetPosition(ItemSlot.GetGamepadPointForSlot(arrayFrom, fromContext, fromSlot));
			foreach (PlayerGetItemLogger.GetItemLoggerEntry getItemLoggerEntry in Player.GetItemLogger.Entries)
			{
				Vector2 position2 = UILinkPointNavigator.GetPosition(ItemSlot.GetGamepadPointForSlot(getItemLoggerEntry.TargetArray, getItemLoggerEntry.TargetItemSlotContext, getItemLoggerEntry.TargetSlot));
				int timeToAnimate = ItemSlot.GetTimeToAnimate(position, position2);
				Item item = getItemLoggerEntry.TargetArray[getItemLoggerEntry.TargetSlot];
				bool flag = ItemSlot.TryDisplayTransfer(ref position, ref position2, item, getItemLoggerEntry.Stack, timeToAnimate);
				bool flag2 = item.stack == getItemLoggerEntry.Stack;
				if (flag && flag2)
				{
					ItemSlot.AddCooldown(getItemLoggerEntry.TargetItemSlotContext, getItemLoggerEntry.TargetSlot, timeToAnimate);
				}
			}
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00515A2C File Offset: 0x00513C2C
		private static int GetTimeToAnimate(Vector2 startPosition, Vector2 endPosition)
		{
			int num = 15;
			int num2 = (int)Vector2.Distance(startPosition, endPosition) / 20;
			if (num2 > 15)
			{
				num2 = 15;
			}
			return num + num2;
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00515A54 File Offset: 0x00513C54
		public static void DisplayTransfer_OneWay(Item[] arrayFrom, int fromContext, int fromSlot, Item[] arrayTo, int toContext, int toSlot, int stackSize = 1)
		{
			int gamepadPointForSlot = ItemSlot.GetGamepadPointForSlot(arrayFrom, fromContext, fromSlot);
			int gamepadPointForSlot2 = ItemSlot.GetGamepadPointForSlot(arrayTo, toContext, toSlot);
			Vector2 position = UILinkPointNavigator.GetPosition(gamepadPointForSlot);
			Vector2 position2 = UILinkPointNavigator.GetPosition(gamepadPointForSlot2);
			int timeToAnimate = ItemSlot.GetTimeToAnimate(position, position2);
			bool flag = ItemSlot.TryDisplayTransfer(ref position, ref position2, arrayTo[toSlot], stackSize, timeToAnimate);
			bool flag2 = arrayTo[toSlot].stack == stackSize;
			if (flag && flag2)
			{
				ItemSlot.AddCooldown(toContext, toSlot, timeToAnimate);
			}
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00515AB8 File Offset: 0x00513CB8
		public static void DisplayTransfer_TwoWay(Item[] arrayFrom, int fromContext, int fromSlot, Item toItem, int toContext)
		{
			int gamepadPointForSlot = ItemSlot.GetGamepadPointForSlot(arrayFrom, fromContext, fromSlot);
			int gamepadPointForSlot2 = ItemSlot.GetGamepadPointForSlot(ItemSlot._dirtyHack, toContext, 0);
			Vector2 position = UILinkPointNavigator.GetPosition(gamepadPointForSlot);
			Vector2 position2 = UILinkPointNavigator.GetPosition(gamepadPointForSlot2);
			int timeToAnimate = ItemSlot.GetTimeToAnimate(position, position2);
			if (ItemSlot.TryDisplayTransfer(ref position, ref position2, toItem, toItem.stack, timeToAnimate))
			{
				ItemSlot.AddCooldown(toContext, 0, timeToAnimate);
			}
			if (ItemSlot.TryDisplayTransfer(ref position2, ref position, arrayFrom[fromSlot], arrayFrom[fromSlot].stack, timeToAnimate))
			{
				ItemSlot.AddCooldown(fromContext, fromSlot, timeToAnimate);
			}
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00515B2C File Offset: 0x00513D2C
		public static void DisplayTransfer_TwoWay(Item[] arrayFrom, int fromContext, int fromSlot, Item[] arrayTo, int toContext, int toSlot)
		{
			int gamepadPointForSlot = ItemSlot.GetGamepadPointForSlot(arrayFrom, fromContext, fromSlot);
			int gamepadPointForSlot2 = ItemSlot.GetGamepadPointForSlot(arrayTo, toContext, toSlot);
			Vector2 position = UILinkPointNavigator.GetPosition(gamepadPointForSlot);
			Vector2 position2 = UILinkPointNavigator.GetPosition(gamepadPointForSlot2);
			int timeToAnimate = ItemSlot.GetTimeToAnimate(position, position2);
			if (ItemSlot.TryDisplayTransfer(ref position, ref position2, arrayTo[toSlot], arrayTo[toSlot].stack, timeToAnimate))
			{
				ItemSlot.AddCooldown(toContext, toSlot, timeToAnimate);
			}
			if (ItemSlot.TryDisplayTransfer(ref position2, ref position, arrayFrom[fromSlot], arrayFrom[fromSlot].stack, timeToAnimate))
			{
				ItemSlot.AddCooldown(fromContext, fromSlot, timeToAnimate);
			}
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00515BA4 File Offset: 0x00513DA4
		private static void AddCooldown(int context, int slot, int time)
		{
			ItemSlot._nextTickDrawAvailable[new ItemSlot.ItemDisplayKey
			{
				Slot = slot,
				Context = context
			}] = Main.EverLastingTicker + (ulong)((long)time);
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x001D13AB File Offset: 0x001CF5AB
		private static bool TryDisplayTransfer(ref Vector2 pointPositionFrom, ref Vector2 pointPositionTo, Item toItem, int stackSize, int animationTime)
		{
			return false;
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00515BDC File Offset: 0x00513DDC
		public static bool CanEquipBothAccessories(Item acc1, Item acc2, bool vanity)
		{
			if (acc1.type == acc2.type)
			{
				return false;
			}
			if (acc1.wingSlot > 0 && acc2.wingSlot > 0)
			{
				return vanity && (acc1.type == 3580 || acc2.type == 3580);
			}
			int num = ItemID.Sets.AccessoryIncompatibilityType[acc1.type];
			int num2 = ItemID.Sets.AccessoryIncompatibilityType[acc2.type];
			return num == -1 || num != num2;
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x00515C54 File Offset: 0x00513E54
		public static bool HasIncompatibleAccessory(Item newAcc, bool vanity, ArraySegment<Item> accessories, out int collisionSlot)
		{
			for (int i = 0; i < accessories.Count; i++)
			{
				if (!ItemSlot.CanEquipBothAccessories(accessories.Array[i + accessories.Offset], newAcc, vanity))
				{
					collisionSlot = i + accessories.Offset;
					return true;
				}
			}
			collisionSlot = -1;
			return false;
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x00515C9E File Offset: 0x00513E9E
		public static ArraySegment<Item> ArmorSlots(Player player)
		{
			return new ArraySegment<Item>(player.armor, 0, 3);
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00515CAD File Offset: 0x00513EAD
		public static ArraySegment<Item> AccSlots(Player player)
		{
			return new ArraySegment<Item>(player.armor, 3, 7);
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00515CBC File Offset: 0x00513EBC
		public static ArraySegment<Item> VanityArmorSlots(Player player)
		{
			return new ArraySegment<Item>(player.armor, 10, 3);
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00515CCC File Offset: 0x00513ECC
		public static ArraySegment<Item> VanityAccSlots(Player player)
		{
			return new ArraySegment<Item>(player.armor, 13, 7);
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00515CDC File Offset: 0x00513EDC
		public static bool HasSameItemInSlot(Item newItem, ArraySegment<Item> items)
		{
			if (newItem.IsAir)
			{
				return false;
			}
			int num = ItemID.Sets.AccessoryIncompatibilityType[newItem.type];
			for (int i = 0; i < items.Count; i++)
			{
				Item item = items.Array[i + items.Offset];
				if (item.type == newItem.type)
				{
					return true;
				}
				int num2 = ItemID.Sets.AccessoryIncompatibilityType[item.type];
				if (num != -1 && num == num2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00515D4C File Offset: 0x00513F4C
		public static bool CanEquipAccessoryInSlot(Item newAcc, bool vanity, ArraySegment<Item> accessories, int slot)
		{
			int num;
			return !ItemSlot.HasIncompatibleAccessory(newAcc, vanity, accessories, out num) || slot == num;
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00515D6C File Offset: 0x00513F6C
		private static Item DyeSwap(Item item, out bool success, out int targetSlot)
		{
			targetSlot = -1;
			success = false;
			if (item.dye <= 0)
			{
				return item;
			}
			Player player = Main.player[Main.myPlayer];
			while (!player.IsItemSlotUnlockedAndUsable(ItemSlot.dyeSwapCounter))
			{
				ItemSlot.dyeSwapCounter = (ItemSlot.dyeSwapCounter + 1) % 10;
			}
			for (int i = 0; i < 10; i++)
			{
				if (player.IsItemSlotUnlockedAndUsable(i) && player.dye[i].IsAir)
				{
					ItemSlot.dyeSwapCounter = i;
					break;
				}
			}
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			ItemSlot.SwapClearFavorite(ref item, ref player.dye[ItemSlot.dyeSwapCounter]);
			targetSlot = ItemSlot.dyeSwapCounter;
			ItemSlot.dyeSwapCounter = (ItemSlot.dyeSwapCounter + 1) % 10;
			success = true;
			return item;
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00515E28 File Offset: 0x00514028
		private static Item ArmorSwap(Item item, out bool success, out int targetSlot)
		{
			targetSlot = -1;
			success = false;
			if (item.stack < 1)
			{
				return item;
			}
			if (item.headSlot == -1 && item.bodySlot == -1 && item.legSlot == -1 && !item.accessory)
			{
				return item;
			}
			Player player = Main.player[Main.myPlayer];
			if (item.headSlot != -1 || item.bodySlot != -1 || item.legSlot != -1)
			{
				if (ItemSlot.HasSameItemInSlot(item, ItemSlot.ArmorSlots(player)) || ItemSlot.HasSameItemInSlot(item, ItemSlot.VanityArmorSlots(player)))
				{
					return item;
				}
			}
			else if (item.accessory && ItemSlot.HasSameItemInSlot(item, item.vanity ? ItemSlot.AccSlots(player) : ItemSlot.VanityAccSlots(player)))
			{
				return item;
			}
			int num = item.vanity ? 10 : 0;
			if (item.headSlot != -1)
			{
				targetSlot = num;
			}
			else if (item.bodySlot != -1)
			{
				targetSlot = num + 1;
			}
			else if (item.legSlot != -1)
			{
				targetSlot = num + 2;
			}
			else if (item.accessory)
			{
				ArraySegment<Item> accessories = new ArraySegment<Item>(player.armor, 3 + num, 7);
				if (ItemSlot.HasIncompatibleAccessory(item, item.vanity, accessories, out targetSlot))
				{
					if (!player.IsItemSlotUnlockedAndUsable(targetSlot))
					{
						return item;
					}
				}
				else
				{
					targetSlot = accessories.Offset;
					for (int i = 0; i < accessories.Count; i++)
					{
						int num2 = i + accessories.Offset;
						if (player.IsItemSlotUnlockedAndUsable(num2) && accessories.Array[num2].IsAir)
						{
							targetSlot = num2;
							break;
						}
					}
				}
			}
			if (targetSlot == -1)
			{
				return item;
			}
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			ItemSlot.SwapClearFavorite(ref item, ref player.armor[targetSlot]);
			success = true;
			return item;
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00515FC9 File Offset: 0x005141C9
		private static Item EquipSwap(Item item, Item[] inv, int slot, out bool success)
		{
			success = false;
			Player player = Main.player[Main.myPlayer];
			item.favorited = false;
			Item result = inv[slot].Clone();
			inv[slot] = item.Clone();
			SoundEngine.PlaySound(7, -1, -1, 1, 1f, 0f);
			success = true;
			return result;
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x0051600C File Offset: 0x0051420C
		public static void DrawMoney(SpriteBatch sb, string text, float shopx, float shopy, int[] coinsArray, bool horizontal = false, bool fromSavings = false)
		{
			Utils.DrawBorderStringFourWay(sb, FontAssets.MouseText.Value, text, shopx, shopy + 40f, Color.White * ((float)Main.mouseTextColor / 255f), Color.Black, Vector2.Zero, 1f);
			CoinSlot.CoinDrawState coinDrawState = default(CoinSlot.CoinDrawState);
			coinDrawState.coinAnimFrame = 0;
			coinDrawState.coinYOffset = 0f;
			coinDrawState.stackTextScale = 1f;
			if (horizontal)
			{
				for (int i = 0; i < 4; i++)
				{
					Main.instance.LoadItem(74 - i);
					if (i == 0)
					{
						int num = coinsArray[3 - i];
					}
					int num2 = coinsArray[3 - i];
					if (num2 > 999)
					{
						num2 = 999;
					}
					if (fromSavings)
					{
						CoinSlot.UpdateSavings(i, num2, out coinDrawState);
					}
					Vector2 vector = new Vector2(shopx + ChatManager.GetStringSize(FontAssets.MouseText.Value, text, Vector2.One, -1f).X + (float)(24 * i) + 45f, shopy + 50f);
					CoinSlot.DrawItemCoin(sb, vector + new Vector2(0f, -coinDrawState.coinYOffset), 74 - i, coinDrawState.coinAnimFrame, 1f, 1024f, Color.White, 1f);
					Utils.DrawBorderStringFourWay(sb, FontAssets.ItemStack.Value, num2.ToString(), vector.X - 11f, vector.Y + (float)FontAssets.ItemStack.Value.LineSpacing * 0.75f, Color.White, Color.Black, new Vector2(0f, (float)FontAssets.ItemStack.Value.LineSpacing), 0.75f * coinDrawState.stackTextScale);
				}
				return;
			}
			for (int j = 0; j < 4; j++)
			{
				Main.instance.LoadItem(74 - j);
				int num3 = (j == 0 && coinsArray[3 - j] > 99) ? -6 : 0;
				int num4 = coinsArray[3 - j];
				if (num4 > 999)
				{
					num4 = 999;
				}
				if (fromSavings)
				{
					CoinSlot.UpdateSavings(j, num4, out coinDrawState);
				}
				CoinSlot.DrawItemCoin(sb, new Vector2(shopx + 11f + (float)(24 * j), shopy + 75f - coinDrawState.coinYOffset), 74 - j, coinDrawState.coinAnimFrame, 1f, 1024f, Color.White, 1f);
				Utils.DrawBorderStringFourWay(sb, FontAssets.ItemStack.Value, num4.ToString(), shopx + (float)(24 * j) + (float)num3, shopy + 75f + (float)FontAssets.ItemStack.Value.LineSpacing * 0.75f, Color.White, Color.Black, new Vector2(0f, (float)FontAssets.ItemStack.Value.LineSpacing), 0.75f * coinDrawState.stackTextScale);
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x005162D8 File Offset: 0x005144D8
		public static void DrawSavings(SpriteBatch sb, float shopx, float shopy, bool horizontal = false)
		{
			Player player = Main.player[Main.myPlayer];
			if (ItemSlot._customCurrencyForSavings != -1)
			{
				CustomCurrencyManager.DrawSavings(sb, ItemSlot._customCurrencyForSavings, shopx, shopy, horizontal);
				return;
			}
			long num = Utils.CoinsCount(player.bank.item, new int[0]);
			long num2 = Utils.CoinsCount(player.bank2.item, new int[0]);
			long num3 = Utils.CoinsCount(player.bank3.item, new int[0]);
			long num4 = Utils.CoinsCount(player.bank4.item, new int[0]);
			long num5 = Utils.CoinsCombineStacks(new long[]
			{
				num,
				num2,
				num3,
				num4
			});
			if (num5 > 0L)
			{
				Texture2D texture;
				Rectangle r;
				Main.GetItemDrawFrame(4076, out texture, out r);
				Texture2D texture2;
				Rectangle r2;
				Main.GetItemDrawFrame(3813, out texture2, out r2);
				Texture2D texture2D;
				Rectangle rectangle;
				Main.GetItemDrawFrame(346, out texture2D, out rectangle);
				Texture2D texture2D2;
				Rectangle rectangle2;
				Main.GetItemDrawFrame(87, out texture2D2, out rectangle2);
				if (num4 > 0L)
				{
					sb.Draw(texture, Utils.CenteredRectangle(new Vector2(shopx + 70f, shopy + 45f), r.Size() * 0.65f), null, Color.White);
				}
				if (num3 > 0L)
				{
					sb.Draw(texture2, Utils.CenteredRectangle(new Vector2(shopx + 92f, shopy + 45f), r2.Size() * 0.65f), null, Color.White);
				}
				if (num2 > 0L)
				{
					sb.Draw(texture2D, Utils.CenteredRectangle(new Vector2(shopx + 80f, shopy + 50f), texture2D.Size() * 0.65f), null, Color.White);
				}
				if (num > 0L)
				{
					sb.Draw(texture2D2, Utils.CenteredRectangle(new Vector2(shopx + 70f, shopy + 60f), texture2D2.Size() * 0.65f), null, Color.White);
				}
				ItemSlot.DrawMoney(sb, Lang.inter[66].Value, shopx, shopy, Utils.CoinsSplit(num5), horizontal, true);
			}
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x005164F4 File Offset: 0x005146F4
		public static void GetItemLight(ref Color currentColor, Item item, bool outInTheWorld = false, float lightScalar = 1f)
		{
			float num = 1f;
			ItemSlot.GetItemLight(ref currentColor, ref num, item, outInTheWorld, lightScalar);
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00516514 File Offset: 0x00514714
		public static void GetItemLight(ref Color currentColor, int type, bool outInTheWorld = false, float lightScalar = 1f)
		{
			float num = 1f;
			ItemSlot.GetItemLight(ref currentColor, ref num, type, outInTheWorld, lightScalar);
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x00516533 File Offset: 0x00514733
		public static void GetItemLight(ref Color currentColor, ref float scale, Item item, bool outInTheWorld = false, float lightScalar = 1f)
		{
			ItemSlot.GetItemLight(ref currentColor, ref scale, item.type, outInTheWorld, lightScalar);
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00516548 File Offset: 0x00514748
		public static Color GetItemLight(ref Color currentColor, ref float scale, int type, bool outInTheWorld = false, float lightScalar = 1f)
		{
			if (type < 0 || type > (int)ItemID.Count)
			{
				return currentColor;
			}
			if (type == 662 || type == 663 || type == 5444 || type == 5450 || type == 5643)
			{
				currentColor.R = (byte)Main.DiscoR;
				currentColor.G = (byte)Main.DiscoG;
				currentColor.B = (byte)Main.DiscoB;
				currentColor.A = byte.MaxValue;
				currentColor *= lightScalar;
			}
			if (type == 5128)
			{
				currentColor.R = (byte)Main.DiscoR;
				currentColor.G = (byte)Main.DiscoG;
				currentColor.B = (byte)Main.DiscoB;
				currentColor.A = byte.MaxValue;
				currentColor *= lightScalar;
			}
			else if (ItemID.Sets.ItemIconPulse[type])
			{
				scale = Main.essScale;
				currentColor.R = (byte)((float)currentColor.R * scale);
				currentColor.G = (byte)((float)currentColor.G * scale);
				currentColor.B = (byte)((float)currentColor.B * scale);
				currentColor.A = (byte)((float)currentColor.A * scale);
				currentColor *= lightScalar;
			}
			else if (type == 58 || type == 184 || type == 4143)
			{
				scale = Main.essScale * 0.25f + 0.75f;
				currentColor.R = (byte)((float)currentColor.R * scale);
				currentColor.G = (byte)((float)currentColor.G * scale);
				currentColor.B = (byte)((float)currentColor.B * scale);
				currentColor.A = (byte)((float)currentColor.A * scale);
				currentColor *= lightScalar;
			}
			return currentColor;
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x00516710 File Offset: 0x00514910
		public static void DrawRadialCircular(SpriteBatch sb, Vector2 position, Player.SelectionRadial radial, Item[] items)
		{
			ItemSlot.CircularRadialOpacity = MathHelper.Clamp(ItemSlot.CircularRadialOpacity + ((PlayerInput.UsingGamepad && PlayerInput.Triggers.Current.RadialHotbar) ? 0.25f : -0.15f), 0f, 1f);
			if (ItemSlot.CircularRadialOpacity == 0f)
			{
				return;
			}
			Texture2D value = TextureAssets.HotbarRadial[2].Value;
			float scale = ItemSlot.CircularRadialOpacity * 0.9f;
			float num = ItemSlot.CircularRadialOpacity * 1f;
			float num2 = (float)Main.mouseTextColor / 255f;
			float num3 = 1f - (1f - num2) * (1f - num2);
			num3 *= 0.785f;
			Color value2 = Color.White * num3 * scale;
			value = TextureAssets.HotbarRadial[1].Value;
			float num4 = 6.2831855f / (float)radial.RadialCount;
			float num5 = -1.5707964f;
			for (int i = 0; i < radial.RadialCount; i++)
			{
				int num6 = radial.Bindings[i];
				Vector2 value3 = new Vector2(150f, 0f).RotatedBy((double)(num5 + num4 * (float)i), default(Vector2)) * num;
				float num7 = 0.85f;
				if (radial.SelectedBinding == i)
				{
					num7 = 1.7f;
				}
				sb.Draw(value, position + value3, null, value2 * num7, 0f, value.Size() / 2f, num * num7, SpriteEffects.None, 0f);
				if (num6 != -1)
				{
					float inventoryScale = Main.inventoryScale;
					Main.inventoryScale = num * num7;
					ItemSlot.Draw(sb, items, 14, num6, position + value3 + new Vector2(-26f * num * num7), Color.White);
					Main.inventoryScale = inventoryScale;
				}
			}
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x005168E8 File Offset: 0x00514AE8
		public static void DrawRadialQuicks(SpriteBatch sb, Vector2 position)
		{
			ItemSlot.QuicksRadialOpacity = MathHelper.Clamp(ItemSlot.QuicksRadialOpacity + ((PlayerInput.UsingGamepad && PlayerInput.Triggers.Current.RadialQuickbar) ? 0.25f : -0.15f), 0f, 1f);
			if (ItemSlot.QuicksRadialOpacity == 0f)
			{
				return;
			}
			Player player = Main.player[Main.myPlayer];
			Texture2D value = TextureAssets.HotbarRadial[2].Value;
			Texture2D value2 = TextureAssets.QuicksIcon.Value;
			float scale = ItemSlot.QuicksRadialOpacity * 0.9f;
			float num = ItemSlot.QuicksRadialOpacity * 1f;
			float num2 = (float)Main.mouseTextColor / 255f;
			float num3 = 1f - (1f - num2) * (1f - num2);
			num3 *= 0.785f;
			Color value3 = Color.White * num3 * scale;
			float num4 = 6.2831855f / (float)player.QuicksRadial.RadialCount;
			float num5 = -1.5707964f;
			Item item = player.QuickHeal_GetItemToUse();
			Item item2 = player.QuickMana_GetItemToUse();
			Item item3 = null;
			Item item4 = null;
			if (item == null)
			{
				item = new Item();
				item.SetDefaults(28, null);
			}
			if (item2 == null)
			{
				item2 = new Item();
				item2.SetDefaults(110, null);
			}
			if (item3 == null)
			{
				item3 = new Item();
				item3.SetDefaults(292, null);
			}
			if (item4 == null)
			{
				item4 = new Item();
				item4.SetDefaults(2428, null);
			}
			for (int i = 0; i < player.QuicksRadial.RadialCount; i++)
			{
				Item item5 = item4;
				if (i == 1)
				{
					item5 = item;
				}
				if (i == 2)
				{
					item5 = item3;
				}
				if (i == 3)
				{
					item5 = item2;
				}
				int num6 = player.QuicksRadial.Bindings[i];
				Vector2 value4 = new Vector2(120f, 0f).RotatedBy((double)(num5 + num4 * (float)i), default(Vector2)) * num;
				float num7 = 0.85f;
				if (player.QuicksRadial.SelectedBinding == i)
				{
					num7 = 1.7f;
				}
				sb.Draw(value, position + value4, null, value3 * num7, 0f, value.Size() / 2f, num * num7 * 1.3f, SpriteEffects.None, 0f);
				float inventoryScale = Main.inventoryScale;
				Main.inventoryScale = num * num7;
				ItemSlot.Draw(sb, ref item5, 14, position + value4 + new Vector2(-26f * num * num7), Color.White);
				Main.inventoryScale = inventoryScale;
				sb.Draw(value2, position + value4 + new Vector2(34f, 20f) * 0.85f * num * num7, null, value3 * num7, 0f, value.Size() / 2f, num * num7 * 1.3f, SpriteEffects.None, 0f);
			}
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x00516BE8 File Offset: 0x00514DE8
		public static void DrawRadialDpad(SpriteBatch sb, Vector2 position)
		{
			if (!PlayerInput.UsingGamepad || !PlayerInput.CurrentProfile.UsingDpadHotbar())
			{
				return;
			}
			Player player = Main.player[Main.myPlayer];
			if (player.chest != -1)
			{
				return;
			}
			Texture2D value = TextureAssets.HotbarRadial[0].Value;
			float num = (float)Main.mouseTextColor / 255f;
			float num2 = 1f - (1f - num) * (1f - num);
			num2 *= 0.785f;
			Color color = Color.White * num2;
			sb.Draw(value, position, null, color, 0f, value.Size() / 2f, Main.inventoryScale, SpriteEffects.None, 0f);
			for (int i = 0; i < 4; i++)
			{
				int num3 = player.DpadRadial.Bindings[i];
				if (num3 != -1)
				{
					ItemSlot.Draw(sb, player.inventory, 14, num3, position + new Vector2((float)(value.Width / 3), 0f).RotatedBy((double)(-1.5707964f + 1.5707964f * (float)i), default(Vector2)) + new Vector2(-26f * Main.inventoryScale), Color.White);
				}
			}
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x00516D22 File Offset: 0x00514F22
		public static string GetGamepadInstructions(int context = 0)
		{
			return ItemSlot.GetGamepadInstructions(ItemSlot.singleSlotArray, context, 0);
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00516D30 File Offset: 0x00514F30
		public static string GetGamepadInstructions(ref Item inv, int context = 0)
		{
			ItemSlot.singleSlotArray[0] = inv;
			string gamepadInstructions = ItemSlot.GetGamepadInstructions(ItemSlot.singleSlotArray, context, 0);
			inv = ItemSlot.singleSlotArray[0];
			return gamepadInstructions;
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x00516D50 File Offset: 0x00514F50
		public static bool CanExecuteCommand()
		{
			return PlayerInput.AllowExecutionOfGamepadInstructions;
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00516D58 File Offset: 0x00514F58
		public static string GetGamepadInstructions(Item[] inv, int context = 0, int slot = 0)
		{
			Player player = Main.player[Main.myPlayer];
			string text = "";
			if (inv == null || inv[slot] == null || Main.mouseItem == null)
			{
				return text;
			}
			if (context == 0 || context == 1 || context == 2)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
						if (inv[slot].type == Main.mouseItem.type && Main.mouseItem.stack < inv[slot].maxStack && inv[slot].maxStack > 1)
						{
							text += PlayerInput.BuildCommand(Lang.misc[55].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
							});
						}
					}
					else
					{
						if (context == 0 && player.chest == -1 && PlayerInput.AllowExecutionOfGamepadInstructions)
						{
							player.DpadRadial.ChangeBinding(slot);
						}
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
						if (inv[slot].maxStack > 1)
						{
							text += PlayerInput.BuildCommand(Lang.misc[55].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
							});
						}
					}
					if (ItemID.Sets.OpenableBag[inv[slot].type])
					{
						text += PlayerInput.BuildCommand(Language.GetTextValue("UI.ActionOpen"), new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							ItemSlot.TryOpenContainer(inv, context, slot, player);
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					else if (ItemID.Sets.HasItemSwap[inv[slot].type])
					{
						text += PlayerInput.BuildCommand(Language.GetTextValue("UI.ActionChangeType"), new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							ItemSlot.TryItemSwap(inv[slot]);
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					else if (inv[slot].stack == 1 && inv[slot].CanBeEquipped())
					{
						text += PlayerInput.BuildCommand(Lang.misc[67].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							ItemSlot.SwapEquip(inv, context, slot);
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					text += PlayerInput.BuildCommand(Lang.misc[83].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["SmartCursor"]
					});
					if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartCursor)
					{
						ItemSlot.ToggleFavorited(inv[slot]);
						PlayerInput.LockGamepadButtons("SmartCursor");
						PlayerInput.SettingsForUI.TryRevertingToMouseMode();
					}
				}
				else if (Main.mouseItem.type > 0)
				{
					text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
			}
			if (context == 3 || context == 4 || context == 32)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
						if (inv[slot].type == Main.mouseItem.type && Main.mouseItem.stack < inv[slot].maxStack && inv[slot].maxStack > 1)
						{
							text += PlayerInput.BuildCommand(Lang.misc[55].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
							});
						}
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
						if (inv[slot].maxStack > 1)
						{
							text += PlayerInput.BuildCommand(Lang.misc[55].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
							});
						}
					}
					if (inv[slot].stack == 1 && inv[slot].CanBeEquipped())
					{
						text += PlayerInput.BuildCommand(Lang.misc[67].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							ItemSlot.SwapEquip(inv, context, slot);
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					if (context == 32)
					{
						text += PlayerInput.BuildCommand(Lang.misc[83].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["SmartCursor"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartCursor)
						{
							ItemSlot.ToggleFavorited(inv[slot]);
							PlayerInput.LockGamepadButtons("SmartCursor");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
				}
				else if (Main.mouseItem.type > 0)
				{
					text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
			}
			if (context == 15)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						if (inv[slot].type == Main.mouseItem.type && Main.mouseItem.stack < inv[slot].maxStack && inv[slot].maxStack > 1)
						{
							text += PlayerInput.BuildCommand(Lang.misc[91].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
							});
						}
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[90].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"],
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
						});
					}
				}
				else if (Main.mouseItem.type > 0)
				{
					text += PlayerInput.BuildCommand(Lang.misc[92].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
			}
			if (context == 8 || context == 9 || context == 10 || context == 11 || context == 16 || context == 17 || context == 19 || context == 20)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						if (Main.mouseItem.stack == 1 && Main.mouseItem.CanBeEquipped())
						{
							text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
							});
						}
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
					if (context == 10)
					{
						bool flag = player.hideVisibleAccessory[slot];
						text += PlayerInput.BuildCommand(Lang.misc[flag ? 77 : 78].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							player.hideVisibleAccessory[slot] = !player.hideVisibleAccessory[slot];
							SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
							if (Main.netMode == 1)
							{
								NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
							}
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					if ((context == 16 || context == 17 || context == 18 || context == 19 || context == 20) && slot < 2)
					{
						bool flag2 = player.hideMisc[slot];
						text += PlayerInput.BuildCommand(Lang.misc[flag2 ? 77 : 78].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							if (slot == 0)
							{
								player.TogglePet();
							}
							if (slot == 1)
							{
								player.ToggleLight();
							}
							SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
							if (Main.netMode == 1)
							{
								NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
							}
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					if (ItemSlot.canLoadoutShareAt[context])
					{
						text += PlayerInput.BuildCommand(Language.GetTextValue("UI.LoadoutShare"), new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["SmartCursor"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartCursor)
						{
							ItemSlot.ToggleLoadoutShare(inv, context, slot);
							PlayerInput.LockGamepadButtons("SmartCursor");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
				}
				else
				{
					if (Main.mouseItem.type > 0 && Main.mouseItem.CanBeEquipped())
					{
						text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
					if (context == 10)
					{
						bool flag3 = player.hideVisibleAccessory[slot];
						text += PlayerInput.BuildCommand(Lang.misc[flag3 ? 77 : 78].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							player.hideVisibleAccessory[slot] = !player.hideVisibleAccessory[slot];
							SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
							if (Main.netMode == 1)
							{
								NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
							}
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
					if ((context == 16 || context == 17 || context == 18 || context == 19 || context == 20) && slot < 2)
					{
						bool flag4 = player.hideMisc[slot];
						text += PlayerInput.BuildCommand(Lang.misc[flag4 ? 77 : 78].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
						});
						if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
						{
							if (slot == 0)
							{
								player.TogglePet();
							}
							if (slot == 1)
							{
								player.ToggleLight();
							}
							Main.mouseLeftRelease = false;
							SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
							if (Main.netMode == 1)
							{
								NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
							}
							PlayerInput.LockGamepadButtons("Grapple");
							PlayerInput.SettingsForUI.TryRevertingToMouseMode();
						}
					}
				}
			}
			if (context == 12 || context == 25 || context == 27 || context == 33)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						if (Main.mouseItem.dye > 0)
						{
							text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
							});
						}
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
					if (context == 12 || context == 25 || context == 27 || context == 33)
					{
						int num = -1;
						if (inv == player.dye)
						{
							num = slot;
						}
						if (inv == player.miscDyes)
						{
							num = 10 + slot;
						}
						if (num != -1)
						{
							if (num < 10)
							{
								bool flag5 = player.hideVisibleAccessory[slot];
								text += PlayerInput.BuildCommand(Lang.misc[flag5 ? 77 : 78].Value, new List<string>[]
								{
									PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
								});
								if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
								{
									player.hideVisibleAccessory[slot] = !player.hideVisibleAccessory[slot];
									SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
									if (Main.netMode == 1)
									{
										NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
									}
									PlayerInput.LockGamepadButtons("Grapple");
									PlayerInput.SettingsForUI.TryRevertingToMouseMode();
								}
							}
							else
							{
								bool flag6 = player.hideMisc[slot];
								text += PlayerInput.BuildCommand(Lang.misc[flag6 ? 77 : 78].Value, new List<string>[]
								{
									PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
								});
								if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
								{
									player.hideMisc[slot] = !player.hideMisc[slot];
									SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
									if (Main.netMode == 1)
									{
										NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
									}
									PlayerInput.LockGamepadButtons("Grapple");
									PlayerInput.SettingsForUI.TryRevertingToMouseMode();
								}
							}
						}
					}
				}
				else if (Main.mouseItem.type > 0 && Main.mouseItem.dye > 0)
				{
					text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
				return text;
			}
			if (context == 18)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						if (Main.mouseItem.dye > 0)
						{
							text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
							});
						}
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
				}
				else if (Main.mouseItem.type > 0 && Main.mouseItem.dye > 0)
				{
					text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
				bool enabledSuperCart = player.enabledSuperCart;
				text += PlayerInput.BuildCommand(Language.GetTextValue((!enabledSuperCart) ? "UI.EnableSuperCart" : "UI.DisableSuperCart"), new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
				});
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
				{
					player.enabledSuperCart = !player.enabledSuperCart;
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					if (Main.netMode == 1)
					{
						NetMessage.SendData(4, -1, -1, null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
					}
					PlayerInput.LockGamepadButtons("Grapple");
					PlayerInput.SettingsForUI.TryRevertingToMouseMode();
				}
				return text;
			}
			if (context == 6)
			{
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						text += PlayerInput.BuildCommand(Lang.misc[74].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
				}
				else if (Main.mouseItem.type > 0)
				{
					text += PlayerInput.BuildCommand(Lang.misc[74].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
				return text;
			}
			if (context == 5 || context == 7)
			{
				bool flag7 = false;
				if (context == 5)
				{
					flag7 = (Main.mouseItem.CanHavePrefixes() || Main.mouseItem.type == 0);
				}
				if (context == 7)
				{
					flag7 = Main.mouseItem.material;
				}
				if (inv[slot].type > 0 && inv[slot].stack > 0)
				{
					if (Main.mouseItem.type > 0)
					{
						if (flag7)
						{
							text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
							{
								PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
							});
						}
					}
					else
					{
						text += PlayerInput.BuildCommand(Lang.misc[54].Value, new List<string>[]
						{
							PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
						});
					}
				}
				else if (Main.mouseItem.type > 0 && flag7)
				{
					text += PlayerInput.BuildCommand(Lang.misc[65].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"]
					});
				}
			}
			if (!Main.mouseItem.IsAir)
			{
				if (ItemSlot.canQuickDropAt[context])
				{
					text += PlayerInput.BuildCommand(Lang.inter[121].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["SmartSelect"]
					});
					if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartSelect)
					{
						player.DropSelectedItem();
						PlayerInput.LockGamepadButtons("SmartSelect");
						PlayerInput.SettingsForUI.TryRevertingToMouseMode();
					}
				}
				else if (player.ItemSpace(Main.mouseItem).CanTakeItemToPersonalInventory)
				{
					text += PlayerInput.BuildCommand(Lang.misc[76].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["SmartSelect"]
					});
					if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartSelect)
					{
						Main.mouseItem = player.GetItem(Main.mouseItem, GetItemSettings.ReturnItemShowAsNew);
						PlayerInput.LockGamepadButtons("SmartSelect");
						PlayerInput.SettingsForUI.TryRevertingToMouseMode();
					}
				}
			}
			else if (context == 22 || context == 42 || context == 43 || context == 41)
			{
				bool flag8 = Player.Settings.CraftingGridControl == Player.Settings.CraftingGridMode.Classic;
				text += PlayerInput.BuildCommand(Language.GetTextValue(CraftingUI.CraftingWindowTextKey), new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["SmartCursor"]
				});
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartCursor)
				{
					if (flag8)
					{
						NewCraftingUI.Close(true, true);
						if (UILinkPointNavigator.CurrentPage == 10)
						{
							UILinkPointNavigator.ChangePage(9);
						}
						else
						{
							UILinkPointNavigator.ChangePage(10);
						}
					}
					else
					{
						NewCraftingUI.ToggleInInventory(false);
					}
				}
				if (!Main.InGuideCraftMenu && Main.bannerUI.AnyAvailableBanners && context == 22)
				{
					text += PlayerInput.BuildCommand(Language.GetTextValue("UI.CyclePipsToBanners"), new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["SmartSelect"]
					});
					if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartSelect)
					{
						Main.TryChangePipsPage(Main.PipPage.Banners);
						UILinkPointNavigator.ChangePage(22);
						PlayerInput.LockGamepadButtons("SmartSelect");
					}
				}
			}
			else if (context == 35)
			{
				text += PlayerInput.BuildCommand(Language.GetTextValue("GameUI.BannersWindow"), new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["SmartCursor"]
				});
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartCursor)
				{
					if (UILinkPointNavigator.CurrentPage == 23)
					{
						UILinkPointNavigator.ChangePage(22);
					}
					else
					{
						UILinkPointNavigator.ChangePage(23);
					}
				}
				text += PlayerInput.BuildCommand(Language.GetTextValue("UI.CyclePipsToCrafting"), new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["SmartSelect"]
				});
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartSelect)
				{
					Main.TryChangePipsPage(Main.PipPage.Recipes);
					UILinkPointNavigator.ChangePage(9);
					PlayerInput.LockGamepadButtons("SmartSelect");
				}
			}
			else
			{
				ItemSlot.ShiftForcedOn = true;
				ItemSlot.AlternateClickAction? alternateClickAction = ItemSlot.GetAlternateClickAction(inv, context, slot);
				if (alternateClickAction != null)
				{
					text += PlayerInput.BuildCommand(alternateClickAction.Value.gamepadHintText.Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["SmartSelect"]
					});
					if (ItemSlot.CanDoSimulatedClickAction() && ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.SmartSelect)
					{
						bool mouseLeft = Main.mouseLeft;
						int cursorOverride = Main.cursorOverride;
						Main.mouseLeft = true;
						Main.cursorOverride = alternateClickAction.Value.cursorOverride;
						ItemSlot.LeftClick(inv, context, slot);
						Main.cursorOverride = cursorOverride;
						Main.mouseLeft = mouseLeft;
						PlayerInput.LockGamepadButtons("SmartSelect");
						PlayerInput.SettingsForUI.TryRevertingToMouseMode();
					}
				}
				ItemSlot.ShiftForcedOn = false;
			}
			if (!ItemSlot.TryEnteringFastUseMode(inv, context, slot, player, ref text))
			{
				ItemSlot.TryEnteringBuildingMode(inv, context, slot, player, ref text);
			}
			return text;
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x00518497 File Offset: 0x00516697
		private static bool CanDoSimulatedClickAction()
		{
			return !PlayerInput.SteamDeckIsUsed || UILinkPointNavigator.InUse;
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x005184A8 File Offset: 0x005166A8
		private static bool TryEnteringFastUseMode(Item[] inv, int context, int slot, Player player, ref string s)
		{
			int num = 0;
			if (Main.mouseItem.CanBeQuickUsed)
			{
				num = 1;
			}
			if (num == 0 && Main.mouseItem.stack <= 0 && context == 0 && inv[slot].CanBeQuickUsed)
			{
				num = 2;
			}
			if (num > 0)
			{
				s += PlayerInput.BuildCommand(Language.GetTextValue("UI.QuickUseItem"), new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["QuickMount"]
				});
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.QuickMount)
				{
					if (num == 1)
					{
						PlayerInput.TryEnteringFastUseModeForMouseItem();
					}
					else if (num == 2)
					{
						PlayerInput.TryEnteringFastUseModeForInventorySlot(slot);
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x00518550 File Offset: 0x00516750
		private static bool TryEnteringBuildingMode(Item[] inv, int context, int slot, Player player, ref string s)
		{
			int num = 0;
			if (ItemSlot.IsABuildingItem(Main.mouseItem))
			{
				num = 1;
			}
			if (num == 0 && Main.mouseItem.stack <= 0 && context == 0 && ItemSlot.IsABuildingItem(inv[slot]))
			{
				num = 2;
			}
			if (num > 0)
			{
				Item item = Main.mouseItem;
				if (num == 1)
				{
					item = Main.mouseItem;
				}
				if (num == 2)
				{
					item = inv[slot];
				}
				if (item.damage > 0 && item.ammo == 0)
				{
					s += PlayerInput.BuildCommand(Lang.misc[60].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["QuickMount"]
					});
				}
				else if (item.createTile >= 0 || item.createWall > 0)
				{
					s += PlayerInput.BuildCommand(Lang.misc[61].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["QuickMount"]
					});
				}
				else
				{
					s += PlayerInput.BuildCommand(Lang.misc[63].Value, new List<string>[]
					{
						PlayerInput.ProfileGamepadUI.KeyStatus["QuickMount"]
					});
				}
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.QuickMount)
				{
					PlayerInput.EnterBuildingMode();
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x005186A4 File Offset: 0x005168A4
		public static string GetQuickCraftGamepadInstructions(Recipe recipe)
		{
			Player localPlayer = Main.LocalPlayer;
			if (!Main.mouseItem.IsAir || !localPlayer.ItemSpace(recipe.createItem).CanTakeItemToPersonalInventory || localPlayer.HasLockedInventory())
			{
				return null;
			}
			if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.Current.Grapple && (Main.stackSplit <= 1 || PlayerInput.Triggers.JustPressed.Grapple))
			{
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
				{
					UILinksInitializer.SomeVarsForUILinkers.SequencedCraftingCurrent = Main.recipe[Main.availableRecipe[Main.focusRecipe]];
				}
				ItemSlot.RefreshStackSplitCooldown();
				Main.quickCraftStackSplit = true;
				if (UILinksInitializer.SomeVarsForUILinkers.SequencedCraftingCurrent == Main.recipe[Main.availableRecipe[Main.focusRecipe]])
				{
					CraftingRequests.CraftItem(recipe, 1, true);
				}
			}
			return PlayerInput.BuildCommand(Lang.misc[71].Value, new List<string>[]
			{
				PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
			});
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x005187A0 File Offset: 0x005169A0
		public static string GetCraftSlotGamepadInstructions()
		{
			if (Main.InGuideCraftMenu)
			{
				return "";
			}
			string text = "";
			Player localPlayer = Main.LocalPlayer;
			Recipe recipe = Main.recipe[Main.availableRecipe[Main.focusRecipe]];
			string quickCraftGamepadInstructions = ItemSlot.GetQuickCraftGamepadInstructions(recipe);
			if (quickCraftGamepadInstructions == null && Main.mouseItem.stack == 1 && Main.mouseItem.CanBeEquipped())
			{
				text += PlayerInput.BuildCommand(Lang.misc[67].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["Grapple"]
				});
				if (ItemSlot.CanExecuteCommand() && PlayerInput.Triggers.JustPressed.Grapple)
				{
					ItemSlot.SwapEquip(ref Main.mouseItem, 0);
					if (Main.player[Main.myPlayer].ItemSpace(Main.mouseItem).CanTakeItemToPersonalInventory)
					{
						Main.mouseItem = localPlayer.GetItem(Main.mouseItem, GetItemSettings.QuickTransferFromSlot);
					}
					PlayerInput.LockGamepadButtons("Grapple");
					PlayerInput.SettingsForUI.TryRevertingToMouseMode();
				}
			}
			if (Main.mouseItem.IsAir || (Main.mouseItem.CanHavePrefixes() && Item.CanStack(Main.mouseItem, recipe.createItem) && Main.mouseItem.stack + recipe.createItem.stack <= Main.mouseItem.maxStack))
			{
				text += PlayerInput.BuildCommand(Lang.misc[72].Value, new List<string>[]
				{
					PlayerInput.ProfileGamepadUI.KeyStatus["MouseLeft"],
					PlayerInput.ProfileGamepadUI.KeyStatus["MouseRight"]
				});
			}
			if (quickCraftGamepadInstructions != null)
			{
				text += quickCraftGamepadInstructions;
			}
			return text;
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00518949 File Offset: 0x00516B49
		public static bool IsABuildingItem(Item item)
		{
			return item.type > 0 && item.stack > 0 && item.useStyle != 0 && item.useTime > 0;
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00518970 File Offset: 0x00516B70
		public static void SelectEquipPage(Item item)
		{
			Main.EquipPage = -1;
			if (item.IsAir)
			{
				return;
			}
			if (Main.projHook[item.shoot])
			{
				Main.EquipPage = 2;
				return;
			}
			if (item.mountType != -1)
			{
				Main.EquipPage = 2;
				return;
			}
			if (item.buffType > 0 && Main.vanityPet[item.buffType])
			{
				Main.EquipPage = 2;
				return;
			}
			if (item.buffType > 0 && Main.lightPet[item.buffType])
			{
				Main.EquipPage = 2;
				return;
			}
			if (item.dye > 0 && Main.EquipPageSelected == 1)
			{
				Main.EquipPage = 0;
				return;
			}
			if (item.legSlot != -1 || item.headSlot != -1 || item.bodySlot != -1 || item.accessory)
			{
				Main.EquipPage = 0;
			}
		}

		// Token: 0x0400178F RID: 6031
		private static Dictionary<ItemSlot.ItemDisplayKey, ulong> _nextTickDrawAvailable = new Dictionary<ItemSlot.ItemDisplayKey, ulong>();

		// Token: 0x04001790 RID: 6032
		public static bool DrawGoldBGForCraftingMaterial = false;

		// Token: 0x04001791 RID: 6033
		public static bool DrawSelectionHighlightForGridSlot = false;

		// Token: 0x04001792 RID: 6034
		public static bool DrawNewAndShinyHighlightOverride = false;

		// Token: 0x04001793 RID: 6035
		public static bool ShiftForcedOn;

		// Token: 0x04001795 RID: 6037
		private static Item[] singleSlotArray = new Item[1];

		// Token: 0x04001796 RID: 6038
		private static bool[] canFavoriteAt = new bool[ItemSlot.Context.Count];

		// Token: 0x04001797 RID: 6039
		private static bool[] retainFavoriteOnMoveAt = new bool[ItemSlot.Context.Count];

		// Token: 0x04001798 RID: 6040
		public static bool[] canLoadoutShareAt = new bool[ItemSlot.Context.Count];

		// Token: 0x04001799 RID: 6041
		private static bool[] canShareAt = new bool[ItemSlot.Context.Count];

		// Token: 0x0400179A RID: 6042
		private static bool[] canQuickDropAt = new bool[ItemSlot.Context.Count];

		// Token: 0x0400179B RID: 6043
		private static bool[] canItemSwapAt = new bool[ItemSlot.Context.Count];

		// Token: 0x0400179C RID: 6044
		private static bool[] hideNewAndShinyHighlightAt = new bool[ItemSlot.Context.Count];

		// Token: 0x0400179D RID: 6045
		private static float[] inventoryGlowHue = new float[58];

		// Token: 0x0400179E RID: 6046
		private static int[] inventoryGlowTime = new int[58];

		// Token: 0x0400179F RID: 6047
		private static float[] inventoryGlowHueChest = new float[58];

		// Token: 0x040017A0 RID: 6048
		private static int[] inventoryGlowTimeChest = new int[58];

		// Token: 0x040017A1 RID: 6049
		private static ItemSlot.PulseEffect[] playerSlotPulseEffects = new ItemSlot.PulseEffect[PlayerItemSlotID.Count];

		// Token: 0x040017A2 RID: 6050
		private static int _customCurrencyForSavings = -1;

		// Token: 0x040017A3 RID: 6051
		public static bool forceClearGlowsOnChest = false;

		// Token: 0x040017A4 RID: 6052
		private static double _lastTimeForVisualEffectsThatLoadoutWasChanged;

		// Token: 0x040017A5 RID: 6053
		private static Color[,] LoadoutSlotColors;

		// Token: 0x040017A6 RID: 6054
		public static float OverdrawGlowSize;

		// Token: 0x040017A7 RID: 6055
		public static Color OverdrawGlowColorMultiplier;

		// Token: 0x040017A8 RID: 6056
		private static int dyeSwapCounter;

		// Token: 0x040017A9 RID: 6057
		private static Item[] _dirtyHack;

		// Token: 0x040017AA RID: 6058
		public static float CircularRadialOpacity;

		// Token: 0x040017AB RID: 6059
		public static float QuicksRadialOpacity;

		// Token: 0x020001EB RID: 491
		public class Options
		{
			// Token: 0x040017AC RID: 6060
			public static bool DisableLeftShiftTrashCan = true;

			// Token: 0x040017AD RID: 6061
			public static bool DisableQuickTrash = false;

			// Token: 0x040017AE RID: 6062
			public static bool HighlightNewItems = true;
		}

		// Token: 0x020001EC RID: 492
		public class Context
		{
			// Token: 0x040017AF RID: 6063
			public const int InventoryItem = 0;

			// Token: 0x040017B0 RID: 6064
			public const int InventoryCoin = 1;

			// Token: 0x040017B1 RID: 6065
			public const int InventoryAmmo = 2;

			// Token: 0x040017B2 RID: 6066
			public const int ChestItem = 3;

			// Token: 0x040017B3 RID: 6067
			public const int BankItem = 4;

			// Token: 0x040017B4 RID: 6068
			public const int PrefixItem = 5;

			// Token: 0x040017B5 RID: 6069
			public const int TrashItem = 6;

			// Token: 0x040017B6 RID: 6070
			public const int GuideItem = 7;

			// Token: 0x040017B7 RID: 6071
			public const int EquipArmor = 8;

			// Token: 0x040017B8 RID: 6072
			public const int EquipArmorVanity = 9;

			// Token: 0x040017B9 RID: 6073
			public const int EquipAccessory = 10;

			// Token: 0x040017BA RID: 6074
			public const int EquipAccessoryVanity = 11;

			// Token: 0x040017BB RID: 6075
			public const int EquipDye = 12;

			// Token: 0x040017BC RID: 6076
			public const int HotbarItem = 13;

			// Token: 0x040017BD RID: 6077
			public const int ChatItem = 14;

			// Token: 0x040017BE RID: 6078
			public const int ShopItem = 15;

			// Token: 0x040017BF RID: 6079
			public const int EquipGrapple = 16;

			// Token: 0x040017C0 RID: 6080
			public const int EquipMount = 17;

			// Token: 0x040017C1 RID: 6081
			public const int EquipMinecart = 18;

			// Token: 0x040017C2 RID: 6082
			public const int EquipPet = 19;

			// Token: 0x040017C3 RID: 6083
			public const int EquipLight = 20;

			// Token: 0x040017C4 RID: 6084
			public const int MouseItem = 21;

			// Token: 0x040017C5 RID: 6085
			public const int CraftingMaterial = 22;

			// Token: 0x040017C6 RID: 6086
			public const int DisplayDollArmor = 23;

			// Token: 0x040017C7 RID: 6087
			public const int DisplayDollAccessory = 24;

			// Token: 0x040017C8 RID: 6088
			public const int DisplayDollDye = 25;

			// Token: 0x040017C9 RID: 6089
			public const int HatRackHat = 26;

			// Token: 0x040017CA RID: 6090
			public const int HatRackDye = 27;

			// Token: 0x040017CB RID: 6091
			public const int GoldDebug = 28;

			// Token: 0x040017CC RID: 6092
			public const int CreativeInfinite = 29;

			// Token: 0x040017CD RID: 6093
			public const int CreativeSacrifice = 30;

			// Token: 0x040017CE RID: 6094
			public const int InWorld = 31;

			// Token: 0x040017CF RID: 6095
			public const int VoidItem = 32;

			// Token: 0x040017D0 RID: 6096
			public const int EquipMiscDye = 33;

			// Token: 0x040017D1 RID: 6097
			public const int CreativeInfiniteLocked = 34;

			// Token: 0x040017D2 RID: 6098
			public const int BannerClaiming = 35;

			// Token: 0x040017D3 RID: 6099
			public const int HotbarItemSmartSelected = 36;

			// Token: 0x040017D4 RID: 6100
			public const int OverdrawGlow = 37;

			// Token: 0x040017D5 RID: 6101
			public const int DisplayDollWeapon = 38;

			// Token: 0x040017D6 RID: 6102
			public const int DisplayDollMount = 39;

			// Token: 0x040017D7 RID: 6103
			public const int InWorldDisplay = 40;

			// Token: 0x040017D8 RID: 6104
			public const int NewCraftingUIRecipe = 41;

			// Token: 0x040017D9 RID: 6105
			public const int NewCraftingUICraftSlot = 42;

			// Token: 0x040017DA RID: 6106
			public const int NewCraftingUIMaterial = 43;

			// Token: 0x040017DB RID: 6107
			public static readonly int Count = 44;
		}

		// Token: 0x020001ED RID: 493
		public struct ItemDisplayKey
		{
			// Token: 0x06001CE0 RID: 7392 RVA: 0x00518A4B File Offset: 0x00516C4B
			public bool Equals(ItemSlot.ItemDisplayKey other)
			{
				return this.Context == other.Context && this.Slot == other.Slot;
			}

			// Token: 0x06001CE1 RID: 7393 RVA: 0x00518A6B File Offset: 0x00516C6B
			public override bool Equals(object obj)
			{
				return obj is ItemSlot.ItemDisplayKey && this.Equals((ItemSlot.ItemDisplayKey)obj);
			}

			// Token: 0x06001CE2 RID: 7394 RVA: 0x00518A83 File Offset: 0x00516C83
			public override int GetHashCode()
			{
				return this.Context * 397 ^ this.Slot;
			}

			// Token: 0x06001CE3 RID: 7395 RVA: 0x00518A98 File Offset: 0x00516C98
			public static bool operator ==(ItemSlot.ItemDisplayKey left, ItemSlot.ItemDisplayKey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06001CE4 RID: 7396 RVA: 0x00518AA2 File Offset: 0x00516CA2
			public static bool operator !=(ItemSlot.ItemDisplayKey left, ItemSlot.ItemDisplayKey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040017DC RID: 6108
			public int Context;

			// Token: 0x040017DD RID: 6109
			public int Slot;
		}

		// Token: 0x020001EE RID: 494
		public struct AlternateClickAction
		{
			// Token: 0x06001CE5 RID: 7397 RVA: 0x00518AAF File Offset: 0x00516CAF
			public AlternateClickAction(int cursorOverride, LocalizedText gamepadHintText)
			{
				this.cursorOverride = cursorOverride;
				this.gamepadHintText = gamepadHintText;
			}

			// Token: 0x06001CE6 RID: 7398 RVA: 0x00518AC0 File Offset: 0x00516CC0
			public static ItemSlot.AlternateClickAction? GetSellOrTrash(Item item)
			{
				if (Main.npcShop <= 0)
				{
					return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.Trash);
				}
				if (item.type >= 71 && item.type <= 74)
				{
					return null;
				}
				return new ItemSlot.AlternateClickAction?(ItemSlot.AlternateClickAction.Sell);
			}

			// Token: 0x040017DE RID: 6110
			public readonly int cursorOverride;

			// Token: 0x040017DF RID: 6111
			public readonly LocalizedText gamepadHintText;

			// Token: 0x040017E0 RID: 6112
			public static ItemSlot.AlternateClickAction Trash = new ItemSlot.AlternateClickAction(6, Lang.misc[74]);

			// Token: 0x040017E1 RID: 6113
			public static ItemSlot.AlternateClickAction TransferToBackpack = new ItemSlot.AlternateClickAction(7, Lang.misc[76]);

			// Token: 0x040017E2 RID: 6114
			public static ItemSlot.AlternateClickAction Unequip = new ItemSlot.AlternateClickAction(7, Lang.misc[68]);

			// Token: 0x040017E3 RID: 6115
			public static ItemSlot.AlternateClickAction TransferFromChest = new ItemSlot.AlternateClickAction(8, Lang.misc[76]);

			// Token: 0x040017E4 RID: 6116
			public static ItemSlot.AlternateClickAction TransferToChest = new ItemSlot.AlternateClickAction(9, Lang.misc[76]);

			// Token: 0x040017E5 RID: 6117
			public static ItemSlot.AlternateClickAction Sell = new ItemSlot.AlternateClickAction(10, Lang.misc[75]);
		}

		// Token: 0x020001EF RID: 495
		public struct ItemTransferInfo
		{
			// Token: 0x06001CE8 RID: 7400 RVA: 0x00518B89 File Offset: 0x00516D89
			public ItemTransferInfo(Item itemAfter, int fromContext, int toContext, int transferAmount = 0)
			{
				this.ItemType = itemAfter.type;
				this.TransferAmount = itemAfter.stack;
				if (transferAmount != 0)
				{
					this.TransferAmount = transferAmount;
				}
				this.FromContenxt = fromContext;
				this.ToContext = toContext;
			}

			// Token: 0x040017E6 RID: 6118
			public int ItemType;

			// Token: 0x040017E7 RID: 6119
			public int TransferAmount;

			// Token: 0x040017E8 RID: 6120
			public int FromContenxt;

			// Token: 0x040017E9 RID: 6121
			public int ToContext;
		}

		// Token: 0x020001F0 RID: 496
		// (Invoke) Token: 0x06001CEA RID: 7402
		public delegate void ItemTransferEvent(ItemSlot.ItemTransferInfo info);

		// Token: 0x020001F1 RID: 497
		public struct PulseEffect
		{
			// Token: 0x06001CED RID: 7405 RVA: 0x00518BBD File Offset: 0x00516DBD
			public PulseEffect(PlayerItemSlotID.SlotReference slotRef, Color color)
			{
				this.color = color;
				this.slotRef = slotRef;
				this.itemInSlot = slotRef.Item;
				this.time = 0;
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x06001CEE RID: 7406 RVA: 0x00518BE1 File Offset: 0x00516DE1
			public bool IsActive
			{
				get
				{
					return this.itemInSlot != null;
				}
			}

			// Token: 0x040017EA RID: 6122
			public static readonly int EffectDuration = 40;

			// Token: 0x040017EB RID: 6123
			public static readonly int NumPulses = 2;

			// Token: 0x040017EC RID: 6124
			public readonly Color color;

			// Token: 0x040017ED RID: 6125
			public readonly PlayerItemSlotID.SlotReference slotRef;

			// Token: 0x040017EE RID: 6126
			public readonly Item itemInSlot;

			// Token: 0x040017EF RID: 6127
			public int time;
		}

		// Token: 0x020001F2 RID: 498
		// (Invoke) Token: 0x06001CF1 RID: 7409
		public delegate void ItemPickupAction<TItemInfo>(TItemInfo info, int stackToGet);
	}
}
