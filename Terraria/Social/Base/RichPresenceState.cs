using System;
using Terraria.GameContent.UI.States;

namespace Terraria.Social.Base
{
	// Token: 0x0200035C RID: 860
	public class RichPresenceState : IEquatable<RichPresenceState>
	{
		// Token: 0x060027ED RID: 10221 RVA: 0x0055BC72 File Offset: 0x00559E72
		public bool Equals(RichPresenceState other)
		{
			return this.GameMode == other.GameMode;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x0055BC88 File Offset: 0x00559E88
		public static RichPresenceState GetCurrentState()
		{
			RichPresenceState richPresenceState = new RichPresenceState();
			if (Main.gameMenu)
			{
				bool flag = Main.MenuUI.CurrentState is UICharacterCreation;
				bool flag2 = Main.MenuUI.CurrentState is UIWorldCreation;
				if (flag)
				{
					richPresenceState.GameMode = RichPresenceState.GameModeState.CreatingPlayer;
				}
				else if (flag2)
				{
					richPresenceState.GameMode = RichPresenceState.GameModeState.CreatingWorld;
				}
				else
				{
					richPresenceState.GameMode = RichPresenceState.GameModeState.InMainMenu;
				}
			}
			else if (Main.netMode == 0)
			{
				richPresenceState.GameMode = RichPresenceState.GameModeState.PlayingSingle;
			}
			else
			{
				richPresenceState.GameMode = RichPresenceState.GameModeState.PlayingMulti;
			}
			return richPresenceState;
		}

		// Token: 0x04001FF8 RID: 8184
		public RichPresenceState.GameModeState GameMode;

		// Token: 0x0200035D RID: 861
		public enum GameModeState
		{
			// Token: 0x04001FFA RID: 8186
			InMainMenu,
			// Token: 0x04001FFB RID: 8187
			CreatingPlayer,
			// Token: 0x04001FFC RID: 8188
			CreatingWorld,
			// Token: 0x04001FFD RID: 8189
			PlayingSingle,
			// Token: 0x04001FFE RID: 8190
			PlayingMulti
		}
	}
}
