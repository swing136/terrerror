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
	// Token: 0x0200086A RID: 2154
	public class GroupOptionButton<T> : UIElement, IGroupOptionButton
	{
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06004313 RID: 17171 RVA: 0x00643E58 File Offset: 0x00642058
		public T OptionValue
		{
			get
			{
				return this._myOption;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06004314 RID: 17172 RVA: 0x00643E60 File Offset: 0x00642060
		public bool IsSelected
		{
			get
			{
				return EqualityComparer<T>.Default.Equals(this._currentOption, this._myOption);
			}
		}

		// Token: 0x06004315 RID: 17173 RVA: 0x00643E78 File Offset: 0x00642078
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

		// Token: 0x06004316 RID: 17174 RVA: 0x00643FE4 File Offset: 0x006421E4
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

		// Token: 0x06004317 RID: 17175 RVA: 0x00644060 File Offset: 0x00642260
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

		// Token: 0x06004318 RID: 17176 RVA: 0x006440F5 File Offset: 0x006422F5
		public void SetCurrentOption(T option)
		{
			this._currentOption = option;
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06004319 RID: 17177 RVA: 0x006440FE File Offset: 0x006422FE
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

		// Token: 0x0600431A RID: 17178 RVA: 0x00644115 File Offset: 0x00642315
		public void SetIcon(string iconTexturePath)
		{
			if (iconTexturePath != null)
			{
				this._iconTexture = Main.Assets.Request<Texture2D>(iconTexturePath, 1);
				return;
			}
			this._iconTexture = null;
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x00644134 File Offset: 0x00642334
		public void SetIconFrame(Rectangle region)
		{
			this._iconFrame = new Rectangle?(region);
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600431C RID: 17180 RVA: 0x00644142 File Offset: 0x00642342
		// (set) Token: 0x0600431D RID: 17181 RVA: 0x0064414A File Offset: 0x0064234A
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

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600431E RID: 17182 RVA: 0x00644153 File Offset: 0x00642353
		// (set) Token: 0x0600431F RID: 17183 RVA: 0x0064415B File Offset: 0x0064235B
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

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06004320 RID: 17184 RVA: 0x00644164 File Offset: 0x00642364
		// (set) Token: 0x06004321 RID: 17185 RVA: 0x0064416C File Offset: 0x0064236C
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

		// Token: 0x06004322 RID: 17186 RVA: 0x00644178 File Offset: 0x00642378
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

		// Token: 0x06004323 RID: 17187 RVA: 0x0063D409 File Offset: 0x0063B609
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.LeftMouseDown(evt);
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x00644393 File Offset: 0x00642593
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this._hovered = true;
		}

		// Token: 0x06004325 RID: 17189 RVA: 0x006443A3 File Offset: 0x006425A3
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x06004326 RID: 17190 RVA: 0x006443B3 File Offset: 0x006425B3
		public void SetColor(Color color, float opacity)
		{
			this._color = color;
			this._opacity = opacity;
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x006443C3 File Offset: 0x006425C3
		public void SetColorsBasedOnSelectionState(Color pickedColor, Color unpickedColor, float opacityPicked, float opacityNotPicked)
		{
			this._UseOverrideColors = true;
			this._overridePickedColor = pickedColor;
			this._overrideUnpickedColor = unpickedColor;
			this._overrideOpacityPicked = opacityPicked;
			this._overrideOpacityUnpicked = opacityNotPicked;
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x006443E9 File Offset: 0x006425E9
		public void SetBorderColor(Color color)
		{
			this._borderColor = color;
		}

		// Token: 0x04006E1E RID: 28190
		private T _currentOption;

		// Token: 0x04006E1F RID: 28191
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006E20 RID: 28192
		private readonly Asset<Texture2D> _selectedBorderTexture;

		// Token: 0x04006E21 RID: 28193
		private readonly Asset<Texture2D> _hoveredBorderTexture;

		// Token: 0x04006E22 RID: 28194
		private Asset<Texture2D> _iconTexture;

		// Token: 0x04006E23 RID: 28195
		private readonly T _myOption;

		// Token: 0x04006E24 RID: 28196
		private Color _color;

		// Token: 0x04006E25 RID: 28197
		private Color _borderColor;

		// Token: 0x04006E26 RID: 28198
		public float FadeFromBlack = 1f;

		// Token: 0x04006E27 RID: 28199
		public int InnerHighlightRim = 7;

		// Token: 0x04006E28 RID: 28200
		private float _whiteLerp = 0.7f;

		// Token: 0x04006E29 RID: 28201
		private float _opacity = 0.7f;

		// Token: 0x04006E2A RID: 28202
		private bool _hovered;

		// Token: 0x04006E2B RID: 28203
		private bool _soundedHover;

		// Token: 0x04006E2C RID: 28204
		public bool ShowHighlightWhenSelected = true;

		// Token: 0x04006E2D RID: 28205
		private bool _UseOverrideColors;

		// Token: 0x04006E2E RID: 28206
		private Color _overrideUnpickedColor = Color.White;

		// Token: 0x04006E2F RID: 28207
		private Color _overridePickedColor = Color.White;

		// Token: 0x04006E30 RID: 28208
		private float _overrideOpacityPicked;

		// Token: 0x04006E31 RID: 28209
		private float _overrideOpacityUnpicked;

		// Token: 0x04006E32 RID: 28210
		public readonly LocalizedText Description;

		// Token: 0x04006E33 RID: 28211
		private UIText _title;

		// Token: 0x04006E34 RID: 28212
		private float _iconScale = 1f;

		// Token: 0x04006E35 RID: 28213
		private Vector2 _iconOffset;

		// Token: 0x04006E36 RID: 28214
		private Rectangle? _iconFrame;

		// Token: 0x04006E37 RID: 28215
		private Color _iconColor = Color.White;
	}
}
