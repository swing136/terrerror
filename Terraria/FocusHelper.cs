using System;
using System.Windows.Forms;
using ReLogic.OS;
using Terraria.Testing;

namespace Terraria
{
	// Token: 0x02000028 RID: 40
	public static class FocusHelper
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		public static bool GameplayActive
		{
			get
			{
				return FocusHelper.IsSelectedApplication && !Main.gamePaused;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000FC RID: 252 RVA: 0x0000DBF7 File Offset: 0x0000BDF7
		public static bool AllowAudioUnfocused
		{
			get
			{
				return Main.SettingPlayWhenUnfocused;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000DBFE File Offset: 0x0000BDFE
		public static bool AllowSkyMovement
		{
			get
			{
				return FocusHelper.GameplayActive;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000FE RID: 254 RVA: 0x0000DC05 File Offset: 0x0000BE05
		public static bool AllowTileDrawingToEmitEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000DC05 File Offset: 0x0000BE05
		public static bool AllowPlayerToEmitEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000DC05 File Offset: 0x0000BE05
		public static bool AllowWorldItemsToEmitEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000DC0F File Offset: 0x0000BE0F
		public static bool PauseSkies
		{
			get
			{
				return !FocusHelper.GameplayActive;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000DBFE File Offset: 0x0000BDFE
		public static bool UpdateVisualEffects
		{
			get
			{
				return FocusHelper.GameplayActive;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000DC0F File Offset: 0x0000BE0F
		public static bool PauseLiquidRenderer
		{
			get
			{
				return !FocusHelper.GameplayActive;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000DC05 File Offset: 0x0000BE05
		public static bool AllowMiscDustEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000DC19 File Offset: 0x0000BE19
		public static bool PausePlayerBalloonAnimations
		{
			get
			{
				return !FocusHelper.IsSelectedApplication || (Main.ingameOptionsWindow && Main.autoPause);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000DBFE File Offset: 0x0000BDFE
		public static bool AllowRain
		{
			get
			{
				return FocusHelper.GameplayActive;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000DC34 File Offset: 0x0000BE34
		public static bool AllowCountingPlayerTime
		{
			get
			{
				bool flag = Main.gamePaused && !FocusHelper.IsSelectedApplication;
				bool result = Main.instance.IsActive && !flag;
				if (Main.gameMenu)
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000DC72 File Offset: 0x0000BE72
		public static bool UpdateBackgroundThunder
		{
			get
			{
				return FocusHelper.IsSelectedApplication || Main.SettingPlayWhenUnfocused;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000DC82 File Offset: 0x0000BE82
		public static bool AllowMusic
		{
			get
			{
				return FocusHelper.IsSelectedApplication || FocusHelper.AllowAudioUnfocused;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000DC92 File Offset: 0x0000BE92
		public static bool PauseSounds
		{
			get
			{
				return !FocusHelper.GameplayActive && Main.netMode == 0;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000DCA5 File Offset: 0x0000BEA5
		public static bool QuietAmbientSounds
		{
			get
			{
				return !FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		public static bool AllowInputProcessing
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000DCB6 File Offset: 0x0000BEB6
		public static bool AllowInputProcessingForGamepad
		{
			get
			{
				return FocusHelper.AllowInputProcessing || Main.AllowUnfocusedInputOnGamepad;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		public static bool LetStarsFallInMenu
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		public static bool AllowDontStarveDarknessDamage
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000110 RID: 272 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		public static bool AllowChroma
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000DCA5 File Offset: 0x0000BEA5
		public static bool AllowTaskbarFlash
		{
			get
			{
				return !FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000DCC8 File Offset: 0x0000BEC8
		public static void UpdateFocus(out bool wantsToPause)
		{
			if (!FocusHelper.AllowInputProcessing)
			{
				Main.LocalPlayer.delayUseItem = true;
			}
			FocusHelper.IsSelectedApplication = Main.instance.IsActive;
			bool flag = !Main.SettingPlayWhenUnfocused;
			wantsToPause = (!FocusHelper.IsSelectedApplication && Main.netMode == 0 && flag);
			if (Platform.IsWindows)
			{
				System.Windows.Forms.Form form = System.Windows.Forms.Control.FromHandle(Main.instance.Window.Handle) as System.Windows.Forms.Form;
				bool flag2 = form.WindowState == FormWindowState.Minimized;
				bool flag3 = System.Windows.Forms.Form.ActiveForm == form;
				FocusHelper.IsSelectedApplication = (FocusHelper.IsSelectedApplication || flag3);
				if (flag2)
				{
					FocusHelper.IsSelectedApplication = false;
				}
			}
			if (!FocusHelper.IsSelectedApplication)
			{
				if (!Platform.IsOSX)
				{
					Main.instance.IsMouseVisible = true;
				}
				return;
			}
			if (!Platform.IsOSX)
			{
				Main.instance.IsMouseVisible = false;
			}
			if (Platform.IsWindows && Main.instance.ReHideCursor)
			{
				Main.instance.IsMouseVisible = false;
				Main.instance.ReHideCursor = false;
				IMouseNotifier mouseNotifier = Platform.Get<IMouseNotifier>();
				if (mouseNotifier != null)
				{
					mouseNotifier.ForceCursorHidden();
				}
			}
		}

		// Token: 0x040000C1 RID: 193
		public static bool IsSelectedApplication;
	}
}
