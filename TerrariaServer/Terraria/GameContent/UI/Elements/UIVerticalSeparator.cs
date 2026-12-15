using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000689 RID: 1673
	public class UIVerticalSeparator : UIElement
	{
		// Token: 0x06003ACD RID: 15053 RVA: 0x00614B78 File Offset: 0x00612D78
		public UIVerticalSeparator()
		{
			this.Color = Color.White;
			this._texture = Main.Assets.Request<Texture2D>("Images/UI/OnePixel", 1);
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x00614BE4 File Offset: 0x00612DE4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			spriteBatch.Draw(this._texture.Value, dimensions.ToRectangle(), this.Color);
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool ContainsPoint(Vector2 point)
		{
			return false;
		}

		// Token: 0x0400699D RID: 27037
		private Asset<Texture2D> _texture;

		// Token: 0x0400699E RID: 27038
		public Color Color;

		// Token: 0x0400699F RID: 27039
		public int EdgeWidth;
	}
}
