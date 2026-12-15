using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200067F RID: 1663
	public class UIIconTextButton : UIElement
	{
		// Token: 0x06003A83 RID: 14979 RVA: 0x00613570 File Offset: 0x00611770
		public UIIconTextButton(LocalizedText title, Color textColor, string iconTexturePath, float textSize = 1f, float titleAlignmentX = 0.5f, float titleWidthReduction = 10f)
		{
			this.Width = StyleDimension.FromPixels(44f);
			this.Height = StyleDimension.FromPixels(34f);
			this._hoverColor = Color.White;
			this._BasePanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/PanelGrayscale", 1);
			this._hoveredTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			if (iconTexturePath != null)
			{
				this._iconTexture = Main.Assets.Request<Texture2D>(iconTexturePath, 1);
			}
			this.SetColor(Color.Lerp(Color.Black, Colors.InventoryDefaultColor, this.FadeFromBlack), 1f);
			if (title != null)
			{
				this.SetText(title, textSize, textColor);
			}
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x00613640 File Offset: 0x00611840
		public void SetText(LocalizedText text, float textSize, Color color)
		{
			if (this._title != null)
			{
				this._title.Remove();
			}
			UIText uitext = new UIText(text, textSize, false)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Top = StyleDimension.FromPixels(0f),
				Left = StyleDimension.FromPixelsAndPercent(10f, 0f),
				IgnoresMouseInteraction = true
			};
			uitext.TextColor = color;
			base.Append(uitext);
			this._title = uitext;
			if (this._iconTexture != null)
			{
				this.Width.Set(this._title.GetDimensions().Width + (float)this._iconTexture.Width() + 26f, 0f);
				this.Height.Set(Math.Max(this._title.GetDimensions().Height, (float)this._iconTexture.Height()) + 16f, 0f);
			}
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x00613734 File Offset: 0x00611934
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
			float opacity = this._opacity;
			Utils.DrawSplicedPanel(spriteBatch, this._BasePanelTexture.Value, (int)dimensions.X, (int)dimensions.Y, (int)dimensions.Width, (int)dimensions.Height, 10, 10, 10, 10, Color.Lerp(Color.Black, color, this.FadeFromBlack) * opacity);
			if (this._iconTexture != null)
			{
				Color color2 = Color.Lerp(color, Color.White, this._whiteLerp) * opacity;
				spriteBatch.Draw(this._iconTexture.Value, new Vector2(dimensions.X + dimensions.Width - (float)this._iconTexture.Width() - 5f, dimensions.Center().Y - (float)(this._iconTexture.Height() / 2)), color2);
			}
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x0060E03F File Offset: 0x0060C23F
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.LeftMouseDown(evt);
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x00613849 File Offset: 0x00611A49
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColor(Color.Lerp(Colors.InventoryDefaultColor, Color.White, this._whiteLerp), 0.7f);
			this._hovered = true;
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x00613879 File Offset: 0x00611A79
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColor(Color.Lerp(Color.Black, Colors.InventoryDefaultColor, this.FadeFromBlack), 1f);
			this._hovered = false;
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x006138A9 File Offset: 0x00611AA9
		public void SetColor(Color color, float opacity)
		{
			this._color = color;
			this._opacity = opacity;
		}

		// Token: 0x06003A8A RID: 14986 RVA: 0x006138B9 File Offset: 0x00611AB9
		public void SetHoverColor(Color color)
		{
			this._hoverColor = color;
		}

		// Token: 0x04006964 RID: 26980
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006965 RID: 26981
		private readonly Asset<Texture2D> _hoveredTexture;

		// Token: 0x04006966 RID: 26982
		private readonly Asset<Texture2D> _iconTexture;

		// Token: 0x04006967 RID: 26983
		private Color _color;

		// Token: 0x04006968 RID: 26984
		private Color _hoverColor;

		// Token: 0x04006969 RID: 26985
		public float FadeFromBlack = 1f;

		// Token: 0x0400696A RID: 26986
		private float _whiteLerp = 0.7f;

		// Token: 0x0400696B RID: 26987
		private float _opacity = 0.7f;

		// Token: 0x0400696C RID: 26988
		private bool _hovered;

		// Token: 0x0400696D RID: 26989
		private bool _soundedHover;

		// Token: 0x0400696E RID: 26990
		private UIText _title;
	}
}
