using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006B0 RID: 1712
	public class UIProgressBar : UIElement
	{
		// Token: 0x06003BD1 RID: 15313 RVA: 0x0061D2F9 File Offset: 0x0061B4F9
		public UIProgressBar()
		{
			this._progressBar.Height.Precent = 1f;
			this._progressBar.Recalculate();
			base.Append(this._progressBar);
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x0061D338 File Offset: 0x0061B538
		public void SetProgress(float value)
		{
			this._targetProgress = value;
			if (value < this._visualProgress)
			{
				this._visualProgress = value;
			}
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x0061D354 File Offset: 0x0061B554
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			this._visualProgress = this._visualProgress * 0.95f + 0.05f * this._targetProgress;
			this._progressBar.Width.Precent = this._visualProgress;
			this._progressBar.Recalculate();
		}

		// Token: 0x04006A87 RID: 27271
		private UIProgressBar.UIInnerProgressBar _progressBar = new UIProgressBar.UIInnerProgressBar();

		// Token: 0x04006A88 RID: 27272
		private float _visualProgress;

		// Token: 0x04006A89 RID: 27273
		private float _targetProgress;

		// Token: 0x020006B1 RID: 1713
		private class UIInnerProgressBar : UIElement
		{
			// Token: 0x06003BD4 RID: 15316 RVA: 0x0061D3A4 File Offset: 0x0061B5A4
			protected override void DrawSelf(SpriteBatch spriteBatch)
			{
				CalculatedStyle dimensions = base.GetDimensions();
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2(dimensions.X, dimensions.Y), null, Color.Blue, 0f, Vector2.Zero, new Vector2(dimensions.Width, dimensions.Height / 1000f), SpriteEffects.None, 0f);
			}
		}
	}
}
