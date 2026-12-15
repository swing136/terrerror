using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.GameContent.NetModules;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.Net;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.Creative
{
	// Token: 0x02000915 RID: 2325
	public class CreativeUI
	{
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06004809 RID: 18441 RVA: 0x0069E9EE File Offset: 0x0069CBEE
		// (set) Token: 0x0600480A RID: 18442 RVA: 0x0069E9F6 File Offset: 0x0069CBF6
		public bool Enabled { get; private set; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600480B RID: 18443 RVA: 0x0069E9FF File Offset: 0x0069CBFF
		public bool Blocked
		{
			get
			{
				return Main.LocalPlayer.talkNPC != -1 || (!NewCraftingUI.Visible && (Main.LocalPlayer.chest != -1 || Main.LocalPlayer.tileEntityAnchor.IsInValidUseTileEntity()));
			}
		}

		// Token: 0x0600480C RID: 18444 RVA: 0x0069EA38 File Offset: 0x0069CC38
		public CreativeUI()
		{
			for (int i = 0; i < this._itemSlotsForUI.Length; i++)
			{
				this._itemSlotsForUI[i] = new Item();
			}
		}

		// Token: 0x0600480D RID: 18445 RVA: 0x0069EA84 File Offset: 0x0069CC84
		public void Initialize()
		{
			this._buttonTexture = Main.Assets.Request<Texture2D>("Images/UI/Creative/Journey_Toggle", 1);
			this._buttonBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/Creative/Journey_Toggle_MouseOver", 1);
			this._uiState = new UICreativePowersMenu();
			this._powersUI.SetState(this._uiState);
			this._initialized = true;
		}

		// Token: 0x0600480E RID: 18446 RVA: 0x0069EAE0 File Offset: 0x0069CCE0
		public void Update(GameTime gameTime)
		{
			if (!this.Enabled)
			{
				return;
			}
			if (!Main.playerInventory)
			{
				return;
			}
			this._powersUI.Update(gameTime);
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x0069EB00 File Offset: 0x0069CD00
		public void Draw(SpriteBatch spriteBatch)
		{
			if (!this._initialized)
			{
				this.Initialize();
			}
			if (Main.LocalPlayer.difficulty != 3)
			{
				this.Enabled = false;
				return;
			}
			if (this.Blocked)
			{
				return;
			}
			Vector2 location = new Vector2(28f, 267f);
			Vector2 value = new Vector2(353f, 258f);
			new Vector2(40f, 267f);
			value + new Vector2(50f, 50f);
			if (Main.screenHeight < 650 && this.Enabled)
			{
				location.X += 52f * Main.inventoryScale;
			}
			this.DrawToggleButton(spriteBatch, location);
			if (!this.Enabled)
			{
				return;
			}
			this._powersUI.Draw(spriteBatch, Main.gameTimeCache);
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x0069EBCA File Offset: 0x0069CDCA
		public UIElement ProvideItemSlotElement(int itemSlotContext)
		{
			if (itemSlotContext != 0)
			{
				return null;
			}
			return new UIItemSlot(this._itemSlotsForUI, itemSlotContext, 30);
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x0069EBDF File Offset: 0x0069CDDF
		public Item GetItemByIndex(int itemSlotContext)
		{
			if (itemSlotContext != 0)
			{
				return null;
			}
			return this._itemSlotsForUI[itemSlotContext];
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x0069EBEE File Offset: 0x0069CDEE
		public void SetItembyIndex(Item item, int itemSlotContext)
		{
			if (itemSlotContext == 0)
			{
				this._itemSlotsForUI[itemSlotContext] = item;
			}
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x0069EBFC File Offset: 0x0069CDFC
		private void DrawToggleButton(SpriteBatch spritebatch, Vector2 location)
		{
			Vector2 vector = this._buttonTexture.Size();
			Rectangle hitbox = Utils.CenteredRectangle(location + vector / 2f, vector);
			UILinkPointNavigator.SetPosition(311, hitbox.Center.ToVector2());
			spritebatch.Draw(this._buttonTexture.Value, location, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
			Main.LocalPlayer.creativeInterface = false;
			if (hitbox.Contains(Main.MouseScreen.ToPoint()) && !PlayerInput.IgnoreMouseInterface)
			{
				Main.LocalPlayer.creativeInterface = true;
				Main.LocalPlayer.mouseInterface = true;
				if (this.Enabled)
				{
					Main.instance.MouseTextNoOverride(Language.GetTextValue("CreativePowers.PowersMenuOpen"), 0, 0, -1, -1, -1, -1, 0);
				}
				else
				{
					Main.instance.MouseTextNoOverride(Language.GetTextValue("CreativePowers.PowersMenuClosed"), 0, 0, -1, -1, -1, -1, 0);
				}
				spritebatch.Draw(this._buttonBorderTexture.Value, location, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
				if (Main.mouseLeft && Main.mouseLeftRelease)
				{
					this.ToggleMenu();
				}
			}
			Main.DoStatefulTickSound(ref Main.CreativeMenuMouseOver, Main.LocalPlayer.creativeInterface);
			if (Main.LocalPlayerCreativeTracker.ItemSacrifices.AnyNewUnlocksFromTeammates)
			{
				Utils.DrawNotificationIcon(spritebatch, hitbox, 1f, false);
			}
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x0069ED74 File Offset: 0x0069CF74
		public void SwapItem(ref Item item)
		{
			Utils.Swap<Item>(ref item, ref this._itemSlotsForUI[0]);
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x0069ED88 File Offset: 0x0069CF88
		public void CloseMenu()
		{
			if (!this.Enabled)
			{
				return;
			}
			this.Enabled = false;
			this.StopPlayingSacrificeAnimations();
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x0069EDA0 File Offset: 0x0069CFA0
		public void ResumeMenuFromGamepadSearch()
		{
			this.Enabled = true;
			this.GamepadMoveToSearchButtonHack = true;
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x0069EDB0 File Offset: 0x0069CFB0
		public void ToggleMenu()
		{
			this.Enabled = !this.Enabled;
			this._powersUI.EscapeElements();
			UISliderBase.EscapeElements();
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			if (this.Enabled)
			{
				NewCraftingUI.Close(true, true);
				Main.LocalPlayer.chest = -1;
				Main.LocalPlayer.tileEntityAnchor.Clear();
				UILinkPointNavigator.ChangePoint(10000);
				return;
			}
			if (this._itemSlotsForUI[0].stack > 0)
			{
				Main.LocalPlayer.GetOrDropItem(this._itemSlotsForUI[0], GetItemSettings.ReturnItemFromSlot);
				this._itemSlotsForUI[0] = new Item();
				this.StopPlayingSacrificeAnimations();
			}
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x0069EE5F File Offset: 0x0069D05F
		public bool IsShowingResearchMenu()
		{
			return this.Enabled && this._uiState != null && this._uiState.IsShowingResearchMenu;
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x0069EE7E File Offset: 0x0069D07E
		public void SacrificeItemInSacrificeSlot()
		{
			if (this._uiState == null)
			{
				return;
			}
			this._uiState.SacrificeWhatsInResearchMenu();
		}

		// Token: 0x0600481A RID: 18458 RVA: 0x0069EE94 File Offset: 0x0069D094
		public void StopPlayingSacrificeAnimations()
		{
			if (this._uiState == null)
			{
				return;
			}
			this._uiState.StopPlayingResearchAnimations();
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x0069EEAC File Offset: 0x0069D0AC
		public bool ShouldDrawSacrificeArea()
		{
			if (!this._itemSlotsForUI[0].IsAir)
			{
				return true;
			}
			Item mouseItem = Main.mouseItem;
			int num;
			return !mouseItem.IsAir && CreativeItemSacrificesCatalog.Instance.TryGetSacrificeCountCapToUnlockInfiniteItems(mouseItem.type, out num) && Main.LocalPlayerCreativeTracker.ItemSacrifices.GetSacrificeCount(mouseItem.type) < num;
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x0069EF0C File Offset: 0x0069D10C
		public bool GetSacrificeNumbers(out int itemIdChecked, out int amountWeHave, out int amountNeededTotal)
		{
			amountWeHave = 0;
			amountNeededTotal = 0;
			itemIdChecked = 0;
			Item item = this._itemSlotsForUI[0];
			if (!item.IsAir)
			{
				itemIdChecked = item.type;
			}
			return Main.LocalPlayerCreativeTracker.ItemSacrifices.TryGetSacrificeNumbers(item.type, out amountWeHave, out amountNeededTotal);
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x0069EF57 File Offset: 0x0069D157
		public CreativeUI.ItemSacrificeResult SacrificeItem(out int amountWeSacrificed)
		{
			return this.SacrificeItem(ref this._itemSlotsForUI[0], out amountWeSacrificed, true, false);
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x0069EF70 File Offset: 0x0069D170
		public CreativeUI.ItemSacrificeResult SacrificeItem(ref Item item, out int amountWeSacrificed, bool spawnExcessItem = true, bool onlySacrificeIfItWouldFinishResearch = false)
		{
			int num = 0;
			int num2 = 0;
			amountWeSacrificed = 0;
			if (!Main.LocalPlayerCreativeTracker.ItemSacrifices.TryGetSacrificeNumbers(item.type, out num2, out num))
			{
				return CreativeUI.ItemSacrificeResult.CannotSacrifice;
			}
			int num3 = Utils.Clamp<int>(num - num2, 0, num);
			if (num3 == 0)
			{
				return CreativeUI.ItemSacrificeResult.CannotSacrifice;
			}
			int num4 = Math.Min(num3, item.stack);
			bool flag = num4 == num3;
			if (onlySacrificeIfItWouldFinishResearch && !flag)
			{
				return CreativeUI.ItemSacrificeResult.CannotSacrifice;
			}
			NetPacket packet = NetCreativeUnlocksPlayerReportModule.SerializeSacrificeRequest(Main.myPlayer, item.type, num4);
			NetManager.Instance.SendToServer(packet);
			if (!Main.ServerSideCharacter)
			{
				Main.LocalPlayerCreativeTracker.ItemSacrifices.RegisterItemSacrifice(item.type, num4, null);
			}
			item.stack -= num4;
			if (item.stack <= 0)
			{
				item.TurnToAir();
			}
			amountWeSacrificed = num4;
			if (item.stack > 0 && spawnExcessItem)
			{
				item = Main.LocalPlayer.GetItem(item, GetItemSettings.ReturnItemFromSlot);
			}
			if (!flag)
			{
				return CreativeUI.ItemSacrificeResult.SacrificedButNotDone;
			}
			return CreativeUI.ItemSacrificeResult.SacrificedAndDone;
		}

		// Token: 0x0600481F RID: 18463 RVA: 0x0069F05C File Offset: 0x0069D25C
		public void Reset()
		{
			for (int i = 0; i < this._itemSlotsForUI.Length; i++)
			{
				this._itemSlotsForUI[i].TurnToAir();
			}
			this._initialized = false;
			this.Enabled = false;
		}

		// Token: 0x0400724C RID: 29260
		public const int ItemSlotIndexes_SacrificeItem = 0;

		// Token: 0x0400724D RID: 29261
		public const int ItemSlotIndexes_Count = 1;

		// Token: 0x0400724F RID: 29263
		private bool _initialized;

		// Token: 0x04007250 RID: 29264
		private Asset<Texture2D> _buttonTexture;

		// Token: 0x04007251 RID: 29265
		private Asset<Texture2D> _buttonBorderTexture;

		// Token: 0x04007252 RID: 29266
		private Item[] _itemSlotsForUI = new Item[1];

		// Token: 0x04007253 RID: 29267
		private UserInterface _powersUI = new UserInterface();

		// Token: 0x04007254 RID: 29268
		public bool GamepadMoveToSearchButtonHack;

		// Token: 0x04007255 RID: 29269
		private UICreativePowersMenu _uiState;

		// Token: 0x02000916 RID: 2326
		public enum ItemSacrificeResult
		{
			// Token: 0x04007257 RID: 29271
			CannotSacrifice,
			// Token: 0x04007258 RID: 29272
			SacrificedButNotDone,
			// Token: 0x04007259 RID: 29273
			SacrificedAndDone
		}
	}
}
