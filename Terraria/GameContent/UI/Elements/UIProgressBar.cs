using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000896 RID: 2198
	public class UIProgressBar : UIElement
	{
		// Token: 0x0600446F RID: 17519 RVA: 0x0064E0D9 File Offset: 0x0064C2D9
		public UIProgressBar()
		{
			this._progressBar.Height.Precent = 1f;
			this._progressBar.Recalculate();
			base.Append(this._progressBar);
		}

		// Token: 0x06004470 RID: 17520 RVA: 0x0064E118 File Offset: 0x0064C318
		public void SetProgress(float value)
		{
			this._targetProgress = value;
			if (value < this._visualProgress)
			{
				this._visualProgress = value;
			}
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x0064E134 File Offset: 0x0064C334
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			this._visualProgress = this._visualProgress * 0.95f + 0.05f * this._targetProgress;
			this._progressBar.Width.Precent = this._visualProgress;
			this._progressBar.Recalculate();
		}

		// Token: 0x04006F59 RID: 28505
		private UIProgressBar.UIInnerProgressBar _progressBar = new UIProgressBar.UIInnerProgressBar();

		// Token: 0x04006F5A RID: 28506
		private float _visualProgress;

		// Token: 0x04006F5B RID: 28507
		private float _targetProgress;

		// Token: 0x02000897 RID: 2199
		private class UIInnerProgressBar : UIElement
		{
			// Token: 0x06004472 RID: 17522 RVA: 0x0064E184 File Offset: 0x0064C384
			protected override void DrawSelf(SpriteBatch spriteBatch)
			{
				CalculatedStyle dimensions = base.GetDimensions();
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2(dimensions.X, dimensions.Y), null, Color.Blue, 0f, Vector2.Zero, new Vector2(dimensions.Width, dimensions.Height / 1000f), SpriteEffects.None, 0f);
			}
		}
	}
}
