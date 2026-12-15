using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000870 RID: 2160
	public class UIColoredImageButton : UIElement
	{
		// Token: 0x0600434B RID: 17227 RVA: 0x00645140 File Offset: 0x00643340
		public UIColoredImageButton(Asset<Texture2D> texture, bool isSmall = false)
		{
			this._color = Color.White;
			this._texture = texture;
			if (isSmall)
			{
				this._backPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/SmallPanel", 1);
			}
			else
			{
				this._backPanelTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanel", 1);
			}
			this.Width.Set((float)this._backPanelTexture.Width(), 0f);
			this.Height.Set((float)this._backPanelTexture.Height(), 0f);
			this._backPanelHighlightTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1);
			if (isSmall)
			{
				this._backPanelBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/SmallPanelBorder", 1);
				return;
			}
			this._backPanelBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelBorder", 1);
		}

		// Token: 0x0600434C RID: 17228 RVA: 0x0064522C File Offset: 0x0064342C
		public void SetImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x00645278 File Offset: 0x00643478
		public void SetImageWithoutSettingSize(Asset<Texture2D> texture)
		{
			this._texture = texture;
		}

		// Token: 0x0600434E RID: 17230 RVA: 0x00645284 File Offset: 0x00643484
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Vector2 position = dimensions.Position() + new Vector2(dimensions.Width, dimensions.Height) / 2f;
			float scale = 1f;
			if (this.RescaleToSize)
			{
				scale = dimensions.Width / this._backPanelTexture.Size().X;
			}
			spriteBatch.Draw(this._backPanelTexture.Value, position, null, Color.White * (base.IsMouseHovering ? this._visibilityActive : this._visibilityInactive), 0f, this._backPanelTexture.Size() / 2f, scale, SpriteEffects.None, 0f);
			Color white = Color.White;
			if (this._hovered)
			{
				spriteBatch.Draw(this._backPanelBorderTexture.Value, position, null, Color.White, 0f, this._backPanelBorderTexture.Size() / 2f, scale, SpriteEffects.None, 0f);
			}
			if (this._selected)
			{
				spriteBatch.Draw(this._backPanelHighlightTexture.Value, position, null, Color.White, 0f, this._backPanelHighlightTexture.Size() / 2f, scale, SpriteEffects.None, 0f);
			}
			if (this._middleTexture != null)
			{
				spriteBatch.Draw(this._middleTexture.Value, position, null, Color.White, 0f, this._middleTexture.Size() / 2f, scale, SpriteEffects.None, 0f);
			}
			if (this._texture != null)
			{
				spriteBatch.Draw(this._texture.Value, position, null, this._color, 0f, this._texture.Size() / 2f, scale, SpriteEffects.None, 0f);
			}
		}

		// Token: 0x0600434F RID: 17231 RVA: 0x0064546D File Offset: 0x0064366D
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._hovered = true;
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x00645492 File Offset: 0x00643692
		public void SetVisibility(float whenActive, float whenInactive)
		{
			this._visibilityActive = MathHelper.Clamp(whenActive, 0f, 1f);
			this._visibilityInactive = MathHelper.Clamp(whenInactive, 0f, 1f);
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x006454C0 File Offset: 0x006436C0
		public void SetColor(Color color)
		{
			this._color = color;
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x006454C9 File Offset: 0x006436C9
		public void SetMiddleTexture(Asset<Texture2D> texAsset)
		{
			this._middleTexture = texAsset;
		}

		// Token: 0x06004353 RID: 17235 RVA: 0x006454D2 File Offset: 0x006436D2
		public void SetSelected(bool selected)
		{
			this._selected = selected;
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x006454DB File Offset: 0x006436DB
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x04006E62 RID: 28258
		private Asset<Texture2D> _backPanelTexture;

		// Token: 0x04006E63 RID: 28259
		private Asset<Texture2D> _texture;

		// Token: 0x04006E64 RID: 28260
		private Asset<Texture2D> _middleTexture;

		// Token: 0x04006E65 RID: 28261
		private Asset<Texture2D> _backPanelHighlightTexture;

		// Token: 0x04006E66 RID: 28262
		private Asset<Texture2D> _backPanelBorderTexture;

		// Token: 0x04006E67 RID: 28263
		private Color _color;

		// Token: 0x04006E68 RID: 28264
		private float _visibilityActive = 1f;

		// Token: 0x04006E69 RID: 28265
		private float _visibilityInactive = 0.4f;

		// Token: 0x04006E6A RID: 28266
		private bool _selected;

		// Token: 0x04006E6B RID: 28267
		private bool _hovered;

		// Token: 0x04006E6C RID: 28268
		public bool RescaleToSize;
	}
}
