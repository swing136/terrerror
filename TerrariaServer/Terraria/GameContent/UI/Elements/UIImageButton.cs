using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006A9 RID: 1705
	public class UIImageButton : UIElement
	{
		// Token: 0x06003BA3 RID: 15267 RVA: 0x0061C694 File Offset: 0x0061A894
		public UIImageButton(Asset<Texture2D> texture, Rectangle? frame = null)
		{
			this._texture = texture;
			this._frame = frame;
			this.Width.Set((float)((frame != null) ? frame.Value.Width : this._texture.Width()), 0f);
			this.Height.Set((float)((frame != null) ? frame.Value.Height : this._texture.Height()), 0f);
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x0061C747 File Offset: 0x0061A947
		public void SetHoverImage(Asset<Texture2D> texture, Rectangle? frame = null)
		{
			this._borderTexture = texture;
			this._borderFrame = frame;
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x0061C758 File Offset: 0x0061A958
		public void SetImage(Asset<Texture2D> texture, Rectangle? frame = null)
		{
			this._texture = texture;
			this.Width.Set((float)((this._frame != null) ? this._frame.Value.Width : this._texture.Width()), 0f);
			this.Height.Set((float)((this._frame != null) ? this._frame.Value.Height : this._texture.Height()), 0f);
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x0061C7E4 File Offset: 0x0061A9E4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			spriteBatch.Draw(this._texture.Value, dimensions.Position(), this._frame, this.Color * (base.IsMouseHovering ? this._visibilityActive : this._visibilityInactive));
			if (this._borderTexture != null && base.IsMouseHovering)
			{
				spriteBatch.Draw(this._borderTexture.Value, dimensions.Position(), this._borderFrame, this.BorderColor);
			}
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x0061476B File Offset: 0x0061296B
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x0061C86B File Offset: 0x0061AA6B
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x0061C874 File Offset: 0x0061AA74
		public void SetVisibility(float whenActive, float whenInactive)
		{
			this._visibilityActive = MathHelper.Clamp(whenActive, 0f, 1f);
			this._visibilityInactive = MathHelper.Clamp(whenInactive, 0f, 1f);
		}

		// Token: 0x04006A70 RID: 27248
		private Asset<Texture2D> _texture;

		// Token: 0x04006A71 RID: 27249
		protected float _visibilityActive = 1f;

		// Token: 0x04006A72 RID: 27250
		protected float _visibilityInactive = 0.4f;

		// Token: 0x04006A73 RID: 27251
		private Asset<Texture2D> _borderTexture;

		// Token: 0x04006A74 RID: 27252
		private Rectangle? _frame;

		// Token: 0x04006A75 RID: 27253
		private Rectangle? _borderFrame;

		// Token: 0x04006A76 RID: 27254
		public Color Color = Color.White;

		// Token: 0x04006A77 RID: 27255
		public Color BorderColor = Color.White;
	}
}
