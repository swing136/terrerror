using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x02000062 RID: 98
	public struct GamePadState
	{
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00022AF1 File Offset: 0x00020CF1
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x00022AF9 File Offset: 0x00020CF9
		public bool IsConnected { get; internal set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00022B02 File Offset: 0x00020D02
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x00022B0A File Offset: 0x00020D0A
		public int PacketNumber { get; internal set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x00022B13 File Offset: 0x00020D13
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x00022B1B File Offset: 0x00020D1B
		public GamePadButtons Buttons { get; internal set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x00022B24 File Offset: 0x00020D24
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x00022B2C File Offset: 0x00020D2C
		public GamePadDPad DPad { get; internal set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00022B35 File Offset: 0x00020D35
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x00022B3D File Offset: 0x00020D3D
		public GamePadThumbSticks ThumbSticks { get; internal set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00022B46 File Offset: 0x00020D46
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x00022B4E File Offset: 0x00020D4E
		public GamePadTriggers Triggers { get; internal set; }

		// Token: 0x0600104F RID: 4175 RVA: 0x00022B58 File Offset: 0x00020D58
		public GamePadState(GamePadThumbSticks thumbSticks, GamePadTriggers triggers, GamePadButtons buttons, GamePadDPad dPad)
		{
			this = default(GamePadState);
			if (triggers.Left > 0.11764706f)
			{
				buttons.buttons |= Microsoft.Xna.Framework.Input.Buttons.LeftTrigger;
			}
			if (triggers.Right > 0.11764706f)
			{
				buttons.buttons |= Microsoft.Xna.Framework.Input.Buttons.RightTrigger;
			}
			buttons.buttons |= GamePadState.StickToButtons(thumbSticks.Left, Microsoft.Xna.Framework.Input.Buttons.LeftThumbstickLeft, Microsoft.Xna.Framework.Input.Buttons.LeftThumbstickRight, Microsoft.Xna.Framework.Input.Buttons.LeftThumbstickUp, Microsoft.Xna.Framework.Input.Buttons.LeftThumbstickDown, 0.23953247f);
			buttons.buttons |= GamePadState.StickToButtons(thumbSticks.Right, Microsoft.Xna.Framework.Input.Buttons.RightThumbstickLeft, Microsoft.Xna.Framework.Input.Buttons.RightThumbstickRight, Microsoft.Xna.Framework.Input.Buttons.RightThumbstickUp, Microsoft.Xna.Framework.Input.Buttons.RightThumbstickDown, 0.26516724f);
			this.ThumbSticks = thumbSticks;
			this.Triggers = triggers;
			this.Buttons = buttons;
			this.DPad = dPad;
			this.IsConnected = true;
			this.PacketNumber = 0;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00022C33 File Offset: 0x00020E33
		public GamePadState(Vector2 leftThumbStick, Vector2 rightThumbStick, float leftTrigger, float rightTrigger, params Buttons[] buttons)
		{
			this = new GamePadState(new GamePadThumbSticks(leftThumbStick, rightThumbStick), new GamePadTriggers(leftTrigger, rightTrigger), GamePadButtons.FromButtonArray(buttons), GamePadDPad.FromButtonArray(buttons));
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00022C58 File Offset: 0x00020E58
		public bool IsButtonDown(Buttons button)
		{
			return (this.Buttons.buttons & button) == button;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00022C6A File Offset: 0x00020E6A
		public bool IsButtonUp(Buttons button)
		{
			return (this.Buttons.buttons & button) != button;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x00022C80 File Offset: 0x00020E80
		private static Buttons StickToButtons(Vector2 stick, Buttons left, Buttons right, Buttons up, Buttons down, float DeadZoneSize)
		{
			Buttons buttons = (Buttons)0;
			if (stick.X > DeadZoneSize)
			{
				buttons |= right;
			}
			if (stick.X < -DeadZoneSize)
			{
				buttons |= left;
			}
			if (stick.Y > DeadZoneSize)
			{
				buttons |= up;
			}
			if (stick.Y < -DeadZoneSize)
			{
				buttons |= down;
			}
			return buttons;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00022CCC File Offset: 0x00020ECC
		public static bool operator ==(GamePadState left, GamePadState right)
		{
			return left.IsConnected == right.IsConnected && left.PacketNumber == right.PacketNumber && left.Buttons == right.Buttons && left.DPad == right.DPad && left.ThumbSticks == right.ThumbSticks && left.Triggers == right.Triggers;
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x00022D4D File Offset: 0x00020F4D
		public static bool operator !=(GamePadState left, GamePadState right)
		{
			return !(left == right);
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x00022D59 File Offset: 0x00020F59
		public override bool Equals(object obj)
		{
			return obj is GamePadState && this == (GamePadState)obj;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x00022D76 File Offset: 0x00020F76
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00022D88 File Offset: 0x00020F88
		public override string ToString()
		{
			return base.ToString();
		}
	}
}
