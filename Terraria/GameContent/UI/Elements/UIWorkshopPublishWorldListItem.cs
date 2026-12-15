using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.States;
using Terraria.IO;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000865 RID: 2149
	public class UIWorkshopPublishWorldListItem : AWorldListItem
	{
		// Token: 0x060042F9 RID: 17145 RVA: 0x00643040 File Offset: 0x00641240
		public UIWorkshopPublishWorldListItem(UIState ownerState, WorldFileData data, int orderInList)
		{
			this._ownerState = ownerState;
			this._orderInList = orderInList;
			this._data = data;
			this.LoadTextures();
			this.InitializeAppearance();
			this._worldIcon = base.GetIconElement();
			this._worldIcon.Left.Set(4f, 0f);
			this._worldIcon.VAlign = 0.5f;
			this._worldIcon.OnLeftDoubleClick += this.PublishButtonClick_ImportWorldToLocalFiles;
			base.Append(this._worldIcon);
			this._publishButton = new UIIconTextButton(Language.GetText("Workshop.Publish"), Color.White, "Images/UI/Workshop/Publish", 1f, 0.5f, 10f);
			this._publishButton.HAlign = 1f;
			this._publishButton.VAlign = 1f;
			this._publishButton.OnLeftClick += this.PublishButtonClick_ImportWorldToLocalFiles;
			base.OnLeftDoubleClick += this.PublishButtonClick_ImportWorldToLocalFiles;
			base.Append(this._publishButton);
			this._publishButton.SetSnapPoint("Publish", orderInList, null, null);
		}

		// Token: 0x060042FA RID: 17146 RVA: 0x00643179 File Offset: 0x00641379
		private void LoadTextures()
		{
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._workshopIconTexture = TextureAssets.Extra[243];
		}

		// Token: 0x060042FB RID: 17147 RVA: 0x006431A2 File Offset: 0x006413A2
		private void InitializeAppearance()
		{
			this.Height.Set(82f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.SetColorsToNotHovered();
		}

		// Token: 0x060042FC RID: 17148 RVA: 0x00613BC9 File Offset: 0x00611DC9
		private void SetColorsToHovered()
		{
			this.BackgroundColor = new Color(73, 94, 171);
			this.BorderColor = new Color(89, 116, 213);
		}

		// Token: 0x060042FD RID: 17149 RVA: 0x00613BF3 File Offset: 0x00611DF3
		private void SetColorsToNotHovered()
		{
			this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
		}

		// Token: 0x060042FE RID: 17150 RVA: 0x006431DF File Offset: 0x006413DF
		private void PublishButtonClick_ImportWorldToLocalFiles(UIMouseEvent evt, UIElement listeningElement)
		{
			if (listeningElement != evt.Target)
			{
				return;
			}
			Main.MenuUI.SetState(new WorkshopPublishInfoStateForWorld(this._ownerState, this._data));
		}

		// Token: 0x060042FF RID: 17151 RVA: 0x00643208 File Offset: 0x00641408
		public override int CompareTo(object obj)
		{
			UIWorkshopPublishWorldListItem uiworkshopPublishWorldListItem = obj as UIWorkshopPublishWorldListItem;
			if (uiworkshopPublishWorldListItem != null)
			{
				return this._orderInList.CompareTo(uiworkshopPublishWorldListItem._orderInList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x06004300 RID: 17152 RVA: 0x00643238 File Offset: 0x00641438
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColorsToHovered();
		}

		// Token: 0x06004301 RID: 17153 RVA: 0x00643247 File Offset: 0x00641447
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06004302 RID: 17154 RVA: 0x00643258 File Offset: 0x00641458
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width, float height)
		{
			Utils.DrawSplicedPanel(spriteBatch, this._innerPanelTexture.Value, (int)position.X, (int)position.Y, (int)width, (int)height, 10, 10, 10, 10, Color.White);
		}

		// Token: 0x06004303 RID: 17155 RVA: 0x00643298 File Offset: 0x00641498
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			CalculatedStyle dimensions = this._worldIcon.GetDimensions();
			float num = dimensions.X + dimensions.Width;
			Color color = this._data.IsValid ? Color.White : Color.Gray;
			string worldName = this._data.GetWorldName(true);
			Utils.DrawBorderString(spriteBatch, worldName, new Vector2(num + 6f, innerDimensions.Y + 3f), color, 1f, 0f, 0f, -1);
			float num2 = (innerDimensions.Width - 22f - dimensions.Width - this._publishButton.GetDimensions().Width) / 2f;
			float height = this._publishButton.GetDimensions().Height;
			Vector2 vector = new Vector2(num + 6f, innerDimensions.Y + innerDimensions.Height - height);
			float num3 = num2;
			float num4 = num3 - 6f;
			this.DrawPanel(spriteBatch, vector, num3, height);
			string text = "";
			Color white = Color.White;
			base.GetDifficulty(out text, out white);
			Vector2 stringSize = ChatManager.GetStringSize(FontAssets.MouseText.Value, text, Vector2.One, -1f);
			float x = stringSize.X;
			float y = stringSize.Y;
			float num5 = (x > num4) ? (num4 / x) : 1f;
			float x2 = num3 * 0.5f - x * num5 * 0.5f;
			float num6 = height * 0.5f - y * num5 * 0.5f;
			Utils.DrawBorderString(spriteBatch, text, vector + new Vector2(x2, num6 + 3f), white, num5, 0f, 0f, -1);
			vector.X += num3 + 5f;
			float num7 = num2;
			if (!GameCulture.FromCultureName(GameCulture.CultureName.English).IsActive)
			{
				num7 += 40f;
			}
			this.DrawPanel(spriteBatch, vector, num7, height);
			string textValue = Language.GetTextValue("UI.WorldSizeFormat", this._data.WorldSizeName);
			Vector2 vector2 = FontAssets.MouseText.Value.MeasureString(textValue);
			float x3 = vector2.X;
			float y2 = vector2.Y;
			float x4 = num7 * 0.5f - x3 * 0.5f;
			float num8 = height * 0.5f - y2 * 0.5f;
			Utils.DrawBorderString(spriteBatch, textValue, vector + new Vector2(x4, num8 + 3f), Color.White, 1f, 0f, 0f, -1);
			vector.X += num7 + 5f;
		}

		// Token: 0x04006DFC RID: 28156
		private Asset<Texture2D> _workshopIconTexture;

		// Token: 0x04006DFD RID: 28157
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006DFE RID: 28158
		private UIElement _worldIcon;

		// Token: 0x04006DFF RID: 28159
		private UIElement _publishButton;

		// Token: 0x04006E00 RID: 28160
		private int _orderInList;

		// Token: 0x04006E01 RID: 28161
		private UIState _ownerState;
	}
}
