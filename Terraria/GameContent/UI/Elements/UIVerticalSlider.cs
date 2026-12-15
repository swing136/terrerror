using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameInput;

namespace Terraria.GameContent.UI.Elements
{
	// Token: 0x02000861 RID: 2145
	public class UIVerticalSlider : UISliderBase
	{
		// Token: 0x060042D6 RID: 17110 RVA: 0x00641C68 File Offset: 0x0063FE68
		public UIVerticalSlider(Func<float> getStatus, Action<float> setStatusKeyboard, Action setStatusGamepad, Color color)
		{
			Func<float> getSliderValue;
			if (getStatus == null)
			{
				getSliderValue = (() => 0f);
			}
			else
			{
				getSliderValue = getStatus;
			}
			this._getSliderValue = getSliderValue;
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
			this._slideGamepadAction = setStatusGamepad;
			this._isReallyMouseOvered = false;
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x00641CF8 File Offset: 0x0063FEF8
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			UISliderBase.CurrentAimedSlider = null;
			if (!Main.mouseLeft || PlayerInput.IgnoreMouseInterface)
			{
				UISliderBase.CurrentLockedSlider = null;
			}
			base.GetUsageLevel();
			this.FillPercent = this._getSliderValue();
			float fillPercent = this.FillPercent;
			bool flag = false;
			if (this.DrawValueBarDynamicWidth(spriteBatch, out fillPercent))
			{
				flag = true;
			}
			if (UISliderBase.CurrentLockedSlider == this || flag)
			{
				UISliderBase.CurrentAimedSlider = this;
				if (PlayerInput.Triggers.Current.MouseLeft && !PlayerInput.UsingGamepad && UISliderBase.CurrentLockedSlider == this)
				{
					this._slideKeyboardAction(fillPercent);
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

		// Token: 0x060042D8 RID: 17112 RVA: 0x00641DE4 File Offset: 0x0063FFE4
		private bool DrawValueBarDynamicWidth(SpriteBatch spriteBatch, out float sliderValueThatWasSet)
		{
			sliderValueThatWasSet = 0f;
			Texture2D value = TextureAssets.ColorBar.Value;
			Rectangle rectangle = base.GetDimensions().ToRectangle();
			Rectangle rectangle2 = new Rectangle(5, 4, 4, 4);
			Utils.DrawSplicedPanel(spriteBatch, value, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, rectangle2.X, rectangle2.Width, rectangle2.Y, rectangle2.Height, Color.White);
			Rectangle rectangle3 = rectangle;
			rectangle3.X += rectangle2.Left;
			rectangle3.Width -= rectangle2.Right;
			rectangle3.Y += rectangle2.Top;
			rectangle3.Height -= rectangle2.Bottom;
			Texture2D value2 = TextureAssets.MagicPixel.Value;
			Rectangle value3 = new Rectangle(0, 0, 1, 1);
			spriteBatch.Draw(value2, rectangle3, new Rectangle?(value3), this.EmptyColor);
			Rectangle rectangle4 = rectangle3;
			rectangle4.Height = (int)((float)rectangle4.Height * this.FillPercent);
			rectangle4.Y += rectangle3.Height - rectangle4.Height;
			spriteBatch.Draw(value2, rectangle4, new Rectangle?(value3), this.FilledColor);
			Vector2 center = new Vector2((float)(rectangle4.Center.X + 1), (float)rectangle4.Top);
			Vector2 size = new Vector2((float)(rectangle4.Width + 16), 4f);
			Rectangle rectangle5 = Utils.CenteredRectangle(center, size);
			Rectangle destinationRectangle = rectangle5;
			destinationRectangle.Inflate(2, 2);
			spriteBatch.Draw(value2, destinationRectangle, new Rectangle?(value3), Color.Black);
			spriteBatch.Draw(value2, rectangle5, new Rectangle?(value3), Color.White);
			Rectangle rectangle6 = rectangle3;
			rectangle6.Inflate(4, 0);
			bool flag = rectangle6.Contains(Main.MouseScreen.ToPoint()) && !PlayerInput.IgnoreMouseInterface;
			this._isReallyMouseOvered = flag;
			bool flag2 = flag;
			if (this.IgnoresMouseInteraction)
			{
				flag2 = false;
			}
			int usageLevel = base.GetUsageLevel();
			if (usageLevel == 2)
			{
				flag2 = false;
			}
			if (usageLevel == 1)
			{
				flag2 = true;
			}
			if (flag2 || usageLevel == 1)
			{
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
			if (flag2)
			{
				sliderValueThatWasSet = Utils.GetLerpValue((float)rectangle3.Bottom, (float)rectangle3.Top, (float)Main.mouseY, true);
				return true;
			}
			return false;
		}

		// Token: 0x04006DDC RID: 28124
		public float FillPercent;

		// Token: 0x04006DDD RID: 28125
		public Color FilledColor = Main.OurFavoriteColor;

		// Token: 0x04006DDE RID: 28126
		public Color EmptyColor = Color.Black;

		// Token: 0x04006DDF RID: 28127
		private Func<float> _getSliderValue;

		// Token: 0x04006DE0 RID: 28128
		private Action<float> _slideKeyboardAction;

		// Token: 0x04006DE1 RID: 28129
		private Action _slideGamepadAction;

		// Token: 0x04006DE2 RID: 28130
		private bool _isReallyMouseOvered;

		// Token: 0x04006DE3 RID: 28131
		private bool _soundedUsage;

		// Token: 0x04006DE4 RID: 28132
		private bool _alreadyHovered;
	}
}
