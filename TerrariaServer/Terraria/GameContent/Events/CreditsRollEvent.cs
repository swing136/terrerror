using System;
using Terraria.GameContent.Skies;
using Terraria.Graphics.Effects;

namespace Terraria.GameContent.Events
{
	// Token: 0x020008DE RID: 2270
	public class CreditsRollEvent
	{
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060045C0 RID: 17856 RVA: 0x0066D0EE File Offset: 0x0066B2EE
		public static bool IsEventOngoing
		{
			get
			{
				return CreditsRollEvent._creditsRollRemainingTime > 0;
			}
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x0066D0F8 File Offset: 0x0066B2F8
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

		// Token: 0x060045C2 RID: 17858 RVA: 0x0066D15C File Offset: 0x0066B35C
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

		// Token: 0x060045C3 RID: 17859 RVA: 0x0066D19A File Offset: 0x0066B39A
		public static void UpdateTime()
		{
			CreditsRollEvent._creditsRollRemainingTime = Utils.Clamp<int>(CreditsRollEvent._creditsRollRemainingTime - 1, 0, 28800);
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x0066D1B3 File Offset: 0x0066B3B3
		public static void Reset()
		{
			CreditsRollEvent._creditsRollRemainingTime = 0;
		}

		// Token: 0x060045C5 RID: 17861 RVA: 0x0066D1BB File Offset: 0x0066B3BB
		public static void SetRemainingTimeDirect(int time)
		{
			CreditsRollEvent._creditsRollRemainingTime = Utils.Clamp<int>(time, 0, 28800);
		}

		// Token: 0x040070C9 RID: 28873
		private const int MAX_TIME_FOR_CREDITS_ROLL_IN_FRAMES = 28800;

		// Token: 0x040070CA RID: 28874
		private static int _creditsRollRemainingTime;
	}
}
