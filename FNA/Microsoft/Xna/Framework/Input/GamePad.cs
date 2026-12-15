using System;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x0200005D RID: 93
	public static class GamePad
	{
		// Token: 0x06000FD0 RID: 4048 RVA: 0x000224BC File Offset: 0x000206BC
		private static int DetermineNumGamepads()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("FNA_GAMEPAD_NUM_GAMEPADS");
			int num;
			if (!string.IsNullOrEmpty(environmentVariable) && int.TryParse(environmentVariable, out num) && num >= 0)
			{
				return num;
			}
			return Enum.GetNames(typeof(PlayerIndex)).Length;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x000224FD File Offset: 0x000206FD
		public static GamePadCapabilities GetCapabilities(PlayerIndex playerIndex)
		{
			return FNAPlatform.GetGamePadCapabilities((int)playerIndex);
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0002250A File Offset: 0x0002070A
		public static GamePadState GetState(PlayerIndex playerIndex)
		{
			return FNAPlatform.GetGamePadState((int)playerIndex, GamePadDeadZone.IndependentAxes);
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00022518 File Offset: 0x00020718
		public static GamePadState GetState(PlayerIndex playerIndex, GamePadDeadZone deadZoneMode)
		{
			return FNAPlatform.GetGamePadState((int)playerIndex, deadZoneMode);
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x00022526 File Offset: 0x00020726
		public static bool SetVibration(PlayerIndex playerIndex, float leftMotor, float rightMotor)
		{
			return FNAPlatform.SetGamePadVibration((int)playerIndex, leftMotor, rightMotor);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x00022535 File Offset: 0x00020735
		public static string GetGUIDEXT(PlayerIndex playerIndex)
		{
			return FNAPlatform.GetGamePadGUID((int)playerIndex);
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00022542 File Offset: 0x00020742
		public static void SetLightBarEXT(PlayerIndex playerIndex, Color color)
		{
			FNAPlatform.SetGamePadLightBar((int)playerIndex, color);
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00022550 File Offset: 0x00020750
		public static bool SetTriggerVibrationEXT(PlayerIndex playerIndex, float leftTrigger, float rightTrigger)
		{
			return FNAPlatform.SetGamePadTriggerVibration((int)playerIndex, leftTrigger, rightTrigger);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0002255F File Offset: 0x0002075F
		public static bool GetGyroEXT(PlayerIndex playerIndex, out Vector3 gyro)
		{
			return FNAPlatform.GetGamePadGyro((int)playerIndex, out gyro);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0002256D File Offset: 0x0002076D
		public static bool GetAccelerometerEXT(PlayerIndex playerIndex, out Vector3 accel)
		{
			return FNAPlatform.GetGamePadAccelerometer((int)playerIndex, out accel);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002257B File Offset: 0x0002077B
		internal static float ExcludeAxisDeadZone(float value, float deadZone)
		{
			if (value < -deadZone)
			{
				value += deadZone;
			}
			else
			{
				if (value <= deadZone)
				{
					return 0f;
				}
				value -= deadZone;
			}
			return value / (1f - deadZone);
		}

		// Token: 0x0400066C RID: 1644
		internal const float LeftDeadZone = 0.23953247f;

		// Token: 0x0400066D RID: 1645
		internal const float RightDeadZone = 0.26516724f;

		// Token: 0x0400066E RID: 1646
		internal const float TriggerThreshold = 0.11764706f;

		// Token: 0x0400066F RID: 1647
		internal static readonly int GAMEPAD_COUNT = GamePad.DetermineNumGamepads();
	}
}
