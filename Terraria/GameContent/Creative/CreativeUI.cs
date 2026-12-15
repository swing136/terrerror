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
	// Token: 0x020006CF RID: 1743
	public class CreativeUI
	{
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060037D0 RID: 14288 RVA: 0x005ED76E File Offset: 0x005EB96E
		// (set) Token: 0x060037D1 RID: 14289 RVA: 0x005ED776 File Offset: 0x005EB976
		public bool Enabled { get; private set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060037D2 RID: 14290 RVA: 0x005ED77F File Offset: 0x005EB97F
		public bool Blocked
		{
			get
			{
				return Main.LocalPlayer.talkNPC != -1 || (!NewCraftingUI.Visible && (Main.LocalPlayer.chest != -1 || Main.LocalPlayer.tileEntityAnchor.IsInValidUseTileEntity()));
			}
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x005ED7B8 File Offset: 0x005EB9B8
		public CreativeUI()
		{
			for (int i = 0; i < this._itemSlotsForUI.Length; i++)
			{
				this._itemSlotsForUI[i] = new Item();
			}
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x005ED804 File Offset: 0x005EBA04
		public void Initialize()
		{
			this._buttonTexture = Main.Assets.Request<Texture2D>("Images/UI/Creative/Journey_Toggle", 1);
			this._buttonBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/Creative/Journey_Toggle_MouseOver", 1);
			this._uiState = new UICreativePowersMenu();
			this._powersUI.SetState(this._uiState);
			this._initialized = true;
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x005ED860 File Offset: 0x005EBA60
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

		// Token: 0x060037D6 RID: 14294 RVA: 0x005ED880 File Offset: 0x005EBA80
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

		// Token: 0x060037D7 RID: 14295 RVA: 0x005ED94A File Offset: 0x005EBB4A
		public UIElement ProvideItemSlotElement(int itemSlotContext)
		{
			if (itemSlotContext != 0)
			{
				return null;
			}
			return new UIItemSlot(this._itemSlotsForUI, itemSlotContext, 30);
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x005ED95F File Offset: 0x005EBB5F
		public Item GetItemByIndex(int itemSlotContext)
		{
			if (itemSlotContext != 0)
			{
				return null;
			}
			return this._itemSlotsForUI[itemSlotContext];
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x005ED96E File Offset: 0x005EBB6E
		public void SetItembyIndex(Item item, int itemSlotContext)
		{
			if (itemSlotContext == 0)
			{
				this._itemSlotsForUI[itemSlotContext] = item;
			}
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x005ED97C File Offset: 0x005EBB7C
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

		// Token: 0x060037DB RID: 14299 RVA: 0x005EDAF4 File Offset: 0x005EBCF4
		public void SwapItem(ref Item item)
		{
			Utils.Swap<Item>(ref item, ref this._itemSlotsForUI[0]);
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x005EDB08 File Offset: 0x005EBD08
		public void CloseMenu()
		{
			if (!this.Enabled)
			{
				return;
			}
			this.Enabled = false;
			this.StopPlayingSacrificeAnimations();
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x005EDB20 File Offset: 0x005EBD20
		public void ResumeMenuFromGamepadSearch()
		{
			this.Enabled = true;
			this.GamepadMoveToSearchButtonHack = true;
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x005EDB30 File Offset: 0x005EBD30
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

		// Token: 0x060037DF RID: 14303 RVA: 0x005EDBDF File Offset: 0x005EBDDF
		public bool IsShowingResearchMenu()
		{
			return this.Enabled && this._uiState != null && this._uiState.IsShowingResearchMenu;
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x005EDBFE File Offset: 0x005EBDFE
		public void SacrificeItemInSacrificeSlot()
		{
			if (this._uiState == null)
			{
				return;
			}
			this._uiState.SacrificeWhatsInResearchMenu();
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x005EDC14 File Offset: 0x005EBE14
		public void StopPlayingSacrificeAnimations()
		{
			if (this._uiState == null)
			{
				return;
			}
			this._uiState.StopPlayingResearchAnimations();
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x005EDC2C File Offset: 0x005EBE2C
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

		// Token: 0x060037E3 RID: 14307 RVA: 0x005EDC8C File Offset: 0x005EBE8C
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

		// Token: 0x060037E4 RID: 14308 RVA: 0x005EDCD7 File Offset: 0x005EBED7
		public CreativeUI.ItemSacrificeResult SacrificeItem(out int amountWeSacrificed)
		{
			return this.SacrificeItem(ref this._itemSlotsForUI[0], out amountWeSacrificed, true, false);
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x005EDCF0 File Offset: 0x005EBEF0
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

		// Token: 0x060037E6 RID: 14310 RVA: 0x005EDDDC File Offset: 0x005EBFDC
		public void Reset()
		{
			for (int i = 0; i < this._itemSlotsForUI.Length; i++)
			{
				this._itemSlotsForUI[i].TurnToAir();
			}
			this._initialized = false;
			this.Enabled = false;
		}

		// Token: 0x040065E0 RID: 26080
		public const int ItemSlotIndexes_SacrificeItem = 0;

		// Token: 0x040065E1 RID: 26081
		public const int ItemSlotIndexes_Count = 1;

		// Token: 0x040065E3 RID: 26083
		private bool _initialized;

		// Token: 0x040065E4 RID: 26084
		private Asset<Texture2D> _buttonTexture;

		// Token: 0x040065E5 RID: 26085
		private Asset<Texture2D> _buttonBorderTexture;

		// Token: 0x040065E6 RID: 26086
		private Item[] _itemSlotsForUI = new Item[1];

		// Token: 0x040065E7 RID: 26087
		private UserInterface _powersUI = new UserInterface();

		// Token: 0x040065E8 RID: 26088
		public bool GamepadMoveToSearchButtonHack;

		// Token: 0x040065E9 RID: 26089
		private UICreativePowersMenu _uiState;

		// Token: 0x020006D0 RID: 1744
		public enum ItemSacrificeResult
		{
			// Token: 0x040065EB RID: 26091
			CannotSacrifice,
			// Token: 0x040065EC RID: 26092
			SacrificedButNotDone,
			// Token: 0x040065ED RID: 26093
			SacrificedAndDone
		}
	}
}
