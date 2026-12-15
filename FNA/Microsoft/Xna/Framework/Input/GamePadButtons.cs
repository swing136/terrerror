using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x0200005E RID: 94
	public struct GamePadButtons
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x000225AF File Offset: 0x000207AF
		public ButtonState A
		{
			get
			{
				if ((this.buttons & Buttons.A) != Buttons.A)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x000225C7 File Offset: 0x000207C7
		public ButtonState B
		{
			get
			{
				if ((this.buttons & Buttons.B) != Buttons.B)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x000225DF File Offset: 0x000207DF
		public ButtonState Back
		{
			get
			{
				if ((this.buttons & Buttons.Back) != Buttons.Back)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x000225F1 File Offset: 0x000207F1
		public ButtonState X
		{
			get
			{
				if ((this.buttons & Buttons.X) != Buttons.X)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00022609 File Offset: 0x00020809
		public ButtonState Y
		{
			get
			{
				if ((this.buttons & Buttons.Y) != Buttons.Y)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00022621 File Offset: 0x00020821
		public ButtonState Start
		{
			get
			{
				if ((this.buttons & Buttons.Start) != Buttons.Start)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00022633 File Offset: 0x00020833
		public ButtonState LeftShoulder
		{
			get
			{
				if ((this.buttons & Buttons.LeftShoulder) != Buttons.LeftShoulder)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0002264B File Offset: 0x0002084B
		public ButtonState LeftStick
		{
			get
			{
				if ((this.buttons & Buttons.LeftStick) != Buttons.LeftStick)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0002265D File Offset: 0x0002085D
		public ButtonState RightShoulder
		{
			get
			{
				if ((this.buttons & Buttons.RightShoulder) != Buttons.RightShoulder)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x00022675 File Offset: 0x00020875
		public ButtonState RightStick
		{
			get
			{
				if ((this.buttons & Buttons.RightStick) != Buttons.RightStick)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0002268D File Offset: 0x0002088D
		public ButtonState BigButton
		{
			get
			{
				if ((this.buttons & Buttons.BigButton) != Buttons.BigButton)
				{
					return ButtonState.Released;
				}
				return ButtonState.Pressed;
			}
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x000226A5 File Offset: 0x000208A5
		public GamePadButtons(Buttons buttons)
		{
			this.buttons = buttons;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x000226B0 File Offset: 0x000208B0
		internal static GamePadButtons FromButtonArray(params Buttons[] buttons)
		{
			Buttons buttons2 = (Buttons)0;
			foreach (Buttons buttons3 in buttons)
			{
				buttons2 |= buttons3;
			}
			return new GamePadButtons(buttons2);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x000226DD File Offset: 0x000208DD
		public static bool operator ==(GamePadButtons left, GamePadButtons right)
		{
			return left.buttons == right.buttons;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x000226ED File Offset: 0x000208ED
		public static bool operator !=(GamePadButtons left, GamePadButtons right)
		{
			return !(left == right);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x000226F9 File Offset: 0x000208F9
		public override bool Equals(object obj)
		{
			return obj is GamePadButtons && this == (GamePadButtons)obj;
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00022716 File Offset: 0x00020916
		public override int GetHashCode()
		{
			return (int)this.buttons;
		}

		// Token: 0x04000670 RID: 1648
		internal Buttons buttons;
	}
}
