using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x0200088E RID: 2190
	public class UIScrollbar : UIElement
	{
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06004407 RID: 17415 RVA: 0x0064B409 File Offset: 0x00649609
		// (set) Token: 0x06004408 RID: 17416 RVA: 0x0064B411 File Offset: 0x00649611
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

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06004409 RID: 17417 RVA: 0x0064B431 File Offset: 0x00649631
		public bool CanScroll
		{
			get
			{
				return this._maxViewSize != this._viewSize;
			}
		}

		// Token: 0x0600440A RID: 17418 RVA: 0x0064B444 File Offset: 0x00649644
		public void GoToBottom()
		{
			this.ViewPosition = this._maxViewSize - this._viewSize;
		}

		// Token: 0x0600440B RID: 17419 RVA: 0x0064B45C File Offset: 0x0064965C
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

		// Token: 0x0600440C RID: 17420 RVA: 0x0064B509 File Offset: 0x00649709
		public void SetView(float viewSize, float maxViewSize)
		{
			viewSize = MathHelper.Clamp(viewSize, 0f, maxViewSize);
			this._viewPosition = MathHelper.Clamp(this._viewPosition, 0f, maxViewSize - viewSize);
			this._viewSize = viewSize;
			this._maxViewSize = maxViewSize;
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x0064B409 File Offset: 0x00649609
		public float GetValue()
		{
			return this._viewPosition;
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x0064B540 File Offset: 0x00649740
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

		// Token: 0x0600440F RID: 17423 RVA: 0x0064B5C8 File Offset: 0x006497C8
		private void DrawBar(SpriteBatch spriteBatch, Texture2D texture, Rectangle dimensions, Color color)
		{
			spriteBatch.Draw(texture, new Rectangle(dimensions.X, dimensions.Y - 6, dimensions.Width, 6), new Rectangle?(new Rectangle(0, 0, texture.Width, 6)), color);
			spriteBatch.Draw(texture, new Rectangle(dimensions.X, dimensions.Y, dimensions.Width, dimensions.Height), new Rectangle?(new Rectangle(0, 6, texture.Width, 4)), color);
			spriteBatch.Draw(texture, new Rectangle(dimensions.X, dimensions.Y + dimensions.Height, dimensions.Width, 6), new Rectangle?(new Rectangle(0, texture.Height - 6, texture.Width, 6)), color);
		}

		// Token: 0x06004410 RID: 17424 RVA: 0x0064B688 File Offset: 0x00649888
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

		// Token: 0x06004411 RID: 17425 RVA: 0x0064B7B8 File Offset: 0x006499B8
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

		// Token: 0x06004412 RID: 17426 RVA: 0x0064B87A File Offset: 0x00649A7A
		public override void LeftMouseUp(UIMouseEvent evt)
		{
			base.LeftMouseUp(evt);
			this._isDragging = false;
		}

		// Token: 0x04006F0C RID: 28428
		private float _viewPosition;

		// Token: 0x04006F0D RID: 28429
		private float _viewSize = 1f;

		// Token: 0x04006F0E RID: 28430
		private float _maxViewSize = 20f;

		// Token: 0x04006F0F RID: 28431
		private bool _isDragging;

		// Token: 0x04006F10 RID: 28432
		private bool _isHoveringOverHandle;

		// Token: 0x04006F11 RID: 28433
		private float _dragYOffset;

		// Token: 0x04006F12 RID: 28434
		public bool AutoHide;

		// Token: 0x04006F13 RID: 28435
		private Asset<Texture2D> _texture;

		// Token: 0x04006F14 RID: 28436
		private Asset<Texture2D> _innerTexture;

		// Token: 0x04006F15 RID: 28437
		private UIScrollbar.ColorTheme _theme;

		// Token: 0x0200088F RID: 2191
		public enum ColorTheme
		{
			// Token: 0x04006F17 RID: 28439
			Blue,
			// Token: 0x04006F18 RID: 28440
			Cyan
		}
	}
}
