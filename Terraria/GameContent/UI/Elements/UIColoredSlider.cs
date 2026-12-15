using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000872 RID: 2162
	public class UIColoredSlider : UISliderBase
	{
		// Token: 0x06004359 RID: 17241 RVA: 0x00645520 File Offset: 0x00643720
		public UIColoredSlider(LocalizedText textKey, Func<float> getStatus, Action<float> setStatusKeyboard, Action setStatusGamepad, Func<float, Color> blipColorFunction, Color color)
		{
			this._color = color;
			this._textKey = textKey;
			Func<float> getStatusTextAct;
			if (getStatus == null)
			{
				getStatusTextAct = (() => 0f);
			}
			else
			{
				getStatusTextAct = getStatus;
			}
			this._getStatusTextAct = getStatusTextAct;
			Action<float> slideKeyboardAction;
			if (setStatusKeyboard == null)
			{
				slideKeyboardAction = delegate(float s)
				{
				};
			}
			else
			{
				slideKeyboardAction = setStatusKeyboard;
			}
			this._slideKeyboardAction = slideKeyboardAction;
			Func<float, Color> blipFunc;
			if (blipColorFunction == null)
			{
				blipFunc = ((float s) => Color.Lerp(Color.Black, Color.White, s));
			}
			else
			{
				blipFunc = blipColorFunction;
			}
			this._blipFunc = blipFunc;
			this._slideGamepadAction = setStatusGamepad;
			this._isReallyMouseOvered = false;
		}

		// Token: 0x0600435A RID: 17242 RVA: 0x006455D4 File Offset: 0x006437D4
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			UISliderBase.CurrentAimedSlider = null;
			if (!Main.mouseLeft)
			{
				UISliderBase.CurrentLockedSlider = null;
			}
			int usageLevel = base.GetUsageLevel();
			float num = 8f;
			base.DrawSelf(spriteBatch);
			CalculatedStyle dimensions = base.GetDimensions();
			float num2 = dimensions.Width + 1f;
			Vector2 value = new Vector2(dimensions.X, dimensions.Y);
			bool flag = false;
			bool flag2 = base.IsMouseHovering;
			if (usageLevel == 2)
			{
				flag2 = false;
			}
			if (usageLevel == 1)
			{
				flag2 = true;
			}
			Vector2 drawPosition = value + new Vector2(0f, 2f);
			Color value2 = flag ? Color.Gold : (flag2 ? Color.White : Color.Silver);
			value2 = Color.Lerp(value2, Color.White, flag2 ? 0.5f : 0f);
			Vector2 vector = new Vector2(0.8f);
			drawPosition.X += 8f;
			drawPosition.Y += num;
			drawPosition.X -= 17f;
			TextureAssets.ColorBar.Frame(1, 1, 0, 0, 0, 0);
			drawPosition = new Vector2(dimensions.X + dimensions.Width - 10f, dimensions.Y + 10f + num);
			bool flag3;
			float obj = this.DrawValueBar(spriteBatch, drawPosition, 1f, this._getStatusTextAct(), usageLevel, out flag3, this._blipFunc);
			if (UISliderBase.CurrentLockedSlider == this || flag3)
			{
				UISliderBase.CurrentAimedSlider = this;
				if (PlayerInput.Triggers.Current.MouseLeft && !PlayerInput.UsingGamepad && UISliderBase.CurrentLockedSlider == this)
				{
					this._slideKeyboardAction(obj);
					if (!this._soundedUsage)
					{
						SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					}
					this._soundedUsage = true;
				}
				else
				{
					this._soundedUsage = false;
				}
			}
			if (UISliderBase.CurrentAimedSlider != null && UISliderBase.CurrentLockedSlider == null)
			{
				UISliderBase.CurrentLockedSlider = UISliderBase.CurrentAimedSlider;
			}
			if (this._isReallyMouseOvered)
			{
				this._slideGamepadAction();
			}
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x006457C4 File Offset: 0x006439C4
		private float DrawValueBar(SpriteBatch sb, Vector2 drawPosition, float drawScale, float sliderPosition, int lockMode, out bool wasInBar, Func<float, Color> blipColorFunc)
		{
			Texture2D value = TextureAssets.ColorBar.Value;
			Vector2 vector = new Vector2((float)value.Width, (float)value.Height) * drawScale;
			drawPosition.X -= (float)((int)vector.X);
			Rectangle rectangle = new Rectangle((int)drawPosition.X, (int)drawPosition.Y - (int)vector.Y / 2, (int)vector.X, (int)vector.Y);
			Rectangle destinationRectangle = rectangle;
			sb.Draw(value, rectangle, Color.White);
			float num = (float)rectangle.X + 5f * drawScale;
			float num2 = (float)rectangle.Y + 4f * drawScale;
			for (float num3 = 0f; num3 < 167f; num3 += 1f)
			{
				float arg = num3 / 167f;
				Color color = blipColorFunc(arg);
				sb.Draw(TextureAssets.ColorBlip.Value, new Vector2(num + num3 * drawScale, num2), null, color, 0f, Vector2.Zero, drawScale, SpriteEffects.None, 0f);
			}
			rectangle.X = (int)num - 2;
			rectangle.Y = (int)num2;
			rectangle.Width -= 4;
			rectangle.Height -= 8;
			bool flag = rectangle.Contains(new Point(Main.mouseX, Main.mouseY));
			this._isReallyMouseOvered = flag;
			if (this.IgnoresMouseInteraction)
			{
				flag = false;
			}
			if (lockMode == 2)
			{
				flag = false;
			}
			if (flag || lockMode == 1)
			{
				sb.Draw(TextureAssets.ColorHighlight.Value, destinationRectangle, Main.OurFavoriteColor);
				if (!this._alreadyHovered)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				this._alreadyHovered = true;
			}
			else
			{
				this._alreadyHovered = false;
			}
			wasInBar = false;
			if (!this.IgnoresMouseInteraction)
			{
				sb.Draw(TextureAssets.ColorSlider.Value, new Vector2(num + 167f * drawScale * sliderPosition, num2 + 4f * drawScale), null, Color.White, 0f, new Vector2(0.5f * (float)TextureAssets.ColorSlider.Value.Width, 0.5f * (float)TextureAssets.ColorSlider.Value.Height), drawScale, SpriteEffects.None, 0f);
				if (Main.mouseX >= rectangle.X && Main.mouseX <= rectangle.X + rectangle.Width)
				{
					wasInBar = flag;
					return (float)(Main.mouseX - rectangle.X) / (float)rectangle.Width;
				}
			}
			if (rectangle.X >= Main.mouseX)
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x04006E72 RID: 28274
		private Color _color;

		// Token: 0x04006E73 RID: 28275
		private LocalizedText _textKey;

		// Token: 0x04006E74 RID: 28276
		private Func<float> _getStatusTextAct;

		// Token: 0x04006E75 RID: 28277
		private Action<float> _slideKeyboardAction;

		// Token: 0x04006E76 RID: 28278
		private Func<float, Color> _blipFunc;

		// Token: 0x04006E77 RID: 28279
		private Action _slideGamepadAction;

		// Token: 0x04006E78 RID: 28280
		private const bool BOTHER_WITH_TEXT = false;

		// Token: 0x04006E79 RID: 28281
		private bool _isReallyMouseOvered;

		// Token: 0x04006E7A RID: 28282
		private bool _alreadyHovered;

		// Token: 0x04006E7B RID: 28283
		private bool _soundedUsage;
	}
}
