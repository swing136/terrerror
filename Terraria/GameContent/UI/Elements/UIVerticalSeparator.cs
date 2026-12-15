using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000882 RID: 2178
	public class UIVerticalSeparator : UIElement
	{
		// Token: 0x060043A4 RID: 17316 RVA: 0x00648134 File Offset: 0x00646334
		public UIVerticalSeparator()
		{
			this.Color = Color.White;
			this._texture = Main.Assets.Request<Texture2D>("Images/UI/OnePixel", 1);
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x006481A0 File Offset: 0x006463A0
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			spriteBatch.Draw(this._texture.Value, dimensions.ToRectangle(), this.Color);
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool ContainsPoint(Vector2 point)
		{
			return false;
		}

		// Token: 0x04006EBF RID: 28351
		private Asset<Texture2D> _texture;

		// Token: 0x04006EC0 RID: 28352
		public Color Color;

		// Token: 0x04006EC1 RID: 28353
		public int EdgeWidth;
	}
}
