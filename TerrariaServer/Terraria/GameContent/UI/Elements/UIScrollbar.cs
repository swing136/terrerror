using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x020006B2 RID: 1714
	public class UIScrollbar : UIElement
	{
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06003BD6 RID: 15318 RVA: 0x0061D40E File Offset: 0x0061B60E
		// (set) Token: 0x06003BD7 RID: 15319 RVA: 0x0061D416 File Offset: 0x0061B616
		public float ViewPosition
		{
			get
			{
				return this._viewPosition;
			}
			set
			{
				this._viewPosition = MathHelper.Clamp(value, 0f, this._maxViewSize - this._viewSize);
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x0061D436 File Offset: 0x0061B636
		public bool CanScroll
		{
			get
			{
				return this._maxViewSize != this._viewSize;
			}
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x0061D449 File Offset: 0x0061B649
		public void GoToBottom()
		{
			this.ViewPosition = this._maxViewSize - this._viewSize;
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x0061D460 File Offset: 0x0061B660
		public UIScrollbar(UIScrollbar.ColorTheme theme = UIScrollbar.ColorTheme.Blue)
		{
			this._theme = theme;
			this.Width.Set(20f, 0f);
			this.MaxWidth.Set(20f, 0f);
			string text = "Images/UI/Scrollbar";
			if (this._theme == UIScrollbar.ColorTheme.Cyan)
			{
				text = "Images/UI/Scrollbar2";
			}
			this._texture = Main.Assets.Request<Texture2D>(text, 1);
			this._innerTexture = Main.Assets.Request<Texture2D>("Images/UI/ScrollbarInner", 1);
			this.PaddingTop = 5f;
			this.PaddingBottom = 5f;
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x0061D50D File Offset: 0x0061B70D
		public void SetView(float viewSize, float maxViewSize)
		{
			viewSize = MathHelper.Clamp(viewSize, 0f, maxViewSize);
			this._viewPosition = MathHelper.Clamp(this._viewPosition, 0f, maxViewSize - viewSize);
			this._viewSize = viewSize;
			this._maxViewSize = maxViewSize;
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x0061D40E File Offset: 0x0061B60E
		public float GetValue()
		{
			return this._viewPosition;
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x0061D544 File Offset: 0x0061B744
		private Rectangle GetHandleRectangle()
		{
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			if (this._maxViewSize == 0f && this._viewSize == 0f)
			{
				this._viewSize = 1f;
				this._maxViewSize = 1f;
			}
			return new Rectangle((int)innerDimensions.X, (int)(innerDimensions.Y + innerDimensions.Height * (this._viewPosition / this._maxViewSize)) - 3, 20, (int)(innerDimensions.Height * (this._viewSize / this._maxViewSize)) + 7);
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x0061D5CC File Offset: 0x0061B7CC
		private void DrawBar(SpriteBatch spriteBatch, Texture2D texture, Rectangle dimensions, Color color)
		{
			spriteBatch.Draw(texture, new Rectangle(dimensions.X, dimensions.Y - 6, dimensions.Width, 6), new Rectangle?(new Rectangle(0, 0, texture.Width, 6)), color);
			spriteBatch.Draw(texture, new Rectangle(dimensions.X, dimensions.Y, dimensions.Width, dimensions.Height), new Rectangle?(new Rectangle(0, 6, texture.Width, 4)), color);
			spriteBatch.Draw(texture, new Rectangle(dimensions.X, dimensions.Y + dimensions.Height, dimensions.Width, 6), new Rectangle?(new Rectangle(0, texture.Height - 6, texture.Width, 6)), color);
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x0061D68C File Offset: 0x0061B88C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (this.AutoHide && !this.CanScroll)
			{
				return;
			}
			CalculatedStyle dimensions = base.GetDimensions();
			CalculatedStyle innerDimensions = base.GetInnerDimensions();
			if (this._isDragging)
			{
				float num = UserInterface.ActiveInstance.MousePosition.Y - innerDimensions.Y - this._dragYOffset;
				this._viewPosition = MathHelper.Clamp(num / innerDimensions.Height * this._maxViewSize, 0f, this._maxViewSize - this._viewSize);
			}
			Rectangle handleRectangle = this.GetHandleRectangle();
			Vector2 mousePosition = UserInterface.ActiveInstance.MousePosition;
			bool isHoveringOverHandle = this._isHoveringOverHandle;
			this._isHoveringOverHandle = handleRectangle.Contains(new Point((int)mousePosition.X, (int)mousePosition.Y));
			if (!isHoveringOverHandle && this._isHoveringOverHandle)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			}
			this.DrawBar(spriteBatch, this._texture.Value, dimensions.ToRectangle(), Color.White);
			this.DrawBar(spriteBatch, this._innerTexture.Value, handleRectangle, Color.White * ((this._isDragging || this._isHoveringOverHandle) ? 1f : 0.85f));
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x0061D7BC File Offset: 0x0061B9BC
		public override void LeftMouseDown(UIMouseEvent evt)
		{
			base.LeftMouseDown(evt);
			if (evt.Target == this)
			{
				Rectangle handleRectangle = this.GetHandleRectangle();
				if (handleRectangle.Contains(new Point((int)evt.MousePosition.X, (int)evt.MousePosition.Y)))
				{
					this._isDragging = true;
					this._dragYOffset = evt.MousePosition.Y - (float)handleRectangle.Y;
					return;
				}
				CalculatedStyle innerDimensions = base.GetInnerDimensions();
				float num = UserInterface.ActiveInstance.MousePosition.Y - innerDimensions.Y - (float)(handleRectangle.Height >> 1);
				this._viewPosition = MathHelper.Clamp(num / innerDimensions.Height * this._maxViewSize, 0f, this._maxViewSize - this._viewSize);
			}
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x0061D87E File Offset: 0x0061BA7E
		public override void LeftMouseUp(UIMouseEvent evt)
		{
			base.LeftMouseUp(evt);
			this._isDragging = false;
		}

		// Token: 0x04006A8A RID: 27274
		private float _viewPosition;

		// Token: 0x04006A8B RID: 27275
		private float _viewSize = 1f;

		// Token: 0x04006A8C RID: 27276
		private float _maxViewSize = 20f;

		// Token: 0x04006A8D RID: 27277
		private bool _isDragging;

		// Token: 0x04006A8E RID: 27278
		private bool _isHoveringOverHandle;

		// Token: 0x04006A8F RID: 27279
		private float _dragYOffset;

		// Token: 0x04006A90 RID: 27280
		public bool AutoHide;

		// Token: 0x04006A91 RID: 27281
		private Asset<Texture2D> _texture;

		// Token: 0x04006A92 RID: 27282
		private Asset<Texture2D> _innerTexture;

		// Token: 0x04006A93 RID: 27283
		private UIScrollbar.ColorTheme _theme;

		// Token: 0x020006B3 RID: 1715
		public enum ColorTheme
		{
			// Token: 0x04006A95 RID: 27285
			Blue,
			// Token: 0x04006A96 RID: 27286
			Cyan
		}
	}
}
