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
	// Token: 0x0200068C RID: 1676
	public class UIWorkshopImportWorldListItem : AWorldListItem
	{
		// Token: 0x06003AD7 RID: 15063 RVA: 0x0061500C File Offset: 0x0061320C
		public UIWorkshopImportWorldListItem(UIState ownerState, WorldFileData data, int orderInList)
		{
			this._ownerState = ownerState;
			this._orderInList = orderInList;
			this._data = data;
			this.LoadTextures();
			this.InitializeAppearance();
			this._worldIcon = base.GetIconElement();
			this._worldIcon.Left.Set(4f, 0f);
			this._worldIcon.OnLeftDoubleClick += this.ImportButtonClick_ImportWorldToLocalFiles;
			base.Append(this._worldIcon);
			float num = 4f;
			UIImageButton uiimageButton = new UIImageButton(Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", 1), null);
			uiimageButton.VAlign = 1f;
			uiimageButton.Left.Set(num, 0f);
			uiimageButton.OnLeftClick += this.ImportButtonClick_ImportWorldToLocalFiles;
			base.OnLeftDoubleClick += this.ImportButtonClick_ImportWorldToLocalFiles;
			uiimageButton.OnMouseOver += this.PlayMouseOver;
			uiimageButton.OnMouseOut += this.ButtonMouseOut;
			base.Append(uiimageButton);
			num += 24f;
			this._buttonLabel = new UIText("", 1f, false);
			this._buttonLabel.VAlign = 1f;
			this._buttonLabel.Left.Set(num, 0f);
			this._buttonLabel.Top.Set(-3f, 0f);
			base.Append(this._buttonLabel);
			uiimageButton.SetSnapPoint("Import", orderInList, null, null);
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x006151A1 File Offset: 0x006133A1
		private void LoadTextures()
		{
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._workshopIconTexture = TextureAssets.Extra[243];
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x006151E0 File Offset: 0x006133E0
		private void InitializeAppearance()
		{
			this.Height.Set(96f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x005EB671 File Offset: 0x005E9871
		private void SetColorsToHovered()
		{
			this.BackgroundColor = new Color(73, 94, 171);
			this.BorderColor = new Color(89, 116, 213);
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x005EB69B File Offset: 0x005E989B
		private void SetColorsToNotHovered()
		{
			this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x0061521D File Offset: 0x0061341D
		private void PlayMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText(Language.GetTextValue("UI.Import"));
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x00615234 File Offset: 0x00613434
		private void ButtonMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			this._buttonLabel.SetText("");
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x00615248 File Offset: 0x00613448
		private void ImportButtonClick_ImportWorldToLocalFiles(UIMouseEvent evt, UIElement listeningElement)
		{
			if (listeningElement != evt.Target)
			{
				return;
			}
			if (!this._data.IsValid)
			{
				return;
			}
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Language.GetTextValue("Workshop.EnterNewNameForImportedWorld"), this._data.Name, new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedSettingName), new Action(this.GoBackHere), 0, true, 27);
			Main.MenuUI.SetState(state);
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x006152CC File Offset: 0x006134CC
		private void OnFinishedSettingName(string name)
		{
			string newDisplayName = name.Trim();
			if (SocialAPI.Workshop != null)
			{
				SocialAPI.Workshop.ImportDownloadedWorldToLocalSaves(this._data, newDisplayName, new Action(this.GoBackHere));
			}
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x00615304 File Offset: 0x00613504
		private void GoBackHere()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			Main.menuMode = 888;
			Main.MenuUI.SetState(this._ownerState);
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x00615338 File Offset: 0x00613538
		public override int CompareTo(object obj)
		{
			UIWorkshopImportWorldListItem uiworkshopImportWorldListItem = obj as UIWorkshopImportWorldListItem;
			if (uiworkshopImportWorldListItem != null)
			{
				return this._orderInList.CompareTo(uiworkshopImportWorldListItem._orderInList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x00615368 File Offset: 0x00613568
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColorsToHovered();
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x00615377 File Offset: 0x00613577
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x00615388 File Offset: 0x00613588
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width)
		{
			spriteBatch.Draw(this._innerPanelTexture.Value, position, new Rectangle?(new Rectangle(0, 0, 8, this._innerPanelTexture.Height())), Color.White);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + 8f, position.Y), new Rectangle?(new Rectangle(8, 0, 8, this._innerPanelTexture.Height())), Color.White, 0f, Vector2.Zero, new Vector2((width - 16f) / 8f, 1f), SpriteEffects.None, 0f);
			spriteBatch.Draw(this._innerPanelTexture.Value, new Vector2(position.X + width - 8f, position.Y), new Rectangle?(new Rectangle(16, 0, 8, this._innerPanelTexture.Height())), Color.White);
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x00615478 File Offset: 0x00613678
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
			if (text != null)
			{
				Utils.DrawBorderString(spriteBatch, text, new Vector2(num + 6f, dimensions.Y - 2f), color, 1f, 0f, 0f, -1);
			}
			spriteBatch.Draw(this._workshopIconTexture.Value, new Vector2(base.GetDimensions().X + base.GetDimensions().Width - (float)this._workshopIconTexture.Width() - 3f, base.GetDimensions().Y + 2f), new Rectangle?(this._workshopIconTexture.Frame(1, 1, 0, 0, 0, 0)), Color.White);
			spriteBatch.Draw(this._dividerTexture.Value, new Vector2(num, innerDimensions.Y + 21f), null, Color.White, 0f, Vector2.Zero, new Vector2((base.GetDimensions().X + base.GetDimensions().Width - num) / 8f, 1f), SpriteEffects.None, 0f);
			Vector2 vector = new Vector2(num + 6f, innerDimensions.Y + 29f);
			float num2 = 100f;
			float num3 = num2 - 6f;
			this.DrawPanel(spriteBatch, vector, num2);
			string text2 = "";
			Color white = Color.White;
			base.GetDifficulty(out text2, out white);
			float x = ChatManager.GetStringSize(FontAssets.MouseText.Value, text2, Vector2.One, -1f).X;
			float num4 = (x > num3) ? (num3 / x) : 1f;
			float x2 = num2 * 0.5f - x * num4 * 0.5f;
			Utils.DrawBorderString(spriteBatch, text2, vector + new Vector2(x2, 3f), white, num4, 0f, 0f, -1);
			vector.X += num2 + 5f;
			if (this._data._worldSizeName != null)
			{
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
			}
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

		// Token: 0x040069AC RID: 27052
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x040069AD RID: 27053
		private Asset<Texture2D> _workshopIconTexture;

		// Token: 0x040069AE RID: 27054
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x040069AF RID: 27055
		private UIElement _worldIcon;

		// Token: 0x040069B0 RID: 27056
		private UIText _buttonLabel;

		// Token: 0x040069B1 RID: 27057
		private int _orderInList;

		// Token: 0x040069B2 RID: 27058
		public UIState _ownerState;
	}
}
