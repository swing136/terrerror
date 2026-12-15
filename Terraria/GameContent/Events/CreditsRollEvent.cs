using System;
using Terraria.GameContent.Skies;
using Terraria.Graphics.Effects;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009E6 RID: 2534
	public class CreditsRollEvent
	{
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06004BCE RID: 19406 RVA: 0x006BBB9C File Offset: 0x006B9D9C
		public static bool IsEventOngoing
		{
			get
			{
				return CreditsRollEvent._creditsRollRemainingTime > 0;
			}
		}

		// Token: 0x06004BCF RID: 19407 RVA: 0x006BBBA8 File Offset: 0x006B9DA8
		public static void TryStartingCreditsRoll()
		{
			CreditsRollEvent._creditsRollRemainingTime = 28800;
			CreditsRollSky creditsRollSky = SkyManager.Instance["CreditsRoll"] as CreditsRollSky;
			if (creditsRollSky != null)
			{
				CreditsRollEvent._creditsRollRemainingTime = creditsRollSky.AmountOfTimeNeededForFullPlay;
			}
			if (Main.netMode == 2)
			{
				NetMessage.SendData(140, -1, -1, null, 0, (float)CreditsRollEvent._creditsRollRemainingTime, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x06004BD0 RID: 19408 RVA: 0x006BBC0C File Offset: 0x006B9E0C
		public static void SendCreditsRollRemainingTimeToPlayer(int playerIndex)
		{
			if (CreditsRollEvent._creditsRollRemainingTime == 0)
			{
				return;
			}
			if (Main.netMode == 2)
			{
				NetMessage.SendData(140, playerIndex, -1, null, 0, (float)CreditsRollEvent._creditsRollRemainingTime, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x06004BD1 RID: 19409 RVA: 0x006BBC4A File Offset: 0x006B9E4A
		public static void UpdateTime()
		{
			CreditsRollEvent._creditsRollRemainingTime = Utils.Clamp<int>(CreditsRollEvent._creditsRollRemainingTime - 1, 0, 28800);
		}

		// Token: 0x06004BD2 RID: 19410 RVA: 0x006BBC63 File Offset: 0x006B9E63
		public static void Reset()
		{
			CreditsRollEvent._creditsRollRemainingTime = 0;
		}

		// Token: 0x06004BD3 RID: 19411 RVA: 0x006BBC6B File Offset: 0x006B9E6B
		public static void SetRemainingTimeDirect(int time)
		{
			CreditsRollEvent._creditsRollRemainingTime = Utils.Clamp<int>(time, 0, 28800);
		}

		// Token: 0x040074E0 RID: 29920
		private const int MAX_TIME_FOR_CREDITS_ROLL_IN_FRAMES = 28800;

		// Token: 0x040074E1 RID: 29921
		private static int _creditsRollRemainingTime;
	}
}
