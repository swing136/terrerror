using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200065B RID: 1627
	public class GroupOptionButton<T> : UIElement, IGroupOptionButton
	{
		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600399E RID: 14750 RVA: 0x0060DB04 File Offset: 0x0060BD04
		public T OptionValue
		{
			get
			{
				return this._myOption;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600399F RID: 14751 RVA: 0x0060DB0C File Offset: 0x0060BD0C
		public bool IsSelected
		{
			get
			{
				return EqualityComparer<T>.Default.Equals(this._currentOption, this._myOption);
			}
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x0060DB24 File Offset: 0x0060BD24
		public GroupOptionButton(T option, LocalizedText title, LocalizedText description, Color textColor, string iconTexturePath, float textSize = 1f, float titleAlignmentX = 0.5f, float titleWidthReduction = 10f)
		{
			this._borderColor = Color.White;
			this._currentOption = option;
			this._myOption = option;
			this.Description = description;
			this.Width = StyleDimension.FromPixels(44f);
			this.Height = StyleDimension.FromPixels(34f);
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale", 1);
			this._selectedBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			this._hoveredBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
			if (iconTexturePath != null)
			{
				this._iconTexture = Main.Assets.Request<Texture2D>(iconTexturePath, 1);
			}
			this._color = Colors.InventoryDefaultColor;
			if (title != null)
			{
				UIText uitext = new UIText(title, textSize, false)
				{
					HAlign = titleAlignmentX,
					VAlign = 0.5f,
					Width = StyleDimension.FromPixelsAndPercent(-titleWidthReduction, 1f),
					Top = StyleDimension.FromPixels(0f)
				};
				uitext.TextColor = textColor;
				base.Append(uitext);
				this._title = uitext;
			}
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x0060DC90 File Offset: 0x0060BE90
		public void SetText(LocalizedText text, float textSize, Color color)
		{
			if (this._title != null)
			{
				this._title.Remove();
			}
			UIText uitext = new UIText(text, textSize, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPixelsAndPercent(-10f, 1f),
				Top = StyleDimension.FromPixels(0f)
			};
			uitext.TextColor = color;
			base.Append(uitext);
			this._title = uitext;
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x0060DD0C File Offset: 0x0060BF0C
		public void SetTextWithoutLocalization(string text, float textSize, Color color, float hAlign, float left)
		{
			if (this._title != null)
			{
				this._title.Remove();
			}
			UIText uitext = new UIText(text, textSize, false)
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPixelsAndPercent(-10f, 1f),
				Top = StyleDimension.FromPixels(0f),
				IgnoresMouseInteraction = true
			};
			uitext.TextOriginX = hAlign;
			uitext.Left.Pixels = left;
			uitext.TextColor = color;
			base.Append(uitext);
			this._title = uitext;
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x0060DDA1 File Offset: 0x0060BFA1
		public void SetCurrentOption(T option)
		{
			this._currentOption = option;
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x0060DDAA File Offset: 0x0060BFAA
		public Texture2D Icon
		{
			get
			{
				if (this._iconTexture == null)
				{
					return null;
				}
				return this._iconTexture.Value;
			}
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x0060DDC1 File Offset: 0x0060BFC1
		public void SetIcon(string iconTexturePath)
		{
			if (iconTexturePath != null)
			{
				this._iconTexture = Main.Assets.Request<Texture2D>(iconTexturePath, 1);
				return;
			}
			this._iconTexture = null;
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x0060DDE0 File Offset: 0x0060BFE0
		public void SetIconFrame(Rectangle region)
		{
			this._iconFrame = new Rectangle?(region);
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060039A7 RID: 14759 RVA: 0x0060DDEE File Offset: 0x0060BFEE
		// (set) Token: 0x060039A8 RID: 14760 RVA: 0x0060DDF6 File Offset: 0x0060BFF6
		public float IconScale
		{
			get
			{
				return this._iconScale;
			}
			set
			{
				this._iconScale = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060039A9 RID: 14761 RVA: 0x0060DDFF File Offset: 0x0060BFFF
		// (set) Token: 0x060039AA RID: 14762 RVA: 0x0060DE07 File Offset: 0x0060C007
		public Vector2 IconOffset
		{
			get
			{
				return this._iconOffset;
			}
			set
			{
				this._iconOffset = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060039AB RID: 14763 RVA: 0x0060DE10 File Offset: 0x0060C010
		// (set) Token: 0x060039AC RID: 14764 RVA: 0x0060DE18 File Offset: 0x0060C018
		public Color IconColor
		{
			get
			{
				return this._iconColor;
			}
			set
			{
				this._iconColor = value;
			}
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x0060DE24 File Offset: 0x0060C024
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
			Color color = this._color;
			float scale = this._opacity;
			bool isSelected = this.IsSelected;
			if (this._UseOverrideColors)
			{
				color = (isSelected ? this._overridePickedColor : this._overrideUnpickedColor);
				scale = (isSelected ? this._overrideOpacityPicked : this._overrideOpacityUnpicked);
			}
			Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.Lerp(Color.Black, color, this.FadeFromBlack) * scale);
			if (isSelected && this.ShowHighlightWhenSelected)
			{
				Utils.DrawSplicedPanel(spriteBatch, this._selectedBorderTexture.Value, (int)dimensions.X + this.InnerHighlightRim, (int)dimensions.Y + this.InnerHighlightRim, (int)dimensions.Width - this.InnerHighlightRim * 2, (int)dimensions.Height - this.InnerHighlightRim * 2, 10, 10, 10, 10, Color.Lerp(color, Color.White, this._whiteLerp) * scale);
			}
			if (this._hovered)
			{
				Utils.DrawSplicedPanel(spriteBatch, this._hoveredBorderTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, this._borderColor);
			}
			if (this._iconTexture != null)
			{
				Color color2 = this.IconColor;
				if (!this._hovered && !isSelected)
				{
					color2 = Color.Lerp(color, color2, this._whiteLerp) * scale;
				}
				spriteBatch.Draw(this._iconTexture.Value, new Vector2(dimensions.X + 1f, dimensions.Y + 1f) + this._iconOffset, this._iconFrame, color2, 0f, Vector2.Zero, this._iconScale, SpriteEffects.None, 0f);
			}
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x0060E03F File Offset: 0x0060C23F
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.LeftMouseDown(evt);
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x0060E05D File Offset: 0x0060C25D
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x0060E06D File Offset: 0x0060C26D
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x0060E07D File Offset: 0x0060C27D
		public void SetColor(Color color, float opacity)
		{
			this._color = color;
			this._opacity = opacity;
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x0060E08D File Offset: 0x0060C28D
		public void SetColorsBasedOnSelectionState(Color pickedColor, Color unpickedColor, float opacityPicked, float opacityNotPicked)
		{
			this._UseOverrideColors = true;
			this._overridePickedColor = pickedColor;
			this._overrideUnpickedColor = unpickedColor;
			this._overrideOpacityPicked = opacityPicked;
			this._overrideOpacityUnpicked = opacityNotPicked;
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x0060E0B3 File Offset: 0x0060C2B3
		public void SetBorderColor(Color color)
		{
			this._borderColor = color;
		}

		// Token: 0x040068AA RID: 26794
		private T _currentOption;

		// Token: 0x040068AB RID: 26795
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x040068AC RID: 26796
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x040068AD RID: 26797
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x040068AE RID: 26798
		private Asset<Texture2D> _iconTexture;

		// Token: 0x040068AF RID: 26799
		private readonly T _myOption;

		// Token: 0x040068B0 RID: 26800
		private Color _color;

		// Token: 0x040068B1 RID: 26801
		private Color _borderColor;

		// Token: 0x040068B2 RID: 26802
		public float FadeFromBlack = 1f;

		// Token: 0x040068B3 RID: 26803
		public int InnerHighlightRim = 7;

		// Token: 0x040068B4 RID: 26804
		private float _whiteLerp = 0.7f;

		// Token: 0x040068B5 RID: 26805
		private float _opacity = 0.7f;

		// Token: 0x040068B6 RID: 26806
		private bool _hovered;

		// Token: 0x040068B7 RID: 26807
		private bool _soundedHover;

		// Token: 0x040068B8 RID: 26808
		public bool ShowHighlightWhenSelected = true;

		// Token: 0x040068B9 RID: 26809
		private bool _UseOverrideColors;

		// Token: 0x040068BA RID: 26810
		private Color _overrideUnpickedColor = Color.White;

		// Token: 0x040068BB RID: 26811
		private Color _overridePickedColor = Color.White;

		// Token: 0x040068BC RID: 26812
		private float _overrideOpacityPicked;

		// Token: 0x040068BD RID: 26813
		private float _overrideOpacityUnpicked;

		// Token: 0x040068BE RID: 26814
		public readonly LocalizedText Description;

		// Token: 0x040068BF RID: 26815
		private UIText _title;

		// Token: 0x040068C0 RID: 26816
		private float _iconScale = 1f;

		// Token: 0x040068C1 RID: 26817
		private Vector2 _iconOffset;

		// Token: 0x040068C2 RID: 26818
		private Rectangle? _iconFrame;

		// Token: 0x040068C3 RID: 26819
		private Color _iconColor = Color.White;
	}
}
