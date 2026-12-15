using System;
using Steamworks;
using Terraria.GameInput;
using Terraria.Social.Base;
using Terraria.UI.Gamepad;

namespace Terraria.Social.Steam
{
	// Token: 0x020002E2 RID: 738
	public class PlatformSocialModule : PlatformSocialModule
	{
		// Token: 0x06002352 RID: 9042 RVA: 0x00531134 File Offset: 0x0052F334
		public override void Initialize()
		{
			if (Main.dedServ)
			{
				return;
			}
			bool flag = PlayerInput.UseSteamDeckIfPossible = SteamUtils.IsSteamRunningOnSteamDeck();
			if (flag)
			{
				PlayerInput.SettingsForUI.SetCursorMode(CursorMode.Gamepad);
				PlayerInput.CurrentInputMode = InputMode.XBoxGamepadUI;
				GamepadMainMenuHandler.MoveCursorOnNextRun = true;
				PlayerInput.PreventFirstMousePositionGrab = true;
			}
			if (flag)
			{
				Main.graphics.PreferredBackBufferWidth = (Main.screenWidth = 1280);
				Main.graphics.PreferredBackBufferHeight = (Main.screenHeight = 800);
				Main.startFullscreen = true;
				Main.toggleFullscreen = true;
				Main.screenBorderless = false;
				Main.screenMaximized = false;
				Main.InitialMapScale = (Main.MapScale = 0.73f);
				Main.UIScale = 1.07f;
			}
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}
	}
}
