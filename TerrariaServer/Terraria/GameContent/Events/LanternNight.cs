using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Effects;

namespace Terraria.GameContent.Events
{
	// Token: 0x020008E0 RID: 2272
	public class LanternNight
	{
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060045CB RID: 17867 RVA: 0x0066D298 File Offset: 0x0066B498
		public static bool LanternsUp
		{
			get
			{
				return LanternNight.GenuineLanterns || LanternNight.ManualLanterns;
			}
		}

		// Token: 0x060045CC RID: 17868 RVA: 0x0066D2A8 File Offset: 0x0066B4A8
		public static void CheckMorning()
		{
			if (LanternNight.GenuineLanterns)
			{
				LanternNight.GenuineLanterns = false;
			}
			if (LanternNight.ManualLanterns)
			{
				LanternNight.ManualLanterns = false;
			}
		}

		// Token: 0x060045CD RID: 17869 RVA: 0x0066D2D7 File Offset: 0x0066B4D7
		public static void CheckNight()
		{
			LanternNight.NaturalAttempt();
		}

		// Token: 0x060045CE RID: 17870 RVA: 0x0066D2DE File Offset: 0x0066B4DE
		public static bool LanternsCanPersist()
		{
			return !Main.dayTime && LanternNight.LanternsCanStart();
		}

		// Token: 0x060045CF RID: 17871 RVA: 0x0066D2EE File Offset: 0x0066B4EE
		public static bool LanternsCanStart()
		{
			return !WorldGen.spawnMeteor && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon && Main.invasionType == 0 && NPC.MoonLordCountdown == 0 && !LanternNight.BossIsActive();
		}

		// Token: 0x060045D0 RID: 17872 RVA: 0x0066D324 File Offset: 0x0066B524
		private static bool BossIsActive()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.active && (npc.boss || (npc.type >= 13 && npc.type <= 15)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060045D1 RID: 17873 RVA: 0x0066D370 File Offset: 0x0066B570
		private static void NaturalAttempt()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			if (!LanternNight.LanternsCanStart())
			{
				return;
			}
			bool flag = false;
			if (LanternNight.LanternNightsOnCooldown > 0)
			{
				LanternNight.LanternNightsOnCooldown--;
			}
			if (LanternNight.LanternNightsOnCooldown == 0 && NPC.downedMoonlord && Main.rand.Next(14) == 0)
			{
				flag = true;
			}
			if (!flag && LanternNight.NextNightIsLanternNight)
			{
				LanternNight.NextNightIsLanternNight = false;
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			LanternNight.GenuineLanterns = true;
			LanternNight.LanternNightsOnCooldown = Main.rand.Next(5, 11);
		}

		// Token: 0x060045D2 RID: 17874 RVA: 0x0066D3F0 File Offset: 0x0066B5F0
		public static void ToggleManualLanterns()
		{
			bool lanternsUp = LanternNight.LanternsUp;
			if (Main.netMode != 1)
			{
				LanternNight.ManualLanterns = !LanternNight.ManualLanterns;
			}
			if (lanternsUp != LanternNight.LanternsUp && Main.netMode == 2)
			{
				NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
		}

		// Token: 0x060045D3 RID: 17875 RVA: 0x0066D442 File Offset: 0x0066B642
		public static void WorldClear()
		{
			LanternNight.ManualLanterns = false;
			LanternNight.GenuineLanterns = false;
			LanternNight.LanternNightsOnCooldown = 0;
			LanternNight._wasLanternNight = false;
		}

		// Token: 0x060045D4 RID: 17876 RVA: 0x0066D45C File Offset: 0x0066B65C
		public static void UpdateTime()
		{
			if (LanternNight.GenuineLanterns && !LanternNight.LanternsCanPersist())
			{
				LanternNight.GenuineLanterns = false;
			}
			if (LanternNight._wasLanternNight != LanternNight.LanternsUp)
			{
				if (Main.netMode != 2)
				{
					if (LanternNight.LanternsUp)
					{
						SkyManager.Instance.Activate("Lantern", default(Vector2), new object[0]);
					}
					else
					{
						SkyManager.Instance.Deactivate("Lantern", new object[0]);
					}
				}
				else
				{
					NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			LanternNight._wasLanternNight = LanternNight.LanternsUp;
		}

		// Token: 0x040070CB RID: 28875
		public static bool ManualLanterns;

		// Token: 0x040070CC RID: 28876
		public static bool GenuineLanterns;

		// Token: 0x040070CD RID: 28877
		public static bool NextNightIsLanternNight;

		// Token: 0x040070CE RID: 28878
		public static int LanternNightsOnCooldown;

		// Token: 0x040070CF RID: 28879
		private static bool _wasLanternNight;
	}
}
