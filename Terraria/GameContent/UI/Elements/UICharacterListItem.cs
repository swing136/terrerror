using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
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
	// Token: 0x02000885 RID: 2181
	public class UICharacterListItem : UIPanel
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060043BD RID: 17341 RVA: 0x006494CD File Offset: 0x006476CD
		public bool IsFavorite
		{
			get
			{
				return this._data.IsFavorite;
			}
		}

		// Token: 0x060043BE RID: 17342 RVA: 0x006494DC File Offset: 0x006476DC
		public UICharacterListItem(PlayerFileData data, int orderInList)
		{
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._buttonCloudActiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonCloudActive", 1);
			this._buttonCloudInactiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonCloudInactive", 1);
			this._buttonFavoriteActiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonFavoriteActive", 1);
			this._buttonFavoriteInactiveTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonFavoriteInactive", 1);
			this._buttonPlayTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", 1);
			this._buttonRenameTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonRename", 1);
			this._buttonDeleteTexture = Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", 1);
			this.Height.Set(96f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this._data = data;
			this._orderInList = orderInList;
			this._playerPanel = new UICharacter(data.Player, false, true, 1f, true);
			this._playerPanel.Left.Set(4f, 0f);
			this._playerPanel.OnLeftDoubleClick += this.PlayGame;
			base.OnLeftDoubleClick += this.PlayGame;
			base.Append(this._playerPanel);
			float num = 4f;
			UIImageButton uiimageButton = new UIImageButton(this._buttonPlayTexture, null);
			uiimageButton.VAlign = 1f;
			uiimageButton.Left.Set(num, 0f);
			uiimageButton.OnLeftClick += this.PlayGame;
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
				base.Append(uiimageButton3);
				uiimageButton3.SetSnapPoint("Cloud", orderInList, null, null);
				num += 24f;
			}
			UIImageButton uiimageButton4 = new UIImageButton(this._buttonRenameTexture, null);
			uiimageButton4.VAlign = 1f;
			uiimageButton4.Left.Set(num, 0f);
			uiimageButton4.OnLeftClick += this.RenameButtonClick;
			uiimageButton4.OnMouseOver += this.RenameMouseOver;
			uiimageButton4.OnMouseOut += this.ButtonMouseOut;
			base.Append(uiimageButton4);
			num += 24f;
			UIImageButton uiimageButton5 = new UIImageButton(this._buttonDeleteTexture, null);
			uiimageButton5.VAlign = 1f;
			uiimageButton5.HAlign = 1f;
			if (!this._data.IsFavorite)
			{
				uiimageButton5.OnLeftClick += this.DeleteButtonClick;
			}
			uiimageButton5.OnMouseOver += this.DeleteMouseOver;
			uiimageButton5.OnMouseOut += this.DeleteMouseOut;
			this._deleteButton = uiimageButton5;
			base.Append(uiimageButton5);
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
			uiimageButton.SetSnapPoint("Play", orderInList, null, null);
			uiimageButton2.SetSnapPoint("Favorite", orderInList, null, null);
			uiimageButton4.SetSnapPoint("Rename", orderInList, null, null);
			uiimageButton5.SetSnapPoint("Delete", orderInList, null, null);
		}

		// Token: 0x060043BF RID: 17343 RVA: 0x00649AC6 File Offset: 0x00647CC6
		private void RenameMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText(Language.GetTextValue("UI.Rename"));
		}

		// Token: 0x060043C0 RID: 17344 RVA: 0x00649ADD File Offset: 0x00647CDD
		private void FavoriteMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsFavorite)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.Unfavorite"));
				return;
			}
			this._buttonLabel.SetText(Language.GetTextValue("UI.Favorite"));
		}

		// Token: 0x060043C1 RID: 17345 RVA: 0x00649B17 File Offset: 0x00647D17
		private void CloudMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsCloudSave)
			{
				this._buttonLabel.SetText(Language.GetTextValue("UI.MoveOffCloud"));
				return;
			}
			this._buttonLabel.SetText(Language.GetTextValue("UI.MoveToCloud"));
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x00649B51 File Offset: 0x00647D51
		private void PlayMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText(Language.GetTextValue("UI.Play"));
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x00649B68 File Offset: 0x00647D68
		private void DeleteMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._data.IsFavorite)
			{
				this._deleteButtonLabel.SetText(Language.GetTextValue("UI.CannotDeleteFavorited"));
				return;
			}
			this._deleteButtonLabel.SetText(Language.GetTextValue("UI.Delete"));
		}

		// Token: 0x060043C4 RID: 17348 RVA: 0x00649BA2 File Offset: 0x00647DA2
		private void DeleteMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._deleteButtonLabel.SetText("");
		}

		// Token: 0x060043C5 RID: 17349 RVA: 0x00649BB4 File Offset: 0x00647DB4
		private void ButtonMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText("");
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x00649BC8 File Offset: 0x00647DC8
		private void RenameButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[45].Value, this._data.Name, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedSettingName), new Action(this.GoBackHere), 0, true, 20);
			Main.MenuUI.SetState(state);
			UIList uilist = base.Parent.Parent as UIList;
			if (uilist != null)
			{
				uilist.UpdateOrder();
			}
		}

		// Token: 0x060043C7 RID: 17351 RVA: 0x00649C50 File Offset: 0x00647E50
		private void OnFinishedSettingName(string name)
		{
			string newName = name.Trim();
			Main.menuMode = 10;
			this._data.Rename(newName);
			Main.OpenCharacterSelectUI();
		}

		// Token: 0x060043C8 RID: 17352 RVA: 0x00649C7C File Offset: 0x00647E7C
		private void GoBackHere()
		{
			Main.OpenCharacterSelectUI();
		}

		// Token: 0x060043C9 RID: 17353 RVA: 0x00649C84 File Offset: 0x00647E84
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

		// Token: 0x060043CA RID: 17354 RVA: 0x00649D24 File Offset: 0x00647F24
		private void DeleteButtonClick(UIMouseEvent evt, UIElement listeningElement)
		{
			for (int i = 0; i < Main.PlayerList.Count; i++)
			{
				if (Main.PlayerList[i] == this._data)
				{
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
					Main.selectedPlayer = i;
					Main.menuMode = 5;
					return;
				}
			}
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x00649D7B File Offset: 0x00647F7B
		private void PlayGame(UIMouseEvent evt, UIElement listeningElement)
		{
			if (listeningElement != evt.Target)
			{
				return;
			}
			if (this._data.Player.loadStatus == StatusID.Ok)
			{
				Main.SelectPlayer(this._data);
			}
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x00649DAC File Offset: 0x00647FAC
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

		// Token: 0x060043CD RID: 17357 RVA: 0x00649EA8 File Offset: 0x006480A8
		public override int CompareTo(object obj)
		{
			UICharacterListItem uicharacterListItem = obj as UICharacterListItem;
			if (uicharacterListItem != null)
			{
				return this._orderInList.CompareTo(uicharacterListItem._orderInList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x060043CE RID: 17358 RVA: 0x00649ED8 File Offset: 0x006480D8
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.BackgroundColor = new Color(73, 94, 171);
			this.BorderColor = new Color(89, 116, 213);
			this._playerPanel.SetAnimated(true);
		}

		// Token: 0x060043CF RID: 17359 RVA: 0x00649F18 File Offset: 0x00648118
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
			this._playerPanel.SetAnimated(false);
		}

		// Token: 0x060043D0 RID: 17360 RVA: 0x00649F74 File Offset: 0x00648174
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width)
		{
			spriteBatch.Draw(this._innerPanelTexture.Value, position, new Rectangle?(new Rectangle(0, 0, 8, this._innerPanelTexture.Height())), Color.White);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + 8f, position.Y), new Rectangle?(new Rectangle(8, 0, 8, this._innerPanelTexture.Height())), Color.White, 0f, Vector2.Zero, new Vector2((width - 16f) / 8f, 1f), SpriteEffects.None, 0f);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + width - 8f, position.Y), new Rectangle?(new Rectangle(16, 0, 8, this._innerPanelTexture.Height())), Color.White);
		}

		// Token: 0x060043D1 RID: 17361 RVA: 0x0064A064 File Offset: 0x00648264
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			CalculatedStyle dimensions = this._playerPanel.GetDimensions();
			float num = dimensions.X + dimensions.Width;
			Color color = Color.White;
			string text = this._data.Name;
			if (this._data.Player.loadStatus != StatusID.Ok)
			{
				color = Color.Gray;
				string name = StatusID.Search.GetName(this._data.Player.loadStatus);
				text = "(" + name + ") " + text;
			}
			Utils.DrawBorderString(spriteBatch, text, new Vector2(num + 6f, dimensions.Y - 2f), color, 1f, 0f, 0f, -1);
			spriteBatch.Draw(this._dividerTexture.Value, new Vector2(num, innerDimensions.Y + 21f), null, Color.White, 0f, Vector2.Zero, new Vector2((base.GetDimensions().X + base.GetDimensions().Width - num) / 8f, 1f), SpriteEffects.None, 0f);
			Vector2 vector = new Vector2(num + 6f, innerDimensions.Y + 29f);
			float num2 = 200f;
			Vector2 vector2 = vector;
			this.DrawPanel(spriteBatch, vector2, num2);
			spriteBatch.Draw(TextureAssets.Heart.Value, vector2 + new Vector2(5f, 2f), Color.White);
			vector2.X += 10f + (float)TextureAssets.Heart.Width();
			Utils.DrawBorderString(spriteBatch, this._data.Player.statLifeMax + Language.GetTextValue("GameUI.PlayerLifeMax"), vector2 + new Vector2(0f, 3f), Color.White, 1f, 0f, 0f, -1);
			vector2.X += 65f;
			spriteBatch.Draw(TextureAssets.Mana.Value, vector2 + new Vector2(5f, 2f), Color.White);
			vector2.X += 10f + (float)TextureAssets.Mana.Width();
			Utils.DrawBorderString(spriteBatch, this._data.Player.statManaMax + Language.GetTextValue("GameUI.PlayerManaMax"), vector2 + new Vector2(0f, 3f), Color.White, 1f, 0f, 0f, -1);
			vector.X += num2 + 5f;
			Vector2 vector3 = vector;
			float num3 = 140f;
			if (GameCulture.FromCultureName(GameCulture.CultureName.Russian).IsActive)
			{
				num3 = 180f;
			}
			float num4 = num3 - 6f;
			this.DrawPanel(spriteBatch, vector3, num3);
			string text2 = "";
			Color color2 = Color.White;
			switch (this._data.Player.difficulty)
			{
			case 0:
				text2 = Language.GetTextValue("UI.Softcore");
				break;
			case 1:
				text2 = Language.GetTextValue("UI.Mediumcore");
				color2 = Main.mcColor;
				break;
			case 2:
				text2 = Language.GetTextValue("UI.Hardcore");
				color2 = Main.hcColor;
				break;
			case 3:
				text2 = Language.GetTextValue("UI.Creative");
				color2 = Main.creativeModeColor;
				break;
			}
			float x = ChatManager.GetStringSize(FontAssets.MouseText.Value, text2, Vector2.One, -1f).X;
			float num5 = (x > num4) ? (num4 / x) : 1f;
			vector3 += new Vector2(num3 * 0.5f - x * num5 * 0.5f, 3f);
			Utils.DrawBorderString(spriteBatch, text2, vector3, color2, num5, 0f, 0f, -1);
			vector.X += num3 + 5f;
			Vector2 vector4 = vector;
			float num6 = innerDimensions.X + innerDimensions.Width - vector4.X;
			this.DrawPanel(spriteBatch, vector4, num6);
			TimeSpan playTime = this._data.GetPlayTime();
			int num7 = playTime.Days * 24 + playTime.Hours;
			string text3 = ((num7 < 10) ? "0" : "") + num7 + playTime.ToString("\\:mm\\:ss");
			vector4 += new Vector2(num6 * 0.5f - FontAssets.MouseText.Value.MeasureString(text3).X * 0.5f, 3f);
			Utils.DrawBorderString(spriteBatch, text3, vector4, Color.White, 1f, 0f, 0f, -1);
		}

		// Token: 0x04006EDB RID: 28379
		private PlayerFileData _data;

		// Token: 0x04006EDC RID: 28380
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x04006EDD RID: 28381
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006EDE RID: 28382
		private UICharacter _playerPanel;

		// Token: 0x04006EDF RID: 28383
		private UIText _buttonLabel;

		// Token: 0x04006EE0 RID: 28384
		private UIText _deleteButtonLabel;

		// Token: 0x04006EE1 RID: 28385
		private Asset<Texture2D> _buttonCloudActiveTexture;

		// Token: 0x04006EE2 RID: 28386
		private Asset<Texture2D> _buttonCloudInactiveTexture;

		// Token: 0x04006EE3 RID: 28387
		private Asset<Texture2D> _buttonFavoriteActiveTexture;

		// Token: 0x04006EE4 RID: 28388
		private Asset<Texture2D> _buttonFavoriteInactiveTexture;

		// Token: 0x04006EE5 RID: 28389
		private Asset<Texture2D> _buttonPlayTexture;

		// Token: 0x04006EE6 RID: 28390
		private Asset<Texture2D> _buttonRenameTexture;

		// Token: 0x04006EE7 RID: 28391
		private Asset<Texture2D> _buttonDeleteTexture;

		// Token: 0x04006EE8 RID: 28392
		private UIImageButton _deleteButton;

		// Token: 0x04006EE9 RID: 28393
		private int _orderInList;
	}
}
