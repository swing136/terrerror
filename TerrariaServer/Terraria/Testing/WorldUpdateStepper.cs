using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria.GameInput;

namespace Terraria.Testing
{
	// Token: 0x02000289 RID: 649
	public static class WorldUpdateStepper
	{
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x00529304 File Offset: 0x00527504
		// (set) Token: 0x060020CA RID: 8394 RVA: 0x0052930B File Offset: 0x0052750B
		public static bool Paused { get; private set; }

		// Token: 0x060020CB RID: 8395 RVA: 0x00529314 File Offset: 0x00527514
		public static bool ShouldUpdateWorld()
		{
			bool flag;
			bool flag2;
			WorldUpdateStepper.GetStepKeyState(out flag, out flag2);
			if (!flag)
			{
				WorldUpdateStepper.StepHeldCount = 0;
			}
			return !WorldUpdateStepper.Paused || (flag && ++WorldUpdateStepper.StepHeldCount >= 12 && WorldUpdateStepper.StepHeldCount % 2 == 0) || (flag2 && !flag);
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x00529364 File Offset: 0x00527564
		private static void GetStepKeyState(out bool down, out bool wasDown)
		{
			down = (Main.keyState.IsKeyDown(Keys.End) || Main.keyState.IsKeyDown(Keys.Add) || PlayerInput.MouseInfo.XButton1 == ButtonState.Pressed);
			wasDown = (Main.oldKeyState.IsKeyDown(Keys.End) || Main.oldKeyState.IsKeyDown(Keys.Add) || PlayerInput.MouseInfoOld.XButton1 == ButtonState.Pressed);
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x005293CD File Offset: 0x005275CD
		public static void TogglePaused()
		{
			WorldUpdateStepper.Paused = !WorldUpdateStepper.Paused;
			WorldUpdateStepper.StartUpdateCount = Main.GameUpdateCount;
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x005293E8 File Offset: 0x005275E8
		internal static void DrawHUD()
		{
			if (!WorldUpdateStepper.Paused || RecordReplay.Mode == RecordReplay.ReplayMode.Replaying)
			{
				return;
			}
			Vector2 pos = Main.ScreenSize.ToVector2() - new Vector2(5f, 22f);
			Utils.DrawBorderString(Main.spriteBatch, "Updates Since Paused: " + (int)(Main.GameUpdateCount - WorldUpdateStepper.StartUpdateCount), pos, Color.White, 1f, 1f, 0f, -1);
		}

		// Token: 0x04001BFB RID: 7163
		public static bool DrawnThisUpdate;

		// Token: 0x04001BFD RID: 7165
		private static uint StartUpdateCount;

		// Token: 0x04001BFE RID: 7166
		private static int StepHeldCount;
	}
}
