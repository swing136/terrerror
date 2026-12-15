using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI.States;
using Terraria.IO;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000864 RID: 2148
	public class UIWorkshopPublishResourcePackListItem : UIPanel
	{
		// Token: 0x060042EC RID: 17132 RVA: 0x006428C8 File Offset: 0x00640AC8
		public UIWorkshopPublishResourcePackListItem(UIState ownerState, ResourcePack data, int orderInList, bool canBePublished)
		{
			this._ownerState = ownerState;
			this._orderInList = orderInList;
			this._data = data;
			this._canPublish = canBePublished;
			this.LoadTextures();
			this.InitializeAppearance();
			UIElement uielement = new UIElement
			{
				Width = new StyleDimension(72f, 0f),
				Height = new StyleDimension(72f, 0f),
				Left = new StyleDimension(4f, 0f),
				VAlign = 0.5f
			};
			uielement.OnLeftDoubleClick += this.PublishButtonClick_ImportResourcePackToLocalFiles;
			UIImage element = new UIImage(data.Icon)
			{
				Width = new StyleDimension(-6f, 1f),
				Height = new StyleDimension(-6f, 1f),
				HAlign = 0.5f,
				VAlign = 0.5f,
				ScaleToFit = true,
				AllowResizingDimensions = false,
				IgnoresMouseInteraction = true
			};
			UIImage element2 = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/Achievement_Borders", 1))
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				IgnoresMouseInteraction = true
			};
			uielement.Append(element);
			uielement.Append(element2);
			base.Append(uielement);
			this._iconArea = uielement;
			this._publishButton = new UIIconTextButton(Language.GetText("Workshop.Publish"), Color.White, "Images/UI/Workshop/Publish", 1f, 0.5f, 10f);
			this._publishButton.HAlign = 1f;
			this._publishButton.VAlign = 1f;
			this._publishButton.OnLeftClick += this.PublishButtonClick_ImportResourcePackToLocalFiles;
			base.OnLeftDoubleClick += this.PublishButtonClick_ImportResourcePackToLocalFiles;
			base.Append(this._publishButton);
			this._publishButton.SetSnapPoint("Publish", orderInList, null, null);
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x00642AC4 File Offset: 0x00640CC4
		private void LoadTextures()
		{
			this._dividerTexture = Main.Assets.Request<Texture2D>("Images/UI/Divider", 1);
			this._innerPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/InnerPanelBackground", 1);
			this._iconBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/Achievement_Borders", 1);
			this._workshopIconTexture = TextureAssets.Extra[243];
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x00642B24 File Offset: 0x00640D24
		private void InitializeAppearance()
		{
			this.Height.Set(82f, 0f);
			this.Width.Set(0f, 1f);
			base.SetPadding(6f);
			this.SetColorsToNotHovered();
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x00642B64 File Offset: 0x00640D64
		private void SetColorsToHovered()
		{
			this.BackgroundColor = new Color(73, 94, 171);
			this.BorderColor = new Color(89, 116, 213);
			if (!this._canPublish)
			{
				this.BorderColor = new Color(150, 150, 150) * 1f;
				this.BackgroundColor = Color.Lerp(this.BackgroundColor, new Color(120, 120, 120), 0.5f) * 1f;
			}
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x00642BF0 File Offset: 0x00640DF0
		private void SetColorsToNotHovered()
		{
			this.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this.BorderColor = new Color(89, 116, 213) * 0.7f;
			if (!this._canPublish)
			{
				this.BorderColor = new Color(127, 127, 127) * 0.7f;
				this.BackgroundColor = Color.Lerp(new Color(63, 82, 151), new Color(80, 80, 80), 0.5f) * 0.7f;
			}
		}

		// Token: 0x060042F1 RID: 17137 RVA: 0x00642C8F File Offset: 0x00640E8F
		private void PublishButtonClick_ImportResourcePackToLocalFiles(UIMouseEvent evt, UIElement listeningElement)
		{
			if (listeningElement != evt.Target)
			{
				return;
			}
			if (this.TryMovingToRejectionMenuIfNeeded())
			{
				return;
			}
			Main.MenuUI.SetState(new WorkshopPublishInfoStateForResourcePack(this._ownerState, this._data));
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x00642CC0 File Offset: 0x00640EC0
		private bool TryMovingToRejectionMenuIfNeeded()
		{
			if (!this._canPublish)
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				Main.instance.RejectionMenuInfo = new RejectionMenuInfo
				{
					TextToShow = Language.GetTextValue("Workshop.ReportIssue_CannotPublishZips"),
					ExitAction = new ReturnFromRejectionMenuAction(this.RejectionMenuExitAction)
				};
				Main.menuMode = 1000001;
				return true;
			}
			return false;
		}

		// Token: 0x060042F3 RID: 17139 RVA: 0x00642D28 File Offset: 0x00640F28
		private void RejectionMenuExitAction()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			if (this._ownerState == null)
			{
				Main.menuMode = 0;
				return;
			}
			Main.menuMode = 888;
			Main.MenuUI.SetState(this._ownerState);
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x00642D68 File Offset: 0x00640F68
		public override int CompareTo(object obj)
		{
			UIWorkshopPublishResourcePackListItem uiworkshopPublishResourcePackListItem = obj as UIWorkshopPublishResourcePackListItem;
			if (uiworkshopPublishResourcePackListItem != null)
			{
				return this._orderInList.CompareTo(uiworkshopPublishResourcePackListItem._orderInList);
			}
			return base.CompareTo(obj);
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x00642D98 File Offset: 0x00640F98
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColorsToHovered();
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x00642DA7 File Offset: 0x00640FA7
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColorsToNotHovered();
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x00642DB8 File Offset: 0x00640FB8
		private void DrawPanel(SpriteBatch spriteBatch, Vector2 position, float width, float height)
		{
			Utils.DrawSplicedPanel(spriteBatch, this._innerPanelTexture.Value, (int)position.X, (int)position.Y, (int)width, (int)height, 10, 10, 10, 10, Color.White);
		}

		// Token: 0x060042F8 RID: 17144 RVA: 0x00642DF8 File Offset: 0x00640FF8
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			base.DrawSelf(spriteBatch);
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			CalculatedStyle dimensions = this._iconArea.GetDimensions();
			float num = dimensions.X + dimensions.Width;
			Color white = Color.White;
			Utils.DrawBorderString(spriteBatch, this._data.Name, new Vector2(num + 8f, innerDimensions.Y + 3f), white, 1f, 0f, 0f, -1);
			float num2 = (innerDimensions.Width - 22f - dimensions.Width - this._publishButton.GetDimensions().Width) / 2f;
			float height = this._publishButton.GetDimensions().Height;
			Vector2 vector = new Vector2(num + 8f, innerDimensions.Y + innerDimensions.Height - height);
			float num3 = num2;
			this.DrawPanel(spriteBatch, vector, num3, height);
			string textValue = Language.GetTextValue("UI.Author", this._data.Author);
			Color white2 = Color.White;
			Vector2 vector2 = FontAssets.MouseText.Value.MeasureString(textValue);
			float x = vector2.X;
			float y = vector2.Y;
			float x2 = num3 * 0.5f - x * 0.5f;
			float num4 = height * 0.5f - y * 0.5f;
			Utils.DrawBorderString(spriteBatch, textValue, vector + new Vector2(x2, num4 + 3f), white2, 1f, 0f, 0f, -1);
			vector.X += num3 + 5f;
			float num5 = num2;
			this.DrawPanel(spriteBatch, vector, num5, height);
			string textValue2 = Language.GetTextValue("UI.Version", this._data.Version.GetFormattedVersion());
			Color white3 = Color.White;
			Vector2 vector3 = FontAssets.MouseText.Value.MeasureString(textValue2);
			float x3 = vector3.X;
			float y2 = vector3.Y;
			float x4 = num5 * 0.5f - x3 * 0.5f;
			float num6 = height * 0.5f - y2 * 0.5f;
			Utils.DrawBorderString(spriteBatch, textValue2, vector + new Vector2(x4, num6 + 3f), white3, 1f, 0f, 0f, -1);
			vector.X += num5 + 5f;
		}

		// Token: 0x04006DEF RID: 28143
		private ResourcePack _data;

		// Token: 0x04006DF0 RID: 28144
		private Asset<Texture2D> _dividerTexture;

		// Token: 0x04006DF1 RID: 28145
		private Asset<Texture2D> _workshopIconTexture;

		// Token: 0x04006DF2 RID: 28146
		private Asset<Texture2D> _iconBorderTexture;

		// Token: 0x04006DF3 RID: 28147
		private Asset<Texture2D> _innerPanelTexture;

		// Token: 0x04006DF4 RID: 28148
		private UIElement _iconArea;

		// Token: 0x04006DF5 RID: 28149
		private UIElement _publishButton;

		// Token: 0x04006DF6 RID: 28150
		private int _orderInList;

		// Token: 0x04006DF7 RID: 28151
		private UIState _ownerState;

		// Token: 0x04006DF8 RID: 28152
		private const int ICON_SIZE = 64;

		// Token: 0x04006DF9 RID: 28153
		private const int ICON_BORDER_PADDING = 4;

		// Token: 0x04006DFA RID: 28154
		private const int HEIGHT_FLUFF = 10;

		// Token: 0x04006DFB RID: 28155
		private bool _canPublish;
	}
}
