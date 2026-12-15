using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x02000061 RID: 97
	public struct GamePadDPad
	{
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x00022982 File Offset: 0x00020B82
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x0002298A File Offset: 0x00020B8A
		public ButtonState Down { get; internal set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00022993 File Offset: 0x00020B93
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x0002299B File Offset: 0x00020B9B
		public ButtonState Left { get; internal set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x000229A4 File Offset: 0x00020BA4
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x000229AC File Offset: 0x00020BAC
		public ButtonState Right { get; internal set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x000229B5 File Offset: 0x00020BB5
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x000229BD File Offset: 0x00020BBD
		public ButtonState Up { get; internal set; }

		// Token: 0x0600103D RID: 4157 RVA: 0x000229C6 File Offset: 0x00020BC6
		public GamePadDPad(ButtonState upValue, ButtonState downValue, ButtonState leftValue, ButtonState rightValue)
		{
			this = default(GamePadDPad);
			this.Up = upValue;
			this.Down = downValue;
			this.Left = leftValue;
			this.Right = rightValue;
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x000229EC File Offset: 0x00020BEC
		internal static GamePadDPad FromButtonArray(params Buttons[] buttons)
		{
			ButtonState upValue = ButtonState.Released;
			ButtonState downValue = ButtonState.Released;
			ButtonState leftValue = ButtonState.Released;
			ButtonState rightValue = ButtonState.Released;
			foreach (Buttons buttons2 in buttons)
			{
				if ((buttons2 & Buttons.DPadUp) == Buttons.DPadUp)
				{
					upValue = ButtonState.Pressed;
				}
				if ((buttons2 & Buttons.DPadDown) == Buttons.DPadDown)
				{
					downValue = ButtonState.Pressed;
				}
				if ((buttons2 & Buttons.DPadLeft) == Buttons.DPadLeft)
				{
					leftValue = ButtonState.Pressed;
				}
				if ((buttons2 & Buttons.DPadRight) == Buttons.DPadRight)
				{
					rightValue = ButtonState.Pressed;
				}
			}
			return new GamePadDPad(upValue, downValue, leftValue, rightValue);
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00022A44 File Offset: 0x00020C44
		public static bool operator ==(GamePadDPad left, GamePadDPad right)
		{
			return left.Down == right.Down && left.Left == right.Left && left.Right == right.Right && left.Up == right.Up;
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00022A93 File Offset: 0x00020C93
		public static bool operator !=(GamePadDPad left, GamePadDPad right)
		{
			return !(left == right);
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x00022A9F File Offset: 0x00020C9F
		public override bool Equals(object obj)
		{
			return obj is GamePadDPad && this == (GamePadDPad)obj;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00022ABC File Offset: 0x00020CBC
		public override int GetHashCode()
		{
			return ((this.Down == ButtonState.Pressed) ? 1 : 0) + ((this.Left == ButtonState.Pressed) ? 2 : 0) + ((this.Right == ButtonState.Pressed) ? 4 : 0) + ((this.Up == ButtonState.Pressed) ? 8 : 0);
		}
	}
}
