using System;
using Steamworks;
using Terraria.GameInput;
using Terraria.Social.Base;
using Terraria.UI.Gamepad;

namespace Terraria.Social.Steam
{
	// Token: 0x02000334 RID: 820
	public class PlatformSocialModule : PlatformSocialModule
	{
		// Token: 0x060026FF RID: 9983 RVA: 0x00558780 File Offset: 0x00556980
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

		// Token: 0x06002700 RID: 9984 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}
	}
}
