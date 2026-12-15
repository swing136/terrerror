using System;
using System.Windows.Forms;
using ReLogic.OS;
using Terraria.Testing;

namespace Terraria
{
	// Token: 0x020000CB RID: 203
	public static class FocusHelper
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x004282F8 File Offset: 0x004264F8
		public static bool GameplayActive
		{
			get
			{
				return FocusHelper.IsSelectedApplication && !Main.gamePaused;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0042830B File Offset: 0x0042650B
		public static bool AllowAudioUnfocused
		{
			get
			{
				return Main.SettingPlayWhenUnfocused;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x00428312 File Offset: 0x00426512
		public static bool AllowSkyMovement
		{
			get
			{
				return FocusHelper.GameplayActive;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x00428319 File Offset: 0x00426519
		public static bool AllowTileDrawingToEmitEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x00428319 File Offset: 0x00426519
		public static bool AllowPlayerToEmitEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x00428319 File Offset: 0x00426519
		public static bool AllowWorldItemsToEmitEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x00428323 File Offset: 0x00426523
		public static bool PauseSkies
		{
			get
			{
				return !FocusHelper.GameplayActive;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00428312 File Offset: 0x00426512
		public static bool UpdateVisualEffects
		{
			get
			{
				return FocusHelper.GameplayActive;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x00428323 File Offset: 0x00426523
		public static bool PauseLiquidRenderer
		{
			get
			{
				return !FocusHelper.GameplayActive;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x00428319 File Offset: 0x00426519
		public static bool AllowMiscDustEffects
		{
			get
			{
				return !WorldUpdateStepper.DrawnThisUpdate;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x0042832D File Offset: 0x0042652D
		public static bool PausePlayerBalloonAnimations
		{
			get
			{
				return !FocusHelper.IsSelectedApplication || (Main.ingameOptionsWindow && Main.autoPause);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x00428312 File Offset: 0x00426512
		public static bool AllowRain
		{
			get
			{
				return FocusHelper.GameplayActive;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x00428348 File Offset: 0x00426548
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

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x00428386 File Offset: 0x00426586
		public static bool UpdateBackgroundThunder
		{
			get
			{
				return FocusHelper.IsSelectedApplication || Main.SettingPlayWhenUnfocused;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00428396 File Offset: 0x00426596
		public static bool AllowMusic
		{
			get
			{
				return FocusHelper.IsSelectedApplication || FocusHelper.AllowAudioUnfocused;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x004283A6 File Offset: 0x004265A6
		public static bool PauseSounds
		{
			get
			{
				return !FocusHelper.GameplayActive && Main.netMode == 0;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x004283B9 File Offset: 0x004265B9
		public static bool QuietAmbientSounds
		{
			get
			{
				return !FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x004283C3 File Offset: 0x004265C3
		public static bool AllowInputProcessing
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x004283CA File Offset: 0x004265CA
		public static bool AllowInputProcessingForGamepad
		{
			get
			{
				return FocusHelper.AllowInputProcessing || Main.AllowUnfocusedInputOnGamepad;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x004283C3 File Offset: 0x004265C3
		public static bool LetStarsFallInMenu
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x004283C3 File Offset: 0x004265C3
		public static bool AllowDontStarveDarknessDamage
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x004283C3 File Offset: 0x004265C3
		public static bool AllowChroma
		{
			get
			{
				return FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x004283B9 File Offset: 0x004265B9
		public static bool AllowTaskbarFlash
		{
			get
			{
				return !FocusHelper.IsSelectedApplication;
			}
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x004283DC File Offset: 0x004265DC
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

		// Token: 0x04001245 RID: 4677
		public static bool IsSelectedApplication;
	}
}
