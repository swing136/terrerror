using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200067E RID: 1662
	public class UIHorizontalSeparator : UIElement
	{
		// Token: 0x06003A80 RID: 14976 RVA: 0x006134A4 File Offset: 0x006116A4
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

		// Token: 0x06003A81 RID: 14977 RVA: 0x0061352C File Offset: 0x0061172C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Utils.DrawPanel(this._texture.Value, this.EdgeWidth, 0, spriteBatch, dimensions.Position().Floor(), dimensions.Width, this.Color);
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool ContainsPoint(Vector2 point)
		{
			return false;
		}

		// Token: 0x04006961 RID: 26977
		private Asset<Texture2D> _texture;

		// Token: 0x04006962 RID: 26978
		public Color Color;

		// Token: 0x04006963 RID: 26979
		public int EdgeWidth;
	}
}
