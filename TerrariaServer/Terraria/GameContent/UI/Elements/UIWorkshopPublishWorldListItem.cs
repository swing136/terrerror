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
	// Token: 0x0200068E RID: 1678
	public class UIWorkshopPublishWorldListItem : AWorldListItem
	{
		// Token: 0x06003AF3 RID: 15091 RVA: 0x00615FF0 File Offset: 0x006141F0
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

		// Token: 0x06003AF4 RID: 15092 RVA: 0x00616129 File Offset: 0x00614329
		private void LoadTextures()
		{
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._workshopIconTexture = TextureAssets.Extra[243];
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x00616152 File Offset: 0x00614352
		private void InitializeAppearance()
		{
			this.Height.Set(82f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x005EB671 File Offset: 0x005E9871
		private void SetColorsToHovered()
		{
			this.BackgroundColor = new Color(73, 94, 171);
			this.BorderColor = new Color(89, 116, 213);
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x005EB69B File Offset: 0x005E989B
		private void SetColorsToNotHovered()
		{
			this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x0061618F File Offset: 0x0061438F
		private void PublishButtonClick_ImportWorldToLocalFiles(UIMouseEvent evt, UIElement listeningElement)
		{
			if (listeningElement != evt.Target)
			{
				return;
			}
			Main.MenuUI.SetState(new WorkshopPublishInfoStateForWorld(this._ownerState, this._data));
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x006161B8 File Offset: 0x006143B8
		public override int CompareTo(object obj)
		{
			UIWorkshopPublishWorldListItem uiworkshopPublishWorldListItem = obj as UIWorkshopPublishWorldListItem;
			if (uiworkshopPublishWorldListItem != null)
			{
				return this._orderInList.CompareTo(uiworkshopPublishWorldListItem._orderInList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x006161E8 File Offset: 0x006143E8
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColorsToHovered();
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x006161F7 File Offset: 0x006143F7
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColorsToNotHovered();
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x00616208 File Offset: 0x00614408
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width, float height)
		{
			Utils.DrawSplicedPanel(spriteBatch, this._innerPanelTexture.Value, (int)position.X, (int)position.Y, (int)width, (int)height, 10, 10, 10, 10, Color.White);
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x00616248 File Offset: 0x00614448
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

		// Token: 0x040069C0 RID: 27072
		private Asset<Texture2D> _workshopIconTexture;

		// Token: 0x040069C1 RID: 27073
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x040069C2 RID: 27074
		private UIElement _worldIcon;

		// Token: 0x040069C3 RID: 27075
		private UIElement _publishButton;

		// Token: 0x040069C4 RID: 27076
		private int _orderInList;

		// Token: 0x040069C5 RID: 27077
		private UIState _ownerState;
	}
}
