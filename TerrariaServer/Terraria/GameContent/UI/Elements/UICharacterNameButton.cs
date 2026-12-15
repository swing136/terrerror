using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000672 RID: 1650
	public class UICharacterNameButton : UIElement
	{
		// Token: 0x06003A23 RID: 14883 RVA: 0x00610C64 File Offset: 0x0060EE64
		public UICharacterNameButton(LocalizedText titleText, LocalizedText emptyContentText, LocalizedText description = null)
		{
			this.Width = StyleDimension.FromPixels(400f);
			this.Height = StyleDimension.FromPixels(40f);
			this.Description = description;
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanel", 1);
			this._selectedBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
			this._textToShowWhenEmpty = emptyContentText;
			float textScale = 1f;
			UIText uitext = new UIText(titleText, textScale, false)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = StyleDimension.FromPixels(10f)
			};
			base.Append(uitext);
			this._title = uitext;
			UIText uitext2 = new UIText(Language.GetText("UI.PlayerNameSlot"), textScale, false)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Left = StyleDimension.FromPixels(150f)
			};
			base.Append(uitext2);
			this._text = uitext2;
			this.SetContents(null);
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06003A24 RID: 14884 RVA: 0x00610D82 File Offset: 0x0060EF82
		public UIText TextValue
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06003A25 RID: 14885 RVA: 0x00610D8A File Offset: 0x0060EF8A
		public UIText TitleValue
		{
			get
			{
				return this._title;
			}
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x00610D94 File Offset: 0x0060EF94
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._hovered)
			{
				if (!this._soundedHover)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				this._soundedHover = true;
			}
			else
			{
				this._soundedHover = false;
			}
			CalculatedStyle dimensions = base.GetDimensions();
			Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.White * 0.5f);
			if (this._hovered)
			{
				Utils.DrawSplicedPanel(spriteBatch, this._hoveredBorderTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.White);
			}
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x00610E64 File Offset: 0x0060F064
		public void SetContents(string name)
		{
			this.actualContents = name;
			if (string.IsNullOrEmpty(this.actualContents))
			{
				this._text.TextColor = Color.Gray;
				this._text.SetText(this._textToShowWhenEmpty);
			}
			else
			{
				this._text.TextColor = Color.White;
				this._text.SetText(this.actualContents);
			}
			this._text.Left = StyleDimension.FromPixels(this._title.GetInnerDimensions().Width + this.DistanceFromTitleToOption);
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x00610EF0 File Offset: 0x0060F0F0
		public CalculatedStyle GetTextDimensions()
		{
			return this._text.GetDimensions();
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x00610F00 File Offset: 0x0060F100
		public void TrimDisplayIfOverElementDimensions(int padding)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Point point = new Point((int)dimensions.X, (int)dimensions.Y);
			Point point2 = new Point(point.X + (int)dimensions.Width, point.Y + (int)dimensions.Height);
			Rectangle rectangle = new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
			CalculatedStyle dimensions2 = this._text.GetDimensions();
			Point point3 = new Point((int)dimensions2.X, (int)dimensions2.Y);
			Point point4 = new Point(point3.X + (int)dimensions2.Width, point3.Y + (int)dimensions2.Height);
			Rectangle rectangle2 = new Rectangle(point3.X, point3.Y, point4.X - point3.X, point4.Y - point3.Y);
			bool flag = false;
			while (rectangle2.Right > rectangle.Right - padding)
			{
				this._text.SetText(Utils.TrimLastCharacter(this._text.Text));
				flag = true;
				this.RecalculateChildren();
				dimensions2 = this._text.GetDimensions();
				point3 = new Point((int)dimensions2.X, (int)dimensions2.Y);
				point4 = new Point(point3.X + (int)dimensions2.Width, point3.Y + (int)dimensions2.Height);
				rectangle2 = new Rectangle(point3.X, point3.Y, point4.X - point3.X, point4.Y - point3.Y);
			}
			if (flag)
			{
				this._text.SetText(Utils.TrimLastCharacter(this._text.Text) + "…");
			}
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x006110DF File Offset: 0x0060F2DF
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x006110E8 File Offset: 0x0060F2E8
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x006110F8 File Offset: 0x0060F2F8
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x0400690F RID: 26895
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006910 RID: 26896
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x04006911 RID: 26897
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006912 RID: 26898
		private bool _hovered;

		// Token: 0x04006913 RID: 26899
		private bool _soundedHover;

		// Token: 0x04006914 RID: 26900
		private readonly LocalizedText _textToShowWhenEmpty;

		// Token: 0x04006915 RID: 26901
		private string actualContents;

		// Token: 0x04006916 RID: 26902
		private UIText _text;

		// Token: 0x04006917 RID: 26903
		private UIText _title;

		// Token: 0x04006918 RID: 26904
		public readonly LocalizedText Description;

		// Token: 0x04006919 RID: 26905
		public float DistanceFromTitleToOption = 20f;
	}
}
