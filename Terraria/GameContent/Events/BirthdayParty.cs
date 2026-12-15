using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Achievements;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.Events
{
	// Token: 0x020009E9 RID: 2537
	public class BirthdayParty
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06004BEC RID: 19436 RVA: 0x006BC331 File Offset: 0x006BA531
		public static bool PartyIsUp
		{
			get
			{
				return BirthdayParty.GenuineParty || BirthdayParty.ManualParty;
			}
		}

		// Token: 0x06004BED RID: 19437 RVA: 0x006BC341 File Offset: 0x006BA541
		public static void CheckMorning()
		{
			BirthdayParty.NaturalAttempt();
		}

		// Token: 0x06004BEE RID: 19438 RVA: 0x006BC348 File Offset: 0x006BA548
		public static void CheckNight()
		{
			bool flag = false;
			if (BirthdayParty.GenuineParty)
			{
				flag = true;
				BirthdayParty.GenuineParty = false;
				BirthdayParty.CelebratingNPCs.Clear();
			}
			if (BirthdayParty.ManualParty)
			{
				flag = true;
				BirthdayParty.ManualParty = false;
			}
			if (flag)
			{
				Color color = new Color(255, 0, 160);
				WorldGen.BroadcastText(NetworkText.FromKey(Lang.misc[99].Key, new object[0]), color);
			}
		}

		// Token: 0x06004BEF RID: 19439 RVA: 0x006BC3B4 File Offset: 0x006BA5B4
		private static bool CanNPCParty(NPC n)
		{
			return n.active && n.townNPC && n.aiStyle != 0 && n.type != 37 && n.type != 453 && n.type != 441 && !NPCID.Sets.IsTownPet[n.type];
		}

		// Token: 0x06004BF0 RID: 19440 RVA: 0x006BC410 File Offset: 0x006BA610
		private static void NaturalAttempt()
		{
			if (Main.netMode == 1)
			{
				return;
			}
			if (!NPC.AnyNPCs(208))
			{
				return;
			}
			if (BirthdayParty.PartyDaysOnCooldown > 0)
			{
				BirthdayParty.PartyDaysOnCooldown--;
				return;
			}
			int maxValue = 10;
			if (Main.tenthAnniversaryWorld)
			{
				maxValue = 7;
			}
			if (Main.rand.Next(maxValue) != 0)
			{
				return;
			}
			List<NPC> list = new List<NPC>();
			for (int l = 0; l < Main.maxNPCs; l++)
			{
				NPC npc = Main.npc[l];
				if (BirthdayParty.CanNPCParty(npc))
				{
					list.Add(npc);
				}
			}
			if (list.Count < 5)
			{
				return;
			}
			BirthdayParty.GenuineParty = true;
			BirthdayParty.PartyDaysOnCooldown = Main.rand.Next(5, 11);
			NPC.freeCake = true;
			BirthdayParty.CelebratingNPCs.Clear();
			List<int> list2 = new List<int>();
			int num = 1;
			if (Main.rand.Next(5) == 0 && list.Count > 12)
			{
				num = 3;
			}
			else if (Main.rand.Next(3) == 0)
			{
				num = 2;
			}
			list = (from i in list
			orderby Main.rand.Next()
			select i).ToList<NPC>();
			for (int j = 0; j < num; j++)
			{
				list2.Add(j);
			}
			for (int k = 0; k < list2.Count; k++)
			{
				BirthdayParty.CelebratingNPCs.Add(list[list2[k]].whoAmI);
			}
			Color color = new Color(255, 0, 160);
			if (BirthdayParty.CelebratingNPCs.Count == 3)
			{
				WorldGen.BroadcastText(NetworkText.FromKey("Game.BirthdayParty_3", new object[]
				{
					Main.npc[BirthdayParty.CelebratingNPCs[0]].GetGivenOrTypeNetName(),
					Main.npc[BirthdayParty.CelebratingNPCs[1]].GetGivenOrTypeNetName(),
					Main.npc[BirthdayParty.CelebratingNPCs[2]].GetGivenOrTypeNetName()
				}), color);
			}
			else if (BirthdayParty.CelebratingNPCs.Count == 2)
			{
				WorldGen.BroadcastText(NetworkText.FromKey("Game.BirthdayParty_2", new object[]
				{
					Main.npc[BirthdayParty.CelebratingNPCs[0]].GetGivenOrTypeNetName(),
					Main.npc[BirthdayParty.CelebratingNPCs[1]].GetGivenOrTypeNetName()
				}), color);
			}
			else
			{
				WorldGen.BroadcastText(NetworkText.FromKey("Game.BirthdayParty_1", new object[]
				{
					Main.npc[BirthdayParty.CelebratingNPCs[0]].GetGivenOrTypeNetName()
				}), color);
			}
			NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
			BirthdayParty.CheckForAchievement();
		}

		// Token: 0x06004BF1 RID: 19441 RVA: 0x006BC6A4 File Offset: 0x006BA8A4
		public static void ToggleManualParty()
		{
			bool partyIsUp = BirthdayParty.PartyIsUp;
			if (Main.netMode != 1)
			{
				BirthdayParty.ManualParty = !BirthdayParty.ManualParty;
			}
			else
			{
				NetMessage.SendData(111, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
			if (partyIsUp != BirthdayParty.PartyIsUp)
			{
				if (Main.netMode == 2)
				{
					NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
				}
				BirthdayParty.CheckForAchievement();
			}
		}

		// Token: 0x06004BF2 RID: 19442 RVA: 0x006BC71A File Offset: 0x006BA91A
		private static void CheckForAchievement()
		{
			if (BirthdayParty.PartyIsUp)
			{
				AchievementsHelper.NotifyProgressionEvent(25);
			}
		}

		// Token: 0x06004BF3 RID: 19443 RVA: 0x006BC72A File Offset: 0x006BA92A
		public static void WorldClear()
		{
			BirthdayParty.ManualParty = false;
			BirthdayParty.GenuineParty = false;
			BirthdayParty.PartyDaysOnCooldown = 0;
			BirthdayParty.CelebratingNPCs.Clear();
			BirthdayParty._wasCelebrating = false;
		}

		// Token: 0x06004BF4 RID: 19444 RVA: 0x006BC750 File Offset: 0x006BA950
		public static void UpdateTime()
		{
			if (BirthdayParty._wasCelebrating != BirthdayParty.PartyIsUp)
			{
				if (Main.netMode != 2)
				{
					if (BirthdayParty.PartyIsUp)
					{
						SkyManager.Instance.Activate("Party", default(Vector2), new object[0]);
					}
					else
					{
						SkyManager.Instance.Deactivate("Party", new object[0]);
					}
				}
				if (Main.netMode != 1 && BirthdayParty.CelebratingNPCs.Count > 0)
				{
					for (int i = 0; i < BirthdayParty.CelebratingNPCs.Count; i++)
					{
						if (!BirthdayParty.CanNPCParty(Main.npc[BirthdayParty.CelebratingNPCs[i]]))
						{
							BirthdayParty.CelebratingNPCs.RemoveAt(i);
						}
					}
					if (BirthdayParty.CelebratingNPCs.Count == 0)
					{
						BirthdayParty.GenuineParty = false;
						if (!BirthdayParty.ManualParty)
						{
							Color color = new Color(255, 0, 160);
							WorldGen.BroadcastText(NetworkText.FromKey(Lang.misc[99].Key, new object[0]), color);
							NetMessage.SendData(7, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
			}
			BirthdayParty._wasCelebrating = BirthdayParty.PartyIsUp;
		}

		// Token: 0x040074EB RID: 29931
		public static bool ManualParty;

		// Token: 0x040074EC RID: 29932
		public static bool GenuineParty;

		// Token: 0x040074ED RID: 29933
		public static int PartyDaysOnCooldown;

		// Token: 0x040074EE RID: 29934
		public static List<int> CelebratingNPCs = new List<int>();

		// Token: 0x040074EF RID: 29935
		private static bool _wasCelebrating;
	}
}
