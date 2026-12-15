using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x0200006B RID: 107
	public struct MouseState
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x000238BC File Offset: 0x00021ABC
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x000238C4 File Offset: 0x00021AC4
		public int X { get; internal set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x000238CD File Offset: 0x00021ACD
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x000238D5 File Offset: 0x00021AD5
		public int Y { get; internal set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x000238DE File Offset: 0x00021ADE
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x000238E6 File Offset: 0x00021AE6
		public ButtonState LeftButton { get; internal set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x000238EF File Offset: 0x00021AEF
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x000238F7 File Offset: 0x00021AF7
		public ButtonState RightButton { get; internal set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x00023900 File Offset: 0x00021B00
		// (set) Token: 0x06001092 RID: 4242 RVA: 0x00023908 File Offset: 0x00021B08
		public ButtonState MiddleButton { get; internal set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x00023911 File Offset: 0x00021B11
		// (set) Token: 0x06001094 RID: 4244 RVA: 0x00023919 File Offset: 0x00021B19
		public ButtonState XButton1 { get; internal set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x00023922 File Offset: 0x00021B22
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x0002392A File Offset: 0x00021B2A
		public ButtonState XButton2 { get; internal set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x00023933 File Offset: 0x00021B33
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x0002393B File Offset: 0x00021B3B
		public int ScrollWheelValue { get; internal set; }

		// Token: 0x06001099 RID: 4249 RVA: 0x00023944 File Offset: 0x00021B44
		public MouseState(int x, int y, int scrollWheel, ButtonState leftButton, ButtonState middleButton, ButtonState rightButton, ButtonState xButton1, ButtonState xButton2)
		{
			this = default(MouseState);
			this.X = x;
			this.Y = y;
			this.ScrollWheelValue = scrollWheel;
			this.LeftButton = leftButton;
			this.MiddleButton = middleButton;
			this.RightButton = rightButton;
			this.XButton1 = xButton1;
			this.XButton2 = xButton2;
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00023998 File Offset: 0x00021B98
		public static bool operator ==(MouseState left, MouseState right)
		{
			return left.X == right.X && left.Y == right.Y && left.LeftButton == right.LeftButton && left.MiddleButton == right.MiddleButton && left.RightButton == right.RightButton && left.ScrollWheelValue == right.ScrollWheelValue && left.XButton1 == right.XButton1 && left.XButton2 == right.XButton2;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00023A27 File Offset: 0x00021C27
		public static bool operator !=(MouseState left, MouseState right)
		{
			return !(left == right);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00023A33 File Offset: 0x00021C33
		public override bool Equals(object obj)
		{
			return obj is MouseState && this == (MouseState)obj;
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00023A50 File Offset: 0x00021C50
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00023A64 File Offset: 0x00021C64
		public override string ToString()
		{
			string text = string.Empty;
			if (this.LeftButton == ButtonState.Pressed)
			{
				text = "Left";
			}
			if (this.RightButton == ButtonState.Pressed)
			{
				if (text.Length > 0)
				{
					text += " ";
				}
				text += "Right";
			}
			if (this.MiddleButton == ButtonState.Pressed)
			{
				if (text.Length > 0)
				{
					text += " ";
				}
				text += "Middle";
			}
			if (this.XButton1 == ButtonState.Pressed)
			{
				if (text.Length > 0)
				{
					text += " ";
				}
				text += "XButton1";
			}
			if (this.XButton2 == ButtonState.Pressed)
			{
				if (text.Length > 0)
				{
					text += " ";
				}
				text += "XButton2";
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "None";
			}
			return string.Format("[MouseState X={0}, Y={1}, Buttons={2}, Wheel={3}]", new object[]
			{
				this.X,
				this.Y,
				text,
				this.ScrollWheelValue
			});
		}
	}
}
