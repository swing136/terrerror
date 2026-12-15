using System;
using Terraria.GameContent.UI.States;

namespace Terraria.Social.Base
{
	// Token: 0x02000310 RID: 784
	public class RichPresenceState : IEquatable<RichPresenceState>
	{
		// Token: 0x0600244E RID: 9294 RVA: 0x0053482D File Offset: 0x00532A2D
		public bool Equals(RichPresenceState other)
		{
			return this.GameMode == other.GameMode;
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x00534840 File Offset: 0x00532A40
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

		// Token: 0x04001D98 RID: 7576
		public RichPresenceState.GameModeState GameMode;

		// Token: 0x02000311 RID: 785
		public enum GameModeState
		{
			// Token: 0x04001D9A RID: 7578
			InMainMenu,
			// Token: 0x04001D9B RID: 7579
			CreatingPlayer,
			// Token: 0x04001D9C RID: 7580
			CreatingWorld,
			// Token: 0x04001D9D RID: 7581
			PlayingSingle,
			// Token: 0x04001D9E RID: 7582
			PlayingMulti
		}
	}
}
