using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria.GameInput;

namespace Terraria.Testing
{
	// Token: 0x020002C3 RID: 707
	public static class WorldUpdateStepper
	{
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x0054D9BB File Offset: 0x0054BBBB
		// (set) Token: 0x060023E4 RID: 9188 RVA: 0x0054D9C2 File Offset: 0x0054BBC2
		public static bool Paused { get; private set; }

		// Token: 0x060023E5 RID: 9189 RVA: 0x0054D9CC File Offset: 0x0054BBCC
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

		// Token: 0x060023E6 RID: 9190 RVA: 0x0054DA1C File Offset: 0x0054BC1C
		private static void GetStepKeyState(out bool down, out bool wasDown)
		{
			down = (Main.keyState.IsKeyDown(Keys.End) || Main.keyState.IsKeyDown(Keys.Add) || PlayerInput.MouseInfo.XButton1 == ButtonState.Pressed);
			wasDown = (Main.oldKeyState.IsKeyDown(Keys.End) || Main.oldKeyState.IsKeyDown(Keys.Add) || PlayerInput.MouseInfoOld.XButton1 == ButtonState.Pressed);
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0054DA85 File Offset: 0x0054BC85
		public static void TogglePaused()
		{
			WorldUpdateStepper.Paused = !WorldUpdateStepper.Paused;
			WorldUpdateStepper.StartUpdateCount = Main.GameUpdateCount;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x0054DAA0 File Offset: 0x0054BCA0
		internal static void DrawHUD()
		{
			if (!WorldUpdateStepper.Paused || RecordReplay.Mode == RecordReplay.ReplayMode.Replaying)
			{
				return;
			}
			Vector2 pos = Main.ScreenSize.ToVector2() - new Vector2(5f, 22f);
			Utils.DrawBorderString(Main.spriteBatch, "Updates Since Paused: " + (int)(Main.GameUpdateCount - WorldUpdateStepper.StartUpdateCount), pos, Color.White, 1f, 1f, 0f, -1);
		}

		// Token: 0x04001DB7 RID: 7607
		public static bool DrawnThisUpdate;

		// Token: 0x04001DB9 RID: 7609
		private static uint StartUpdateCount;

		// Token: 0x04001DBA RID: 7610
		private static int StepHeldCount;
	}
}
