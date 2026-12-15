using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200086B RID: 2155
	public class UICharacterNameButton : UIElement
	{
		// Token: 0x06004329 RID: 17193 RVA: 0x006443F4 File Offset: 0x006425F4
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

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600432A RID: 17194 RVA: 0x00644512 File Offset: 0x00642712
		public UIText TextValue
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x0064451A File Offset: 0x0064271A
		public UIText TitleValue
		{
			get
			{
				return this._title;
			}
		}

		// Token: 0x0600432C RID: 17196 RVA: 0x00644524 File Offset: 0x00642724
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

		// Token: 0x0600432D RID: 17197 RVA: 0x006445F4 File Offset: 0x006427F4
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

		// Token: 0x0600432E RID: 17198 RVA: 0x00644680 File Offset: 0x00642880
		public CalculatedStyle GetTextDimensions()
		{
			return this._text.GetDimensions();
		}

		// Token: 0x0600432F RID: 17199 RVA: 0x00644690 File Offset: 0x00642890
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

		// Token: 0x06004330 RID: 17200 RVA: 0x0064486F File Offset: 0x00642A6F
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);
		}

		// Token: 0x06004331 RID: 17201 RVA: 0x00644878 File Offset: 0x00642A78
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
		}

		// Token: 0x06004332 RID: 17202 RVA: 0x00644888 File Offset: 0x00642A88
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x04006E38 RID: 28216
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006E39 RID: 28217
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x04006E3A RID: 28218
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006E3B RID: 28219
		private bool _hovered;

		// Token: 0x04006E3C RID: 28220
		private bool _soundedHover;

		// Token: 0x04006E3D RID: 28221
		private readonly LocalizedText _textToShowWhenEmpty;

		// Token: 0x04006E3E RID: 28222
		private string actualContents;

		// Token: 0x04006E3F RID: 28223
		private UIText _text;

		// Token: 0x04006E40 RID: 28224
		private UIText _title;

		// Token: 0x04006E41 RID: 28225
		public readonly LocalizedText Description;

		// Token: 0x04006E42 RID: 28226
		public float DistanceFromTitleToOption = 20f;
	}
}
