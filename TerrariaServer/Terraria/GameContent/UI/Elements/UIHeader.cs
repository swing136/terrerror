using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006A7 RID: 1703
	public class UIHeader : UIElement
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06003B97 RID: 15255 RVA: 0x0061C225 File Offset: 0x0061A425
		// (set) Token: 0x06003B98 RID: 15256 RVA: 0x0061C230 File Offset: 0x0061A430
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (this._text != value)
				{
					this._text = value;
					if (!Main.dedServ)
					{
						Vector2 vector = FontAssets.DeathText.Value.MeasureString(this.Text);
						this.Width.Pixels = vector.X;
						this.Height.Pixels = vector.Y;
					}
					this.Width.Precent = 0f;
					this.Height.Precent = 0f;
					this.Recalculate();
				}
			}
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x0061C2B7 File Offset: 0x0061A4B7
		public UIHeader()
		{
			this.Text = "";
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x0061C2CA File Offset: 0x0061A4CA
		public UIHeader(string text)
		{
			this.Text = text;
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x0061C2DC File Offset: 0x0061A4DC
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			CalculatedStyle dimensions = base.GetDimensions();
			float num = 1.2f;
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.DeathText.Value, this.Text, new Vector2(dimensions.X - num, dimensions.Y - num), Color.Black);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.DeathText.Value, this.Text, new Vector2(dimensions.X + num, dimensions.Y - num), Color.Black);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.DeathText.Value, this.Text, new Vector2(dimensions.X - num, dimensions.Y + num), Color.Black);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.DeathText.Value, this.Text, new Vector2(dimensions.X + num, dimensions.Y + num), Color.Black);
			if (WorldGen.tenthAnniversaryWorldGen && !Main.zenithWorld)
			{
				DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.DeathText.Value, this.Text, new Vector2(dimensions.X, dimensions.Y), Color.HotPink);
				return;
			}
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.DeathText.Value, this.Text, new Vector2(dimensions.X, dimensions.Y), Color.White);
		}

		// Token: 0x04006A64 RID: 27236
		private string _text;
	}
}
