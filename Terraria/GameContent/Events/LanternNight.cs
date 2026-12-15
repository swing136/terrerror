using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Effects;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009E7 RID: 2535
	public class LanternNight
	{
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06004BD6 RID: 19414 RVA: 0x006BBC7E File Offset: 0x006B9E7E
		public static bool LanternsUp
		{
			get
			{
				return LanternNight.GenuineLanterns || LanternNight.ManualLanterns;
			}
		}

		// Token: 0x06004BD7 RID: 19415 RVA: 0x006BBC90 File Offset: 0x006B9E90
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

		// Token: 0x06004BD8 RID: 19416 RVA: 0x006BBCBF File Offset: 0x006B9EBF
		public static void CheckNight()
		{
			LanternNight.NaturalAttempt();
		}

		// Token: 0x06004BD9 RID: 19417 RVA: 0x006BBCC6 File Offset: 0x006B9EC6
		public static bool LanternsCanPersist()
		{
			return !Main.dayTime && LanternNight.LanternsCanStart();
		}

		// Token: 0x06004BDA RID: 19418 RVA: 0x006BBCD6 File Offset: 0x006B9ED6
		public static bool LanternsCanStart()
		{
			return !WorldGen.spawnMeteor && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon && Main.invasionType == 0 && NPC.MoonLordCountdown == 0 && !LanternNight.BossIsActive();
		}

		// Token: 0x06004BDB RID: 19419 RVA: 0x006BBD0C File Offset: 0x006B9F0C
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

		// Token: 0x06004BDC RID: 19420 RVA: 0x006BBD58 File Offset: 0x006B9F58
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

		// Token: 0x06004BDD RID: 19421 RVA: 0x006BBDD8 File Offset: 0x006B9FD8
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

		// Token: 0x06004BDE RID: 19422 RVA: 0x006BBE2A File Offset: 0x006BA02A
		public static void WorldClear()
		{
			LanternNight.ManualLanterns = false;
			LanternNight.GenuineLanterns = false;
			LanternNight.LanternNightsOnCooldown = 0;
			LanternNight._wasLanternNight = false;
		}

		// Token: 0x06004BDF RID: 19423 RVA: 0x006BBE44 File Offset: 0x006BA044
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

		// Token: 0x040074E2 RID: 29922
		public static bool ManualLanterns;

		// Token: 0x040074E3 RID: 29923
		public static bool GenuineLanterns;

		// Token: 0x040074E4 RID: 29924
		public static bool NextNightIsLanternNight;

		// Token: 0x040074E5 RID: 29925
		public static int LanternNightsOnCooldown;

		// Token: 0x040074E6 RID: 29926
		private static bool _wasLanternNight;
	}
}
