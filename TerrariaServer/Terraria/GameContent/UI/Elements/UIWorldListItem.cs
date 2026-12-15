using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.Social;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006B8 RID: 1720
	public class UIWorldListItem : AWorldListItem
	{
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06003C1A RID: 15386 RVA: 0x0061E73D File Offset: 0x0061C93D
		public bool IsFavorite
		{
			get
			{
				return this._data.IsFavorite;
			}
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x0061E74C File Offset: 0x0061C94C
		public UIWorldListItem(WorldFileData data, int orderInList, bool canBePlayed, bool hasBeenPlayedByActivePlayer, bool isNewlyGenerated)
		{
			this._orderInList = orderInList;
			this._data = data;
			this._canBePlayed = canBePlayed;
			this._hasBeenPlayedByActivePlayer = hasBeenPlayedByActivePlayer;
			this._isNewlyGenerated = isNewlyGenerated;
			this.LoadTextures();
			this.InitializeAppearance();
			this._worldIcon = base.GetIconElement();
			this._worldIcon.OnLeftDoubleClick += this.PlayGame;
			base.Append(this._worldIcon);
			if (this._data.DefeatedMoonlord)
			{
				UIImage element = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/IconCompletion", 1))
				{
					HAlign = 0.5f,
					VAlign = 0.5f,
					Top = new StyleDimension(-10f, 0f),
					Left = new StyleDimension(-3f, 0f),
					IgnoresMouseInteraction = true
				};
				this._worldIcon.Append(element);
			}
			if (base.GetIcons().Count >= 2 && !this._data.ZenithWorld)
			{
				UIImage element2 = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/IconMixedSeed", 1))
				{
					HAlign = 0f,
					VAlign = 1f,
					Top = StyleDimension.FromPixels(0f),
					Left = StyleDimension.FromPixels(0f)
				};
				this._worldIcon.Append(element2);
			}
			float num = 4f;
			UIImageButton uiimageButton = new UIImageButton(this._buttonPlayTexture, null);
			uiimageButton.VAlign = 1f;
			uiimageButton.Left.Set(num, 0f);
			uiimageButton.OnLeftClick += this.PlayGame;
			base.OnLeftDoubleClick += this.PlayGame;
			uiimageButton.OnMouseOver += this.PlayMouseOver;
			uiimageButton.OnMouseOut += this.ButtonMouseOut;
			base.Append(uiimageButton);
			num += 24f;
			UIImageButton uiimageButton2 = new UIImageButton(this._data.IsFavorite ? this._buttonFavoriteActiveTexture : this._buttonFavoriteInactiveTexture, null);
			uiimageButton2.VAlign = 1f;
			uiimageButton2.Left.Set(num, 0f);
			uiimageButton2.OnLeftClick += this.FavoriteButtonClick;
			uiimageButton2.OnMouseOver += this.FavoriteMouseOver;
			uiimageButton2.OnMouseOut += this.ButtonMouseOut;
			uiimageButton2.SetVisibility(1f, this._data.IsFavorite ? 0.8f : 0.4f);
			base.Append(uiimageButton2);
			num += 24f;
			if (SocialAPI.Cloud != null)
			{
				UIImageButton uiimageButton3 = new UIImageButton(this._data.IsCloudSave ? this._buttonCloudActiveTexture : this._buttonCloudInactiveTexture, null);
				uiimageButton3.VAlign = 1f;
				uiimageButton3.Left.Set(num, 0f);
				uiimageButton3.OnLeftClick += this.CloudButtonClick;
				uiimageButton3.OnMouseOver += this.CloudMouseOver;
				uiimageButton3.OnMouseOut += this.ButtonMouseOut;
				uiimageButton3.SetSnapPoint("Cloud", orderInList, null, null);
				base.Append(uiimageButton3);
				num += 24f;
			}
			if (this._data.WorldGeneratorVersion != 0UL)
			{
				UIImageButton uiimageButton4 = new UIImageButton(this._buttonSeedTexture, null);
				uiimageButton4.VAlign = 1f;
				uiimageButton4.Left.Set(num, 0f);
				uiimageButton4.OnLeftClick += this.SeedButtonClick;
				uiimageButton4.OnMouseOver += this.SeedMouseOver;
				uiimageButton4.OnMouseOut += this.ButtonMouseOut;
				uiimageButton4.SetSnapPoint("Seed", orderInList, null, null);
				base.Append(uiimageButton4);
				num += 24f;
			}
			UIImageButton uiimageButton5 = new UIImageButton(this._buttonRenameTexture, null);
			uiimageButton5.VAlign = 1f;
			uiimageButton5.Left.Set(num, 0f);
			uiimageButton5.OnLeftClick += this.RenameButtonClick;
			uiimageButton5.OnMouseOver += this.RenameMouseOver;
			uiimageButton5.OnMouseOut += this.ButtonMouseOut;
			uiimageButton5.SetSnapPoint("Rename", orderInList, null, null);
			base.Append(uiimageButton5);
			num += 24f;
			UIImageButton uiimageButton6 = new UIImageButton(this._buttonDeleteTexture, null);
			uiimageButton6.VAlign = 1f;
			uiimageButton6.HAlign = 1f;
			if (!this._data.IsFavorite)
			{
				uiimageButton6.OnLeftClick += this.DeleteButtonClick;
			}
			uiimageButton6.OnMouseOver += this.DeleteMouseOver;
			uiimageButton6.OnMouseOut += this.DeleteMouseOut;
			this._deleteButton = uiimageButton6;
			base.Append(uiimageButton6);
			num += 4f;
			this._buttonLabel = new UIText("", 1f, false);
			this._buttonLabel.VAlign = 1f;
			this._buttonLabel.Left.Set(num, 0f);
			this._buttonLabel.Top.Set(-3f, 0f);
			base.Append(this._buttonLabel);
			this._deleteButtonLabel = new UIText("", 1f, false);
			this._deleteButtonLabel.VAlign = 1f;
			this._deleteButtonLabel.HAlign = 1f;
			this._deleteButtonLabel.Left.Set(-30f, 0f);
			this._deleteButtonLabel.Top.Set(-3f, 0f);
			base.Append(this._deleteButtonLabel);
			int num2 = 0;
			if (this._hasBeenPlayedByActivePlayer)
			{
				UIImage uiimage = new UIImage(this._hasBeenPlayedByActivePlayerTexture)
				{
					HAlign = 1f,
					Left = new StyleDimension((float)num2, 0f),
					Top = new StyleDimension(-6f, 0f),
					ImageScale = 0.75f,
					UseTextureSizeForOrigin = false
				};
				uiimage.OnMouseOver += this.HasPlayedMouseOver;
				uiimage.OnMouseOut += this.DeleteMouseOut;
				base.Append(uiimage);
				num2 -= 24;
			}
			if (this._isNewlyGenerated)
			{
				UIImage uiimage2 = new UIImage(this._isNewlyGeneratedTexture)
				{
					HAlign = 1f,
					Left = new StyleDimension((float)(num2 - 2), 0f),
					Top = new StyleDimension(-6f, 0f),
					ImageScale = 0.75f,
					UseTextureSizeForOrigin = false
				};
				uiimage2.OnMouseOver += this.NewlyGeneratedMouseOver;
				uiimage2.OnMouseOut += this.DeleteMouseOut;
				base.Append(uiimage2);
				num2 -= 24;
			}
			uiimageButton.SetSnapPoint("Play", orderInList, null, null);
			uiimageButton2.SetSnapPoint("Favorite", orderInList, null, null);
			uiimageButton5.SetSnapPoint("Rename", orderInList, null, null);
			uiimageButton6.SetSnapPoint("Delete", orderInList, null, null);
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x0061EF00 File Offset: 0x0061D100
		private void LoadTextures()
		{
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._buttonCloudActiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonCloudActive", 1);
			this._buttonCloudInactiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonCloudInactive", 1);
			this._buttonFavoriteActiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonFavoriteActive", 1);
			this._buttonFavoriteInactiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonFavoriteInactive", 1);
			this._buttonPlayTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", 1);
			this._buttonSeedTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonSeed", 1);
			this._buttonRenameTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonRename", 1);
			this._buttonDeleteTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", 1);
			this._hasBeenPlayedByActivePlayerTexture = Main.Assets.Request<Texture2D>("Images/UI/IconPlayedBefore", 1);
			this._isNewlyGeneratedTexture = Main.Assets.Request<Texture2D>("Images/UI/IconNewlyGenerated", 1);
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x0061F015 File Offset: 0x0061D215
		private void InitializeAppearance()
		{
			this.Height.Set(96f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x0061F054 File Offset: 0x0061D254
		private void SetColorsToHovered()
		{
			this.BackgroundColor = new Color(73, 94, 171);
			this.BorderColor = new Color(89, 116, 213);
			if (!this._canBePlayed)
			{
				this.BorderColor = new Color(150, 150, 150) * 1f;
				this.BackgroundColor = Color.Lerp(this.BackgroundColor, new Color(120, 120, 120), 0.5f) * 1f;
			}
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x0061F0E0 File Offset: 0x0061D2E0
		private void SetColorsToNotHovered()
		{
			this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
			if (!this._canBePlayed)
			{
				this.BorderColor = new Color(127, 127, 127) * 0.7f;
				this.BackgroundColor = Color.Lerp(new Color(63, 82, 151), new Color(80, 80, 80), 0.5f) * 0.7f;
			}
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x0061F17F File Offset: 0x0061D37F
		private void RenameMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText(Language.GetTextValue("UI.Rename"));
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x0061F196 File Offset: 0x0061D396
		private void FavoriteMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsFavorite)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.Unfavorite"));
				return;
			}
			this._buttonLabel.SetText(Language.GetTextValue("UI.Favorite"));
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x0061F1D0 File Offset: 0x0061D3D0
		private void CloudMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsCloudSave)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.MoveOffCloud"));
				return;
			}
			this._buttonLabel.SetText(Language.GetTextValue("UI.MoveToCloud"));
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x0061F20A File Offset: 0x0061D40A
		private void PlayMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText(Language.GetTextValue("UI.Play"));
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x0061F221 File Offset: 0x0061D421
		private void SeedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText(Language.GetTextValue("UI.CopySeed", this._data.GetFullSeedText(true)));
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x0061F244 File Offset: 0x0061D444
		private void DeleteMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsFavorite)
			{
				this._deleteButtonLabel.SetText(Language.GetTextValue("UI.CannotDeleteFavorited"));
				return;
			}
			this._deleteButtonLabel.SetText(Language.GetTextValue("UI.Delete"));
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x0061F27E File Offset: 0x0061D47E
		private void DeleteMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._deleteButtonLabel.SetText("");
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x0061F290 File Offset: 0x0061D490
		private void NewlyGeneratedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._deleteButtonLabel.SetText(Language.GetTextValue("UI.WorldNewlyGenerated"));
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x0061F2A7 File Offset: 0x0061D4A7
		private void HasPlayedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._deleteButtonLabel.SetText(Language.GetTextValue("UI.WorldHasBeenPlayed"));
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x0061F2BE File Offset: 0x0061D4BE
		private void ButtonMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText("");
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x0061F2D0 File Offset: 0x0061D4D0
		private void CloudButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsCloudSave)
			{
				this._data.MoveToLocal();
			}
			else
			{
				this._data.MoveToCloud();
			}
			((UIImageButton)evt.Target).SetImage(this._data.IsCloudSave ? this._buttonCloudActiveTexture : this._buttonCloudInactiveTexture, null);
			if (this._data.IsCloudSave)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.MoveOffCloud"));
				return;
			}
			this._buttonLabel.SetText(Language.GetTextValue("UI.MoveToCloud"));
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x0061F370 File Offset: 0x0061D570
		private void DeleteButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			for (int i = 0; i < Main.WorldList.Count; i++)
			{
				if (Main.WorldList[i] == this._data)
				{
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
					Main.selectedWorld = i;
					Main.menuMode = 9;
					return;
				}
			}
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x0061F3C8 File Offset: 0x0061D5C8
		private void PlayGame(UIMouseEvent evt, UIElement listeningElement)
		{
			if (listeningElement != evt.Target)
			{
				return;
			}
			if (!this._data.IsValid)
			{
				return;
			}
			if (this.TryMovingToRejectionMenuIfNeeded(this._data.GameMode))
			{
				return;
			}
			this._data.SetAsActive();
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			Main.GetInputText("", false);
			if (Main.menuMultiplayer)
			{
				Main.OpenMPHost();
				return;
			}
			Main.menuMode = 10;
			WorldGen.playWorld();
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x0061F44C File Offset: 0x0061D64C
		private bool TryMovingToRejectionMenuIfNeeded(int worldGameMode)
		{
			if (!GameModeID.IsValid(worldGameMode))
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				Main.statusText = Language.GetTextValue("UI.WorldCannotBeLoadedBecauseItHasAnInvalidGameMode");
				Main.menuMode = 1000000;
				return true;
			}
			bool flag = Main.ActivePlayerFileData.Player.difficulty == 3;
			bool flag2 = worldGameMode == 3;
			if (flag && !flag2)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				Main.statusText = Language.GetTextValue("UI.PlayerIsCreativeAndWorldIsNotCreative");
				Main.menuMode = 1000000;
				return true;
			}
			if (!flag && flag2)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				Main.statusText = Language.GetTextValue("UI.PlayerIsNotCreativeAndWorldIsCreative");
				Main.menuMode = 1000000;
				return true;
			}
			return false;
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x0061F518 File Offset: 0x0061D718
		private void RenameButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[48].Value, this._data.GetWorldName(false), new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedSettingName), new Action(this.GoBackHere), 0, true, 27);
			Main.MenuUI.SetState(state);
			UIList uilist = base.Parent.Parent as UIList;
			if (uilist != null)
			{
				uilist.UpdateOrder();
			}
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x0061F5A0 File Offset: 0x0061D7A0
		private void OnFinishedSettingName(string name)
		{
			string newDisplayName = name.Trim();
			Main.menuMode = 10;
			this._data.Rename(newDisplayName);
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x005EBA77 File Offset: 0x005E9C77
		private void GoBackHere()
		{
			Main.GoToWorldSelect();
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x0061F5C8 File Offset: 0x0061D7C8
		private void FavoriteButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			this._data.ToggleFavorite();
			((UIImageButton)evt.Target).SetImage(this._data.IsFavorite ? this._buttonFavoriteActiveTexture : this._buttonFavoriteInactiveTexture, null);
			((UIImageButton)evt.Target).SetVisibility(1f, this._data.IsFavorite ? 0.8f : 0.4f);
			if (this._data.IsFavorite)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.Unfavorite"));
				this._deleteButton.OnLeftClick -= this.DeleteButtonClick;
			}
			else
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.Favorite"));
				this._deleteButton.OnLeftClick += this.DeleteButtonClick;
			}
			UIList uilist = base.Parent.Parent as UIList;
			if (uilist != null)
			{
				uilist.UpdateOrder();
			}
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x0061F6C3 File Offset: 0x0061D8C3
		private void SeedButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			Platform.Get<IClipboard>().Value = this._data.GetFullSeedText(false);
			this._buttonLabel.SetText(Language.GetTextValue("UI.SeedCopied"));
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x0061F6F0 File Offset: 0x0061D8F0
		public override int CompareTo(object obj)
		{
			UIWorldListItem uiworldListItem = obj as UIWorldListItem;
			if (uiworldListItem != null)
			{
				return this._orderInList.CompareTo(uiworldListItem._orderInList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x0061F720 File Offset: 0x0061D920
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColorsToHovered();
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x0061F72F File Offset: 0x0061D92F
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x0061F740 File Offset: 0x0061D940
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width)
		{
			spriteBatch.Draw(this._innerPanelTexture.Value, position, new Rectangle?(new Rectangle(0, 0, 8, this._innerPanelTexture.Height())), Color.White);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + 8f, position.Y), new Rectangle?(new Rectangle(8, 0, 8, this._innerPanelTexture.Height())), Color.White, 0f, Vector2.Zero, new Vector2((width - 16f) / 8f, 1f), SpriteEffects.None, 0f);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + width - 8f, position.Y), new Rectangle?(new Rectangle(16, 0, 8, this._innerPanelTexture.Height())), Color.White);
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x0061F830 File Offset: 0x0061DA30
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			CalculatedStyle dimensions = this._worldIcon.GetDimensions();
			float num = dimensions.X + dimensions.Width;
			Color color = Color.White;
			string text = this._data.GetWorldName(true);
			if (!this._data.IsValid)
			{
				color = Color.Gray;
				string name = StatusID.Search.GetName(this._data.LoadStatus);
				text = "(" + name + ") " + text;
			}
			Utils.DrawBorderString(spriteBatch, text, new Vector2(num + 6f, dimensions.Y - 2f), color, 1f, 0f, 0f, -1);
			spriteBatch.Draw(this._dividerTexture.Value, new Vector2(num, innerDimensions.Y + 21f), null, Color.White, 0f, Vector2.Zero, new Vector2((base.GetDimensions().X + base.GetDimensions().Width - num) / 8f, 1f), SpriteEffects.None, 0f);
			Vector2 vector = new Vector2(num + 6f, innerDimensions.Y + 29f);
			float num2 = 100f;
			float num3 = num2 - 6f;
			this.DrawPanel(spriteBatch, vector, num2);
			string text2;
			Color color2;
			base.GetDifficulty(out text2, out color2);
			float x = ChatManager.GetStringSize(FontAssets.MouseText.Value, text2, Vector2.One, -1f).X;
			float num4 = (x > num3) ? (num3 / x) : 1f;
			float x2 = num2 * 0.5f - x * num4 * 0.5f;
			Utils.DrawBorderString(spriteBatch, text2, vector + new Vector2(x2, 3f), color2, num4, 0f, 0f, -1);
			vector.X += num2 + 5f;
			float num5 = 150f;
			if (!GameCulture.FromCultureName(GameCulture.CultureName.English).IsActive)
			{
				num5 += 40f;
			}
			this.DrawPanel(spriteBatch, vector, num5);
			string textValue = Language.GetTextValue("UI.WorldSizeFormat", this._data.WorldSizeName);
			float x3 = FontAssets.MouseText.Value.MeasureString(textValue).X;
			float x4 = num5 * 0.5f - x3 * 0.5f;
			Utils.DrawBorderString(spriteBatch, textValue, vector + new Vector2(x4, 3f), Color.White, 1f, 0f, 0f, -1);
			vector.X += num5 + 5f;
			float num6 = innerDimensions.X + innerDimensions.Width - vector.X;
			this.DrawPanel(spriteBatch, vector, num6);
			string arg;
			if (GameCulture.FromCultureName(GameCulture.CultureName.English).IsActive)
			{
				arg = this._data.CreationTime.ToString("d MMMM yyyy");
			}
			else
			{
				arg = this._data.CreationTime.ToShortDateString();
			}
			string textValue2 = Language.GetTextValue("UI.WorldCreatedFormat", arg);
			float x5 = FontAssets.MouseText.Value.MeasureString(textValue2).X;
			float x6 = num6 * 0.5f - x5 * 0.5f;
			Utils.DrawBorderString(spriteBatch, textValue2, vector + new Vector2(x6, 3f), Color.White, 1f, 0f, 0f, -1);
			vector.X += num6 + 5f;
		}

		// Token: 0x04006AB9 RID: 27321
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x04006ABA RID: 27322
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006ABB RID: 27323
		private UIElement _worldIcon;

		// Token: 0x04006ABC RID: 27324
		private UIText _buttonLabel;

		// Token: 0x04006ABD RID: 27325
		private UIText _deleteButtonLabel;

		// Token: 0x04006ABE RID: 27326
		private Asset<Texture2D> _buttonCloudActiveTexture;

		// Token: 0x04006ABF RID: 27327
		private Asset<Texture2D> _buttonCloudInactiveTexture;

		// Token: 0x04006AC0 RID: 27328
		private Asset<Texture2D> _buttonFavoriteActiveTexture;

		// Token: 0x04006AC1 RID: 27329
		private Asset<Texture2D> _buttonFavoriteInactiveTexture;

		// Token: 0x04006AC2 RID: 27330
		private Asset<Texture2D> _buttonPlayTexture;

		// Token: 0x04006AC3 RID: 27331
		private Asset<Texture2D> _buttonSeedTexture;

		// Token: 0x04006AC4 RID: 27332
		private Asset<Texture2D> _buttonRenameTexture;

		// Token: 0x04006AC5 RID: 27333
		private Asset<Texture2D> _buttonDeleteTexture;

		// Token: 0x04006AC6 RID: 27334
		private Asset<Texture2D> _hasBeenPlayedByActivePlayerTexture;

		// Token: 0x04006AC7 RID: 27335
		private Asset<Texture2D> _isNewlyGeneratedTexture;

		// Token: 0x04006AC8 RID: 27336
		private UIImageButton _deleteButton;

		// Token: 0x04006AC9 RID: 27337
		private int _orderInList;

		// Token: 0x04006ACA RID: 27338
		private bool _canBePlayed;

		// Token: 0x04006ACB RID: 27339
		private bool _hasBeenPlayedByActivePlayer;

		// Token: 0x04006ACC RID: 27340
		private bool _isNewlyGenerated;
	}
}
