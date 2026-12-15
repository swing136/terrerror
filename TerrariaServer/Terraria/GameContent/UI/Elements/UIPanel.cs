using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006AF RID: 1711
	public class UIPanel : UIElement
	{
		// Token: 0x06003BCD RID: 15309 RVA: 0x0061CE70 File Offset: 0x0061B070
		public UIPanel()
		{
			if (this._borderTexture == null)
			{
				this._borderTexture = Main.Assets.Request<Texture2D>("Images/UI/PanelBorder", 1);
			}
			if (this._backgroundTexture == null)
			{
				this._backgroundTexture = Main.Assets.Request<Texture2D>("Images/UI/PanelBackground", 1);
			}
			base.SetPadding((float)this._cornerSize);
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x0061CF04 File Offset: 0x0061B104
		public UIPanel(Asset<Texture2D> customBackground, Asset<Texture2D> customborder, int customCornerSize = 12, int customBarSize = 4)
		{
			if (this._borderTexture == null)
			{
				this._borderTexture = customborder;
			}
			if (this._backgroundTexture == null)
			{
				this._backgroundTexture = customBackground;
			}
			this._cornerSize = customCornerSize;
			this._barSize = customBarSize;
			base.SetPadding((float)this._cornerSize);
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x0061CF8C File Offset: 0x0061B18C
		private void DrawPanel(SpriteBatch spriteBatch, Texture2D texture, Color color)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			Point point = new Point((int)dimensions.X, (int)dimensions.Y);
			Point point2 = new Point(point.X + (int)dimensions.Width - this._cornerSize, point.Y + (int)dimensions.Height - this._cornerSize);
			int width = point2.X - point.X - this._cornerSize;
			int height = point2.Y - point.Y - this._cornerSize;
			spriteBatch.Draw(texture, new Rectangle(point.X, point.Y, this._cornerSize, this._cornerSize), new Rectangle?(new Rectangle(0, 0, this._cornerSize, this._cornerSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point2.X, point.Y, this._cornerSize, this._cornerSize), new Rectangle?(new Rectangle(this._cornerSize + this._barSize, 0, this._cornerSize, this._cornerSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point.X, point2.Y, this._cornerSize, this._cornerSize), new Rectangle?(new Rectangle(0, this._cornerSize + this._barSize, this._cornerSize, this._cornerSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point2.X, point2.Y, this._cornerSize, this._cornerSize), new Rectangle?(new Rectangle(this._cornerSize + this._barSize, this._cornerSize + this._barSize, this._cornerSize, this._cornerSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point.X + this._cornerSize, point.Y, width, this._cornerSize), new Rectangle?(new Rectangle(this._cornerSize, 0, this._barSize, this._cornerSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point.X + this._cornerSize, point2.Y, width, this._cornerSize), new Rectangle?(new Rectangle(this._cornerSize, this._cornerSize + this._barSize, this._barSize, this._cornerSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point.X, point.Y + this._cornerSize, this._cornerSize, height), new Rectangle?(new Rectangle(0, this._cornerSize, this._cornerSize, this._barSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point2.X, point.Y + this._cornerSize, this._cornerSize, height), new Rectangle?(new Rectangle(this._cornerSize + this._barSize, this._cornerSize, this._cornerSize, this._barSize)), color);
			spriteBatch.Draw(texture, new Rectangle(point.X + this._cornerSize, point.Y + this._cornerSize, width, height), new Rectangle?(new Rectangle(this._cornerSize, this._cornerSize, this._barSize, this._barSize)), color);
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x0061D2AC File Offset: 0x0061B4AC
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this._backgroundTexture != null)
			{
				this.DrawPanel(spriteBatch, this._backgroundTexture.Value, this.BackgroundColor);
			}
			if (this._borderTexture != null)
			{
				this.DrawPanel(spriteBatch, this._borderTexture.Value, this.BorderColor);
			}
		}

		// Token: 0x04006A81 RID: 27265
		private int _cornerSize = 12;

		// Token: 0x04006A82 RID: 27266
		private int _barSize = 4;

		// Token: 0x04006A83 RID: 27267
		private Asset<Texture2D> _borderTexture;

		// Token: 0x04006A84 RID: 27268
		private Asset<Texture2D> _backgroundTexture;

		// Token: 0x04006A85 RID: 27269
		public Color BorderColor = Color.Black;

		// Token: 0x04006A86 RID: 27270
		public Color BackgroundColor = new Color(63, 82, 151) * 0.7f;
	}
}
