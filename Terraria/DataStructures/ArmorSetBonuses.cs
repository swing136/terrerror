using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.Achievements;
using Terraria.ID;

namespace Terraria.DataStructures
{
	// Token: 0x02000A6B RID: 2667
	public class ArmorSetBonuses
	{
		// Token: 0x06004EB1 RID: 20145 RVA: 0x006D35D0 File Offset: 0x006D17D0
		public static void Initialize()
		{
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Shroomite), "ArmorSetBonus.Shroomite", ArmorSetBonus.PartType.None).Set(1548, 1549, 1550).Set(1546, 1549, 1550).Set(1547, 1549, 1550).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Wood), "ArmorSetBonus.Wood", ArmorSetBonus.PartType.None).Set(727, 728, 729).Set(733, 734, 735).Set(730, 731, 732).Set(736, 737, 738).Set(924, 925, 926).Set(2509, 2510, 2511).Set(2512, 2513, 2514).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.AshWood), "ArmorSetBonus.AshWood", 5279, 5280, 5281);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MetalTier1), "ArmorSetBonus.MetalTier1", ArmorSetBonus.PartType.None).Set(89, 80, 76).Set(687, 688, 689).Set(90, 81, 77).Set(954, 81, 77).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MetalTier2), "ArmorSetBonus.MetalTier2", ArmorSetBonus.PartType.None).Set(91, 82, 78).Set(92, 83, 79).Set(955, 83, 79).Set(690, 691, 692).Set(693, 694, 695).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Platinum), "ArmorSetBonus.Platinum", 696, 697, 698);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Pumpkin), "ArmorSetBonus.Pumpkin", 1731, 1732, 1733);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Gladiator), "ArmorSetBonus.Gladiator", 3187, 3188, 3189);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Ninja), "ArmorSetBonus.Ninja", 256, 257, 258);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Fossil), "ArmorSetBonus.Fossil", 3374, 3375, 3376);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Necro), "ArmorSetBonus.Bone", ArmorSetBonus.PartType.None).Set(151, 152, 153).Set(959, 152, 153).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.BeetleDamage), "ArmorSetBonus.BeetleDamage", ArmorSetBonus.PartType.Body, 2199, 2200, 2202);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.BeetleDefense), "ArmorSetBonus.BeetleDefense", ArmorSetBonus.PartType.Body, 2199, 2201, 2202);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Wizard), "ArmorSetBonus.Wizard", ArmorSetBonus.PartType.Head).Set(238, 1282, 0).Set(238, 1283, 0).Set(238, 1284, 0).Set(238, 1285, 0).Set(238, 1286, 0).Set(238, 1287, 0).Set(238, 2279, 0).Set(238, 4256, 0).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MagicHat), "ArmorSetBonus.MagicHat", ArmorSetBonus.PartType.Head).Set(2275, 1282, 0).Set(2275, 1283, 0).Set(2275, 1284, 0).Set(2275, 1285, 0).Set(2275, 1286, 0).Set(2275, 1287, 0).Set(2275, 2279, 0).Set(2275, 4256, 0).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.ShadowScale), "ArmorSetBonus.ShadowScale", ArmorSetBonus.PartType.None).Set(new int[]
			{
				102,
				956
			}, new int[]
			{
				101,
				957
			}, new int[]
			{
				100,
				958
			}).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Crimson), "ArmorSetBonus.Crimson", 792, 793, 794);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.SpectreHealing), "ArmorSetBonus.SpectreHealing", ArmorSetBonus.PartType.Head, 1503, 1504, 1505);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.SpectreDamage), "ArmorSetBonus.SpectreDamage", ArmorSetBonus.PartType.Head, 2189, 1504, 1505);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Meteor), "ArmorSetBonus.Meteor", 123, 124, 125);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Frost), "ArmorSetBonus.Frost", 684, 685, 686);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Jungle), "ArmorSetBonus.Jungle", ArmorSetBonus.PartType.None).Set(new int[]
			{
				228,
				960
			}, new int[]
			{
				229,
				961
			}, new int[]
			{
				230,
				962
			}).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Molten), "ArmorSetBonus.Molten", 231, 232, 233);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Snow), "ArmorSetBonus.Snow", ArmorSetBonus.PartType.None).Set(new int[]
			{
				803,
				978
			}, new int[]
			{
				804,
				979
			}, new int[]
			{
				805,
				980
			}).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Mining), "ArmorSetBonus.Mining", ArmorSetBonus.PartType.None).Set(new int[]
			{
				88,
				5588,
				4008
			}, new int[]
			{
				410,
				5589
			}, new int[]
			{
				411,
				5590
			}).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.ChlorophyteMelee), "ArmorSetBonus.ChlorophyteMelee", ArmorSetBonus.PartType.Head, 1001, 1004, 1005);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.ChlorophyteSummon), "ArmorSetBonus.ChlorophyteSummon", ArmorSetBonus.PartType.Head, 5524, 1004, 1005);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Chlorophyte), "ArmorSetBonus.Chlorophyte", ArmorSetBonus.PartType.Head).Set(1003, 1004, 1005).Set(1002, 1004, 1005).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Angler), "ArmorSetBonus.Angler", ArmorSetBonus.PartType.None).Set(new int[]
			{
				2367,
				5591
			}, new int[]
			{
				2368,
				5592
			}, new int[]
			{
				2369,
				5593
			}).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Cactus), "ArmorSetBonus.Cactus", 894, 895, 896);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Turtle), "ArmorSetBonus.Turtle", 1316, 1317, 1318);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.CobaltCaster), "ArmorSetBonus.CobaltCaster", ArmorSetBonus.PartType.Head, 371, 374, 375);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.CobaltMelee), "ArmorSetBonus.CobaltMelee", ArmorSetBonus.PartType.Head, 372, 374, 375);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.CobaltRanged), "ArmorSetBonus.CobaltRanged", ArmorSetBonus.PartType.Head, 373, 374, 375);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MythrilCaster), "ArmorSetBonus.MythrilCaster", ArmorSetBonus.PartType.Head, 376, 379, 380);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MythrilMelee), "ArmorSetBonus.MythrilMelee", ArmorSetBonus.PartType.Head, 377, 379, 380);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MythrilRanged), "ArmorSetBonus.MythrilRanged", ArmorSetBonus.PartType.Head, 378, 379, 380);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.AdamantiteCaster), "ArmorSetBonus.AdamantiteCaster", ArmorSetBonus.PartType.Head, 400, 403, 404);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.AdamantiteMelee), "ArmorSetBonus.AdamantiteMelee", ArmorSetBonus.PartType.Head, 401, 403, 404);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.AdamantiteRanged), "ArmorSetBonus.AdamantiteRanged", ArmorSetBonus.PartType.Head, 402, 403, 404);
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Palladium), "ArmorSetBonus.Palladium", ArmorSetBonus.PartType.None).Set(1205, 1208, 1209).Set(1206, 1208, 1209).Set(1207, 1208, 1209).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Orichalcum), "ArmorSetBonus.Orichalcum", ArmorSetBonus.PartType.None).Set(1210, 1213, 1214).Set(1211, 1213, 1214).Set(1212, 1213, 1214).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Titanium), "ArmorSetBonus.Titanium", ArmorSetBonus.PartType.None).Set(1215, 1218, 1219).Set(1216, 1218, 1219).Set(1217, 1218, 1219).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.HallowedSummoner), "ArmorSetBonus.HallowedSummoner", ArmorSetBonus.PartType.Head).Set(new int[]
			{
				4873,
				4899
			}, new int[]
			{
				551,
				4900
			}, new int[]
			{
				552,
				4901
			}).Add();
			ArmorSetBonuses.Create(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Hallowed), "ArmorSetBonus.Hallowed", ArmorSetBonus.PartType.Head).Set(new int[]
			{
				558,
				553,
				559,
				4898,
				4897,
				4896
			}, new int[]
			{
				551,
				4900
			}, new int[]
			{
				552,
				4901
			}).Add();
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.CrystalAssassin), "ArmorSetBonus.CrystalNinja", 4982, 4983, 4984);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Tiki), "ArmorSetBonus.Tiki", 1159, 1160, 1161);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Spooky), "ArmorSetBonus.Spooky", 1832, 1833, 1834);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Bee), "ArmorSetBonus.Bee", 2361, 2362, 2363);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Spider), "ArmorSetBonus.Spider", 2370, 2371, 2372);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Solar), "ArmorSetBonus.Solar", 2763, 2764, 2765);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Vortex), "ArmorSetBonus.Vortex", 2757, 2758, 2759);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Nebula), "ArmorSetBonus.Nebula", 2760, 2761, 2762);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Stardust), "ArmorSetBonus.Stardust", 3381, 3382, 3383);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.Forbidden), "ArmorSetBonus.Forbidden", 3776, 3777, 3778);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.SquireTier2), "ArmorSetBonus.SquireTier2", 3800, 3801, 3802);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.ApprenticeTier2), "ArmorSetBonus.ApprenticeTier2", 3797, 3798, 3799);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.HuntressTier2), "ArmorSetBonus.HuntressTier2", 3803, 3804, 3805);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MonkTier2), "ArmorSetBonus.MonkTier2", 3806, 3807, 3808);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.SquireTier3), "ArmorSetBonus.SquireTier3", 3871, 3872, 3873);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.ApprenticeTier3), "ArmorSetBonus.ApprenticeTier3", 3874, 3875, 3876);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.HuntressTier3), "ArmorSetBonus.HuntressTier3", 3877, 3878, 3879);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.MonkTier3), "ArmorSetBonus.MonkTier3", 3880, 3881, 3882);
			ArmorSetBonuses.Add(new ArmorSetBonus.ArmorSetEffect(ArmorSetBonuses.Benefits.ObsidianOutlaw), "ArmorSetBonus.ObsidianOutlaw", 3266, 3267, 3268);
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x006D43B0 File Offset: 0x006D25B0
		public static void BuildLookup()
		{
			ArmorSetBonus[] array = new ArmorSetBonus[0];
			ArmorSetBonuses.SetsContaining = new ArmorSetBonus[(int)ItemID.Count][];
			for (int i = 0; i < ArmorSetBonuses.SetsContaining.Length; i++)
			{
				ArmorSetBonuses.SetsContaining[i] = array;
			}
			foreach (IGrouping<int, ArmorSetBonus> grouping in from set in ArmorSetBonuses.All
			group set by set.Head)
			{
				ArmorSetBonuses.SetsContaining[grouping.Key] = grouping.ToArray<ArmorSetBonus>();
			}
			foreach (IGrouping<int, ArmorSetBonus> grouping2 in from set in ArmorSetBonuses.All
			group set by set.Body)
			{
				ArmorSetBonuses.SetsContaining[grouping2.Key] = grouping2.ToArray<ArmorSetBonus>();
			}
			foreach (IGrouping<int, ArmorSetBonus> grouping3 in from set in ArmorSetBonuses.All
			group set by set.Legs)
			{
				ArmorSetBonuses.SetsContaining[grouping3.Key] = grouping3.ToArray<ArmorSetBonus>();
			}
			ArmorSetBonuses.SetsContaining[0] = array;
		}

		// Token: 0x06004EB3 RID: 20147 RVA: 0x006D4540 File Offset: 0x006D2740
		public static ArmorSetBonus GetCompleteSet(ArmorSetBonus.QueryContext context)
		{
			foreach (ArmorSetBonus armorSetBonus in ArmorSetBonuses.SetsContaining[context.HeadItem])
			{
				if (armorSetBonus.QueryCount(context).Complete)
				{
					return armorSetBonus;
				}
			}
			foreach (ArmorSetBonus armorSetBonus2 in ArmorSetBonuses.SetsContaining[context.BodyItem])
			{
				if (armorSetBonus2.QueryCount(context).Complete)
				{
					return armorSetBonus2;
				}
			}
			return null;
		}

		// Token: 0x06004EB4 RID: 20148 RVA: 0x006D45B5 File Offset: 0x006D27B5
		private static ArmorSetBonus.Builder Create(ArmorSetBonus.ArmorSetEffect effect, string textKey, ArmorSetBonus.PartType primaryPart = ArmorSetBonus.PartType.None)
		{
			return ArmorSetBonus.Create(effect, textKey, primaryPart);
		}

		// Token: 0x06004EB5 RID: 20149 RVA: 0x006D45BF File Offset: 0x006D27BF
		public static void Add(ArmorSetBonus.ArmorSetEffect Effect, string TextKey, int Head, int Body, int Legs)
		{
			ArmorSetBonuses.Create(Effect, TextKey, ArmorSetBonus.PartType.None).Set(Head, Body, Legs).Add();
		}

		// Token: 0x06004EB6 RID: 20150 RVA: 0x006D45D7 File Offset: 0x006D27D7
		public static void Add(ArmorSetBonus.ArmorSetEffect Effect, string TextKey, ArmorSetBonus.PartType PrimaryPart, int Head, int Body, int Legs)
		{
			ArmorSetBonuses.Create(Effect, TextKey, PrimaryPart).Set(Head, Body, Legs).Add();
		}

		// Token: 0x04007650 RID: 30288
		public static List<ArmorSetBonus> All = new List<ArmorSetBonus>();

		// Token: 0x04007651 RID: 30289
		public static ArmorSetBonus[][] SetsContaining;

		// Token: 0x02000A6C RID: 2668
		public static class Benefits
		{
			// Token: 0x06004EB9 RID: 20153 RVA: 0x006D45FC File Offset: 0x006D27FC
			public static void Tiki(Player player)
			{
				player.maxMinions++;
				player.whipRangeMultiplier += 0.2f;
			}

			// Token: 0x06004EBA RID: 20154 RVA: 0x006D461E File Offset: 0x006D281E
			public static void Spooky(Player player)
			{
				player.minionDamage += 0.25f;
			}

			// Token: 0x06004EBB RID: 20155 RVA: 0x006D4632 File Offset: 0x006D2832
			public static void Bee(Player player)
			{
				player.minionDamage += 0.1f;
				if (player.itemAnimation > 0 && player.inventory[player.selectedItem].type == 1121)
				{
					AchievementsHelper.HandleSpecialEvent(player, 3);
				}
			}

			// Token: 0x06004EBC RID: 20156 RVA: 0x006D466F File Offset: 0x006D286F
			public static void Spider(Player player)
			{
				player.minionDamage += 0.12f;
			}

			// Token: 0x06004EBD RID: 20157 RVA: 0x006D4683 File Offset: 0x006D2883
			public static void Solar(Player player)
			{
				player.ApplySetBonus_Solar();
			}

			// Token: 0x06004EBE RID: 20158 RVA: 0x006D468B File Offset: 0x006D288B
			public static void Vortex(Player player)
			{
				player.setVortex = true;
			}

			// Token: 0x06004EBF RID: 20159 RVA: 0x006D4694 File Offset: 0x006D2894
			public static void Nebula(Player player)
			{
				if (player.nebulaCD > 0)
				{
					player.nebulaCD--;
				}
				player.setNebula = true;
			}

			// Token: 0x06004EC0 RID: 20160 RVA: 0x006D46B4 File Offset: 0x006D28B4
			public static void Stardust(Player player)
			{
				player.ApplySetBonus_Stardust();
			}

			// Token: 0x06004EC1 RID: 20161 RVA: 0x006D46BC File Offset: 0x006D28BC
			public static void Forbidden(Player player)
			{
				player.setForbidden = true;
				player.UpdateForbiddenSetLock();
				Lighting.AddLight(player.Center, 0.8f, 0.7f, 0.2f);
			}

			// Token: 0x06004EC2 RID: 20162 RVA: 0x006D46E5 File Offset: 0x006D28E5
			public static void SquireTier2(Player player)
			{
				player.setSquireT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC3 RID: 20163 RVA: 0x006D46FC File Offset: 0x006D28FC
			public static void ApprenticeTier2(Player player)
			{
				player.setApprenticeT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC4 RID: 20164 RVA: 0x006D4713 File Offset: 0x006D2913
			public static void HuntressTier2(Player player)
			{
				player.setHuntressT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC5 RID: 20165 RVA: 0x006D472A File Offset: 0x006D292A
			public static void MonkTier2(Player player)
			{
				player.setMonkT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC6 RID: 20166 RVA: 0x006D4741 File Offset: 0x006D2941
			public static void SquireTier3(Player player)
			{
				player.setSquireT3 = true;
				player.setSquireT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC7 RID: 20167 RVA: 0x006D475F File Offset: 0x006D295F
			public static void ApprenticeTier3(Player player)
			{
				player.setApprenticeT3 = true;
				player.setApprenticeT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC8 RID: 20168 RVA: 0x006D477D File Offset: 0x006D297D
			public static void HuntressTier3(Player player)
			{
				player.setHuntressT3 = true;
				player.setHuntressT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004EC9 RID: 20169 RVA: 0x006D479B File Offset: 0x006D299B
			public static void MonkTier3(Player player)
			{
				player.setMonkT3 = true;
				player.setMonkT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004ECA RID: 20170 RVA: 0x006D47BC File Offset: 0x006D29BC
			public static void ObsidianOutlaw(Player player)
			{
				player.minionDamage += 0.15f;
				player.whipRangeMultiplier += 0.3f;
				float num = 1.15f;
				float num2 = 1f / num;
				player.whipUseTimeMultiplier *= num2;
			}

			// Token: 0x06004ECB RID: 20171 RVA: 0x006D4809 File Offset: 0x006D2A09
			public static void ChlorophyteMelee(Player player)
			{
				player.AddBuff(60, 5, false);
				player.setChlorophyte = true;
				player.endurance += 0.05f;
			}

			// Token: 0x06004ECC RID: 20172 RVA: 0x006D482E File Offset: 0x006D2A2E
			public static void ChlorophyteSummon(Player player)
			{
				player.AddBuff(60, 5, false);
				player.setChlorophyte = true;
				player.maxMinions += 2;
			}

			// Token: 0x06004ECD RID: 20173 RVA: 0x006D484F File Offset: 0x006D2A4F
			public static void Chlorophyte(Player player)
			{
				player.AddBuff(60, 5, false);
				player.setChlorophyte = true;
			}

			// Token: 0x06004ECE RID: 20174 RVA: 0x006D4862 File Offset: 0x006D2A62
			public static void Angler(Player player)
			{
				player.anglerSetSpawnReduction = true;
			}

			// Token: 0x06004ECF RID: 20175 RVA: 0x006D486B File Offset: 0x006D2A6B
			public static void Cactus(Player player)
			{
				player.cactusThorns = true;
			}

			// Token: 0x06004ED0 RID: 20176 RVA: 0x006D4874 File Offset: 0x006D2A74
			public static void Turtle(Player player)
			{
				player.endurance += 0.15f;
				player.thorns = 1f;
				player.turtleThorns = true;
			}

			// Token: 0x06004ED1 RID: 20177 RVA: 0x006D489A File Offset: 0x006D2A9A
			public static void CobaltCaster(Player player)
			{
				player.manaCost -= 0.14f;
			}

			// Token: 0x06004ED2 RID: 20178 RVA: 0x006D48AE File Offset: 0x006D2AAE
			public static void CobaltMelee(Player player)
			{
				player.meleeSpeed += 0.15f;
			}

			// Token: 0x06004ED3 RID: 20179 RVA: 0x006D48C2 File Offset: 0x006D2AC2
			public static void CobaltRanged(Player player)
			{
				player.ammoCost80 = true;
			}

			// Token: 0x06004ED4 RID: 20180 RVA: 0x006D48CB File Offset: 0x006D2ACB
			public static void MythrilCaster(Player player)
			{
				player.manaCost -= 0.17f;
			}

			// Token: 0x06004ED5 RID: 20181 RVA: 0x006D48DF File Offset: 0x006D2ADF
			public static void MythrilMelee(Player player)
			{
				player.meleeCrit += 10;
			}

			// Token: 0x06004ED6 RID: 20182 RVA: 0x006D48C2 File Offset: 0x006D2AC2
			public static void MythrilRanged(Player player)
			{
				player.ammoCost80 = true;
			}

			// Token: 0x06004ED7 RID: 20183 RVA: 0x006D48F0 File Offset: 0x006D2AF0
			public static void AdamantiteCaster(Player player)
			{
				player.manaCost -= 0.19f;
			}

			// Token: 0x06004ED8 RID: 20184 RVA: 0x006D4904 File Offset: 0x006D2B04
			public static void AdamantiteMelee(Player player)
			{
				player.meleeSpeed += 0.2f;
				player.moveSpeed += 0.2f;
			}

			// Token: 0x06004ED9 RID: 20185 RVA: 0x006D492A File Offset: 0x006D2B2A
			public static void AdamantiteRanged(Player player)
			{
				player.ammoCost75 = true;
			}

			// Token: 0x06004EDA RID: 20186 RVA: 0x006D4933 File Offset: 0x006D2B33
			public static void Palladium(Player player)
			{
				player.onHitRegen = true;
			}

			// Token: 0x06004EDB RID: 20187 RVA: 0x006D493C File Offset: 0x006D2B3C
			public static void Orichalcum(Player player)
			{
				player.onHitPetal = true;
			}

			// Token: 0x06004EDC RID: 20188 RVA: 0x006D4945 File Offset: 0x006D2B45
			public static void Titanium(Player player)
			{
				player.onHitTitaniumStorm = true;
			}

			// Token: 0x06004EDD RID: 20189 RVA: 0x006D494E File Offset: 0x006D2B4E
			public static void HallowedSummoner(Player player)
			{
				player.maxMinions += 2;
				player.onHitDodge = true;
			}

			// Token: 0x06004EDE RID: 20190 RVA: 0x006D4965 File Offset: 0x006D2B65
			public static void Hallowed(Player player)
			{
				player.onHitDodge = true;
			}

			// Token: 0x06004EDF RID: 20191 RVA: 0x006D4970 File Offset: 0x006D2B70
			public static void CrystalAssassin(Player player)
			{
				player.rangedDamage += 0.1f;
				player.meleeDamage += 0.1f;
				player.magicDamage += 0.1f;
				player.minionDamage += 0.1f;
				player.rangedCrit += 10;
				player.meleeCrit += 10;
				player.magicCrit += 10;
				player.dashType = 5;
			}

			// Token: 0x06004EE0 RID: 20192 RVA: 0x006D49F9 File Offset: 0x006D2BF9
			public static void Crimson(Player player)
			{
				player.crimsonRegen = true;
			}

			// Token: 0x06004EE1 RID: 20193 RVA: 0x006D4A02 File Offset: 0x006D2C02
			public static void SpectreHealing(Player player)
			{
				player.ghostHeal = true;
				player.magicDamage -= 0.4f;
			}

			// Token: 0x06004EE2 RID: 20194 RVA: 0x006D4A1D File Offset: 0x006D2C1D
			public static void SpectreDamage(Player player)
			{
				player.ghostHurt = true;
			}

			// Token: 0x06004EE3 RID: 20195 RVA: 0x006D4A26 File Offset: 0x006D2C26
			public static void Meteor(Player player)
			{
				player.spaceGun = true;
			}

			// Token: 0x06004EE4 RID: 20196 RVA: 0x006D4A2F File Offset: 0x006D2C2F
			public static void Frost(Player player)
			{
				player.frostBurn = true;
				player.meleeDamage += 0.1f;
				player.rangedDamage += 0.1f;
			}

			// Token: 0x06004EE5 RID: 20197 RVA: 0x006D4A5C File Offset: 0x006D2C5C
			public static void Jungle(Player player)
			{
				player.manaCost -= 0.16f;
			}

			// Token: 0x06004EE6 RID: 20198 RVA: 0x006D4A70 File Offset: 0x006D2C70
			public static void Molten(Player player)
			{
				player.meleeDamage += 0.1f;
				player.fireWalk = true;
				if (!player.vampireBurningInSunlight)
				{
					player.buffImmune[24] = true;
				}
			}

			// Token: 0x06004EE7 RID: 20199 RVA: 0x006D4A9D File Offset: 0x006D2C9D
			public static void Snow(Player player)
			{
				player.buffImmune[46] = true;
				player.buffImmune[47] = true;
			}

			// Token: 0x06004EE8 RID: 20200 RVA: 0x006D4AB3 File Offset: 0x006D2CB3
			public static void Mining(Player player)
			{
				player.pickSpeed -= 0.1f;
			}

			// Token: 0x06004EE9 RID: 20201 RVA: 0x006D4AC7 File Offset: 0x006D2CC7
			public static void Wizard(Player player)
			{
				player.magicCrit += 10;
			}

			// Token: 0x06004EEA RID: 20202 RVA: 0x006D4AD8 File Offset: 0x006D2CD8
			public static void MagicHat(Player player)
			{
				player.statManaMax2 += 60;
			}

			// Token: 0x06004EEB RID: 20203 RVA: 0x006D4AE9 File Offset: 0x006D2CE9
			public static void ShadowScale(Player player)
			{
				player.shadowArmor = true;
			}

			// Token: 0x06004EEC RID: 20204 RVA: 0x006D4AF2 File Offset: 0x006D2CF2
			public static void BeetleDefense(Player player)
			{
				player.ApplySetBonus_BeetleDefense();
			}

			// Token: 0x06004EED RID: 20205 RVA: 0x006D4AFA File Offset: 0x006D2CFA
			public static void BeetleDamage(Player player)
			{
				player.ApplySetBonus_BeetleDamage();
			}

			// Token: 0x06004EEE RID: 20206 RVA: 0x006D4B02 File Offset: 0x006D2D02
			public static void Gladiator(Player player)
			{
				player.noKnockback = true;
			}

			// Token: 0x06004EEF RID: 20207 RVA: 0x006D4B0B File Offset: 0x006D2D0B
			public static void Ninja(Player player)
			{
				player.moveSpeed += 0.2f;
			}

			// Token: 0x06004EF0 RID: 20208 RVA: 0x006D48C2 File Offset: 0x006D2AC2
			public static void Fossil(Player player)
			{
				player.ammoCost80 = true;
			}

			// Token: 0x06004EF1 RID: 20209 RVA: 0x006D4B1F File Offset: 0x006D2D1F
			public static void Necro(Player player)
			{
				player.rangedCrit += 10;
			}

			// Token: 0x06004EF2 RID: 20210 RVA: 0x006D4B30 File Offset: 0x006D2D30
			public static void Pumpkin(Player player)
			{
				player.meleeDamage += 0.1f;
				player.magicDamage += 0.1f;
				player.rangedDamage += 0.1f;
				player.minionDamage += 0.1f;
			}

			// Token: 0x06004EF3 RID: 20211 RVA: 0x006D4B85 File Offset: 0x006D2D85
			public static void Platinum(Player player)
			{
				player.statDefense += 4;
			}

			// Token: 0x06004EF4 RID: 20212 RVA: 0x006D4B95 File Offset: 0x006D2D95
			public static void MetalTier2(Player player)
			{
				player.statDefense += 3;
			}

			// Token: 0x06004EF5 RID: 20213 RVA: 0x006D4BA5 File Offset: 0x006D2DA5
			public static void MetalTier1(Player player)
			{
				player.statDefense += 2;
			}

			// Token: 0x06004EF6 RID: 20214 RVA: 0x006D4BB5 File Offset: 0x006D2DB5
			public static void Shroomite(Player player)
			{
				player.shroomiteStealth = true;
			}

			// Token: 0x06004EF7 RID: 20215 RVA: 0x006D4BBE File Offset: 0x006D2DBE
			public static void Wood(Player player)
			{
				player.statDefense++;
			}

			// Token: 0x06004EF8 RID: 20216 RVA: 0x006D4BCE File Offset: 0x006D2DCE
			public static void AshWood(Player player)
			{
				player.ashWoodBonus = true;
			}
		}
	}
}
