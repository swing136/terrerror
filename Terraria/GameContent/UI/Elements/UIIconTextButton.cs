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
	// Token: 0x02000841 RID: 2113
	public class UIIconTextButton : UIElement
	{
		// Token: 0x06004211 RID: 16913 RVA: 0x0063D130 File Offset: 0x0063B330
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

		// Token: 0x06004212 RID: 16914 RVA: 0x0063D200 File Offset: 0x0063B400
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

		// Token: 0x06004213 RID: 16915 RVA: 0x0063D2F4 File Offset: 0x0063B4F4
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

		// Token: 0x06004214 RID: 16916 RVA: 0x0063D409 File Offset: 0x0063B609
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			base.LeftMouseDown(evt);
		}

		// Token: 0x06004215 RID: 16917 RVA: 0x0063D427 File Offset: 0x0063B627
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			this.SetColor(Color.Lerp(Colors.InventoryDefaultColor, Color.White, this._whiteLerp), 0.7f);
			this._hovered = true;
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x0063D457 File Offset: 0x0063B657
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this.SetColor(Color.Lerp(Color.Black, Colors.InventoryDefaultColor, this.FadeFromBlack), 1f);
			this._hovered = false;
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x0063D487 File Offset: 0x0063B687
		public void SetColor(Color color, float opacity)
		{
			this._color = color;
			this._opacity = opacity;
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x0063D497 File Offset: 0x0063B697
		public void SetHoverColor(Color color)
		{
			this._hoverColor = color;
		}

		// Token: 0x04006D53 RID: 27987
		private readonly Asset<Texture2D> _BasePanelTexture;

		// Token: 0x04006D54 RID: 27988
		private readonly Asset<Texture2D> _hoveredTexture;

		// Token: 0x04006D55 RID: 27989
		private readonly Asset<Texture2D> _iconTexture;

		// Token: 0x04006D56 RID: 27990
		private Color _color;

		// Token: 0x04006D57 RID: 27991
		private Color _hoverColor;

		// Token: 0x04006D58 RID: 27992
		public float FadeFromBlack = 1f;

		// Token: 0x04006D59 RID: 27993
		private float _whiteLerp = 0.7f;

		// Token: 0x04006D5A RID: 27994
		private float _opacity = 0.7f;

		// Token: 0x04006D5B RID: 27995
		private bool _hovered;

		// Token: 0x04006D5C RID: 27996
		private bool _soundedHover;

		// Token: 0x04006D5D RID: 27997
		private UIText _title;
	}
}
