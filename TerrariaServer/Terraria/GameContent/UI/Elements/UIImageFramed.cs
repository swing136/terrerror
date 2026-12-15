using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006AA RID: 1706
	public class UIImageFramed : UIElement, IColorable
	{
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x0061C8A2 File Offset: 0x0061AAA2
		// (set) Token: 0x06003BAB RID: 15275 RVA: 0x0061C8AA File Offset: 0x0061AAAA
		public Color Color { get; set; }

		// Token: 0x06003BAC RID: 15276 RVA: 0x0061C8B4 File Offset: 0x0061AAB4
		public UIImageFramed(Asset<Texture2D> texture, Rectangle frame)
		{
			this._texture = texture;
			this._frame = frame;
			this.Width.Set((float)this._frame.Width, 0f);
			this.Height.Set((float)this._frame.Height, 0f);
			this.Color = Color.White;
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x0061C918 File Offset: 0x0061AB18
		public void SetImage(Asset<Texture2D> texture, Rectangle frame)
		{
			this._texture = texture;
			this._frame = frame;
			this.Width.Set((float)this._frame.Width, 0f);
			this.Height.Set((float)this._frame.Height, 0f);
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x0061C96C File Offset: 0x0061AB6C
		public void SetFrame(Rectangle frame)
		{
			this._frame = frame;
			this.Width.Set((float)this._frame.Width, 0f);
			this.Height.Set((float)this._frame.Height, 0f);
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x0061C9B8 File Offset: 0x0061ABB8
		public void SetFrame(int frameCountHorizontal, int frameCountVertical, int frameX, int frameY, int sizeOffsetX, int sizeOffsetY)
		{
			this.SetFrame(this._texture.Frame(frameCountHorizontal, frameCountVertical, frameX, frameY, 0, 0).OffsetSize(sizeOffsetX, sizeOffsetY));
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x0061C9DC File Offset: 0x0061ABDC
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			spriteBatch.Draw(this._texture.Value, dimensions.Position(), new Rectangle?(this._frame), this.Color);
		}

		// Token: 0x04006A78 RID: 27256
		private Asset<Texture2D> _texture;

		// Token: 0x04006A79 RID: 27257
		private Rectangle _frame;
	}
}
