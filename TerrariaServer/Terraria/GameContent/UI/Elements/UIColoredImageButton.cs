using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000693 RID: 1683
	public class UIColoredImageButton : UIElement
	{
		// Token: 0x06003B1C RID: 15132 RVA: 0x00616EAC File Offset: 0x006150AC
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

		// Token: 0x06003B1D RID: 15133 RVA: 0x00616F98 File Offset: 0x00615198
		public void SetImage(Asset<Texture2D> texture)
		{
			this._texture = texture;
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x00616FE4 File Offset: 0x006151E4
		public void SetImageWithoutSettingSize(Asset<Texture2D> texture)
		{
			this._texture = texture;
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x00616FF0 File Offset: 0x006151F0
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

		// Token: 0x06003B20 RID: 15136 RVA: 0x006171D9 File Offset: 0x006153D9
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._hovered = true;
		}

		// Token: 0x06003B21 RID: 15137 RVA: 0x006171FE File Offset: 0x006153FE
		public void SetVisibility(float whenActive, float whenInactive)
		{
			this._visibilityActive = MathHelper.Clamp(whenActive, 0f, 1f);
			this._visibilityInactive = MathHelper.Clamp(whenInactive, 0f, 1f);
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x0061722C File Offset: 0x0061542C
		public void SetColor(Color color)
		{
			this._color = color;
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x00617235 File Offset: 0x00615435
		public void SetMiddleTexture(Asset<Texture2D> texAsset)
		{
			this._middleTexture = texAsset;
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x0061723E File Offset: 0x0061543E
		public void SetSelected(bool selected)
		{
			this._selected = selected;
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x00617247 File Offset: 0x00615447
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
			this._hovered = false;
		}

		// Token: 0x040069E6 RID: 27110
		private Asset<Texture2D> _backPanelTexture;

		// Token: 0x040069E7 RID: 27111
		private Asset<Texture2D> _texture;

		// Token: 0x040069E8 RID: 27112
		private Asset<Texture2D> _middleTexture;

		// Token: 0x040069E9 RID: 27113
		private Asset<Texture2D> _backPanelHighlightTexture;

		// Token: 0x040069EA RID: 27114
		private Asset<Texture2D> _backPanelBorderTexture;

		// Token: 0x040069EB RID: 27115
		private Color _color;

		// Token: 0x040069EC RID: 27116
		private float _visibilityActive = 1f;

		// Token: 0x040069ED RID: 27117
		private float _visibilityInactive = 0.4f;

		// Token: 0x040069EE RID: 27118
		private bool _selected;

		// Token: 0x040069EF RID: 27119
		private bool _hovered;

		// Token: 0x040069F0 RID: 27120
		public bool RescaleToSize;
	}
}
