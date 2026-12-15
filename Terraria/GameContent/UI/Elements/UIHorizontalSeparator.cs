using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000876 RID: 2166
	public class UIHorizontalSeparator : UIElement
	{
		// Token: 0x0600436E RID: 17262 RVA: 0x006460CC File Offset: 0x006442CC
		public UIHorizontalSeparator(int EdgeWidth = 2, bool highlightSideUp = true)
		{
			this.Color = Color.White;
			if (highlightSideUp)
			{
				this._texture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Separator1", 1);
			}
			else
			{
				this._texture = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Separator2", 1);
			}
			this.Width.Set((float)this._texture.Width(), 0f);
			this.Height.Set((float)this._texture.Height(), 0f);
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x00646154 File Offset: 0x00644354
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Utils.DrawPanel(this._texture.Value, this.EdgeWidth, 0, spriteBatch, dimensions.Position().Floor(), dimensions.Width, this.Color);
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool ContainsPoint(Vector2 point)
		{
			return false;
		}

		// Token: 0x04006E89 RID: 28297
		private Asset<Texture2D> _texture;

		// Token: 0x04006E8A RID: 28298
		public Color Color;

		// Token: 0x04006E8B RID: 28299
		public int EdgeWidth;
	}
}
