using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000887 RID: 2183
	public class UIImageButton : UIElement
	{
		// Token: 0x060043D9 RID: 17369 RVA: 0x0064A7A4 File Offset: 0x006489A4
		public UIImageButton(Asset<Texture2D> texture, Rectangle? frame = null)
		{
			this._texture = texture;
			this._frame = frame;
			this.Width.Set((float)((frame != null) ? frame.Value.Width : this._texture.Width()), 0f);
			this.Height.Set((float)((frame != null) ? frame.Value.Height : this._texture.Height()), 0f);
		}

		// Token: 0x060043DA RID: 17370 RVA: 0x0064A857 File Offset: 0x00648A57
		public void SetHoverImage(Asset<Texture2D> texture, Rectangle? frame = null)
		{
			this._borderTexture = texture;
			this._borderFrame = frame;
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x0064A868 File Offset: 0x00648A68
		public void SetImage(Asset<Texture2D> texture, Rectangle? frame = null)
		{
			this._texture = texture;
			this.Width.Set((float)((this._frame != null) ? this._frame.Value.Width : this._texture.Width()), 0f);
			this.Height.Set((float)((this._frame != null) ? this._frame.Value.Height : this._texture.Height()), 0f);
		}

		// Token: 0x060043DC RID: 17372 RVA: 0x0064A8F4 File Offset: 0x00648AF4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			spriteBatch.Draw(this._texture.Value, dimensions.Position(), this._frame, this.Color * (base.IsMouseHovering ? this._visibilityActive : this._visibilityInactive));
			if (this._borderTexture != null && base.IsMouseHovering)
			{
				spriteBatch.Draw(this._borderTexture.Value, dimensions.Position(), this._borderFrame, this.BorderColor);
			}
		}

		// Token: 0x060043DD RID: 17373 RVA: 0x00641ADB File Offset: 0x0063FCDB
		public override void MouseOver(UIMouseEvent evt)
		{
			base.MouseOver(evt);
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x060043DE RID: 17374 RVA: 0x0064A97B File Offset: 0x00648B7B
		public override void MouseOut(UIMouseEvent evt)
		{
			base.MouseOut(evt);
		}

		// Token: 0x060043DF RID: 17375 RVA: 0x0064A984 File Offset: 0x00648B84
		public void SetVisibility(float whenActive, float whenInactive)
		{
			this._visibilityActive = MathHelper.Clamp(whenActive, 0f, 1f);
			this._visibilityInactive = MathHelper.Clamp(whenInactive, 0f, 1f);
		}

		// Token: 0x04006EF5 RID: 28405
		private Asset<Texture2D> _texture;

		// Token: 0x04006EF6 RID: 28406
		protected float _visibilityActive = 1f;

		// Token: 0x04006EF7 RID: 28407
		protected float _visibilityInactive = 0.4f;

		// Token: 0x04006EF8 RID: 28408
		private Asset<Texture2D> _borderTexture;

		// Token: 0x04006EF9 RID: 28409
		private Rectangle? _frame;

		// Token: 0x04006EFA RID: 28410
		private Rectangle? _borderFrame;

		// Token: 0x04006EFB RID: 28411
		public Color Color = Color.White;

		// Token: 0x04006EFC RID: 28412
		public Color BorderColor = Color.White;
	}
}
