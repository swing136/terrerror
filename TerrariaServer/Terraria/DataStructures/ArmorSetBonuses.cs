using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.Achievements;
using Terraria.ID;

namespace Terraria.DataStructures
{
	// Token: 0x02000A64 RID: 2660
	public class ArmorSetBonuses
	{
		// Token: 0x06004E79 RID: 20089 RVA: 0x006D0E48 File Offset: 0x006CF048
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

		// Token: 0x06004E7A RID: 20090 RVA: 0x006D1C28 File Offset: 0x006CFE28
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

		// Token: 0x06004E7B RID: 20091 RVA: 0x006D1DB8 File Offset: 0x006CFFB8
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

		// Token: 0x06004E7C RID: 20092 RVA: 0x006D1E2D File Offset: 0x006D002D
		private static ArmorSetBonus.Builder Create(ArmorSetBonus.ArmorSetEffect effect, string textKey, ArmorSetBonus.PartType primaryPart = ArmorSetBonus.PartType.None)
		{
			return ArmorSetBonus.Create(effect, textKey, primaryPart);
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x006D1E37 File Offset: 0x006D0037
		public static void Add(ArmorSetBonus.ArmorSetEffect Effect, string TextKey, int Head, int Body, int Legs)
		{
			ArmorSetBonuses.Create(Effect, TextKey, ArmorSetBonus.PartType.None).Set(Head, Body, Legs).Add();
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x006D1E4F File Offset: 0x006D004F
		public static void Add(ArmorSetBonus.ArmorSetEffect Effect, string TextKey, ArmorSetBonus.PartType PrimaryPart, int Head, int Body, int Legs)
		{
			ArmorSetBonuses.Create(Effect, TextKey, PrimaryPart).Set(Head, Body, Legs).Add();
		}

		// Token: 0x04007635 RID: 30261
		public static List<ArmorSetBonus> All = new List<ArmorSetBonus>();

		// Token: 0x04007636 RID: 30262
		public static ArmorSetBonus[][] SetsContaining;

		// Token: 0x02000A65 RID: 2661
		public static class Benefits
		{
			// Token: 0x06004E81 RID: 20097 RVA: 0x006D1E74 File Offset: 0x006D0074
			public static void Tiki(Player player)
			{
				player.maxMinions++;
				player.whipRangeMultiplier += 0.2f;
			}

			// Token: 0x06004E82 RID: 20098 RVA: 0x006D1E96 File Offset: 0x006D0096
			public static void Spooky(Player player)
			{
				player.minionDamage += 0.25f;
			}

			// Token: 0x06004E83 RID: 20099 RVA: 0x006D1EAA File Offset: 0x006D00AA
			public static void Bee(Player player)
			{
				player.minionDamage += 0.1f;
				if (player.itemAnimation > 0 && player.inventory[player.selectedItem].type == 1121)
				{
					AchievementsHelper.HandleSpecialEvent(player, 3);
				}
			}

			// Token: 0x06004E84 RID: 20100 RVA: 0x006D1EE7 File Offset: 0x006D00E7
			public static void Spider(Player player)
			{
				player.minionDamage += 0.12f;
			}

			// Token: 0x06004E85 RID: 20101 RVA: 0x006D1EFB File Offset: 0x006D00FB
			public static void Solar(Player player)
			{
				player.ApplySetBonus_Solar();
			}

			// Token: 0x06004E86 RID: 20102 RVA: 0x006D1F03 File Offset: 0x006D0103
			public static void Vortex(Player player)
			{
				player.setVortex = true;
			}

			// Token: 0x06004E87 RID: 20103 RVA: 0x006D1F0C File Offset: 0x006D010C
			public static void Nebula(Player player)
			{
				if (player.nebulaCD > 0)
				{
					player.nebulaCD--;
				}
				player.setNebula = true;
			}

			// Token: 0x06004E88 RID: 20104 RVA: 0x006D1F2C File Offset: 0x006D012C
			public static void Stardust(Player player)
			{
				player.ApplySetBonus_Stardust();
			}

			// Token: 0x06004E89 RID: 20105 RVA: 0x006D1F34 File Offset: 0x006D0134
			public static void Forbidden(Player player)
			{
				player.setForbidden = true;
				player.UpdateForbiddenSetLock();
				Lighting.AddLight(player.Center, 0.8f, 0.7f, 0.2f);
			}

			// Token: 0x06004E8A RID: 20106 RVA: 0x006D1F5D File Offset: 0x006D015D
			public static void SquireTier2(Player player)
			{
				player.setSquireT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E8B RID: 20107 RVA: 0x006D1F74 File Offset: 0x006D0174
			public static void ApprenticeTier2(Player player)
			{
				player.setApprenticeT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E8C RID: 20108 RVA: 0x006D1F8B File Offset: 0x006D018B
			public static void HuntressTier2(Player player)
			{
				player.setHuntressT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E8D RID: 20109 RVA: 0x006D1FA2 File Offset: 0x006D01A2
			public static void MonkTier2(Player player)
			{
				player.setMonkT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E8E RID: 20110 RVA: 0x006D1FB9 File Offset: 0x006D01B9
			public static void SquireTier3(Player player)
			{
				player.setSquireT3 = true;
				player.setSquireT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E8F RID: 20111 RVA: 0x006D1FD7 File Offset: 0x006D01D7
			public static void ApprenticeTier3(Player player)
			{
				player.setApprenticeT3 = true;
				player.setApprenticeT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E90 RID: 20112 RVA: 0x006D1FF5 File Offset: 0x006D01F5
			public static void HuntressTier3(Player player)
			{
				player.setHuntressT3 = true;
				player.setHuntressT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E91 RID: 20113 RVA: 0x006D2013 File Offset: 0x006D0213
			public static void MonkTier3(Player player)
			{
				player.setMonkT3 = true;
				player.setMonkT2 = true;
				player.maxTurrets++;
			}

			// Token: 0x06004E92 RID: 20114 RVA: 0x006D2034 File Offset: 0x006D0234
			public static void ObsidianOutlaw(Player player)
			{
				player.minionDamage += 0.15f;
				player.whipRangeMultiplier += 0.3f;
				float num = 1.15f;
				float num2 = 1f / num;
				player.whipUseTimeMultiplier *= num2;
			}

			// Token: 0x06004E93 RID: 20115 RVA: 0x006D2081 File Offset: 0x006D0281
			public static void ChlorophyteMelee(Player player)
			{
				player.AddBuff(60, 5, false);
				player.setChlorophyte = true;
				player.endurance += 0.05f;
			}

			// Token: 0x06004E94 RID: 20116 RVA: 0x006D20A6 File Offset: 0x006D02A6
			public static void ChlorophyteSummon(Player player)
			{
				player.AddBuff(60, 5, false);
				player.setChlorophyte = true;
				player.maxMinions += 2;
			}

			// Token: 0x06004E95 RID: 20117 RVA: 0x006D20C7 File Offset: 0x006D02C7
			public static void Chlorophyte(Player player)
			{
				player.AddBuff(60, 5, false);
				player.setChlorophyte = true;
			}

			// Token: 0x06004E96 RID: 20118 RVA: 0x006D20DA File Offset: 0x006D02DA
			public static void Angler(Player player)
			{
				player.anglerSetSpawnReduction = true;
			}

			// Token: 0x06004E97 RID: 20119 RVA: 0x006D20E3 File Offset: 0x006D02E3
			public static void Cactus(Player player)
			{
				player.cactusThorns = true;
			}

			// Token: 0x06004E98 RID: 20120 RVA: 0x006D20EC File Offset: 0x006D02EC
			public static void Turtle(Player player)
			{
				player.endurance += 0.15f;
				player.thorns = 1f;
				player.turtleThorns = true;
			}

			// Token: 0x06004E99 RID: 20121 RVA: 0x006D2112 File Offset: 0x006D0312
			public static void CobaltCaster(Player player)
			{
				player.manaCost -= 0.14f;
			}

			// Token: 0x06004E9A RID: 20122 RVA: 0x006D2126 File Offset: 0x006D0326
			public static void CobaltMelee(Player player)
			{
				player.meleeSpeed += 0.15f;
			}

			// Token: 0x06004E9B RID: 20123 RVA: 0x006D213A File Offset: 0x006D033A
			public static void CobaltRanged(Player player)
			{
				player.ammoCost80 = true;
			}

			// Token: 0x06004E9C RID: 20124 RVA: 0x006D2143 File Offset: 0x006D0343
			public static void MythrilCaster(Player player)
			{
				player.manaCost -= 0.17f;
			}

			// Token: 0x06004E9D RID: 20125 RVA: 0x006D2157 File Offset: 0x006D0357
			public static void MythrilMelee(Player player)
			{
				player.meleeCrit += 10;
			}

			// Token: 0x06004E9E RID: 20126 RVA: 0x006D213A File Offset: 0x006D033A
			public static void MythrilRanged(Player player)
			{
				player.ammoCost80 = true;
			}

			// Token: 0x06004E9F RID: 20127 RVA: 0x006D2168 File Offset: 0x006D0368
			public static void AdamantiteCaster(Player player)
			{
				player.manaCost -= 0.19f;
			}

			// Token: 0x06004EA0 RID: 20128 RVA: 0x006D217C File Offset: 0x006D037C
			public static void AdamantiteMelee(Player player)
			{
				player.meleeSpeed += 0.2f;
				player.moveSpeed += 0.2f;
			}

			// Token: 0x06004EA1 RID: 20129 RVA: 0x006D21A2 File Offset: 0x006D03A2
			public static void AdamantiteRanged(Player player)
			{
				player.ammoCost75 = true;
			}

			// Token: 0x06004EA2 RID: 20130 RVA: 0x006D21AB File Offset: 0x006D03AB
			public static void Palladium(Player player)
			{
				player.onHitRegen = true;
			}

			// Token: 0x06004EA3 RID: 20131 RVA: 0x006D21B4 File Offset: 0x006D03B4
			public static void Orichalcum(Player player)
			{
				player.onHitPetal = true;
			}

			// Token: 0x06004EA4 RID: 20132 RVA: 0x006D21BD File Offset: 0x006D03BD
			public static void Titanium(Player player)
			{
				player.onHitTitaniumStorm = true;
			}

			// Token: 0x06004EA5 RID: 20133 RVA: 0x006D21C6 File Offset: 0x006D03C6
			public static void HallowedSummoner(Player player)
			{
				player.maxMinions += 2;
				player.onHitDodge = true;
			}

			// Token: 0x06004EA6 RID: 20134 RVA: 0x006D21DD File Offset: 0x006D03DD
			public static void Hallowed(Player player)
			{
				player.onHitDodge = true;
			}

			// Token: 0x06004EA7 RID: 20135 RVA: 0x006D21E8 File Offset: 0x006D03E8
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

			// Token: 0x06004EA8 RID: 20136 RVA: 0x006D2271 File Offset: 0x006D0471
			public static void Crimson(Player player)
			{
				player.crimsonRegen = true;
			}

			// Token: 0x06004EA9 RID: 20137 RVA: 0x006D227A File Offset: 0x006D047A
			public static void SpectreHealing(Player player)
			{
				player.ghostHeal = true;
				player.magicDamage -= 0.4f;
			}

			// Token: 0x06004EAA RID: 20138 RVA: 0x006D2295 File Offset: 0x006D0495
			public static void SpectreDamage(Player player)
			{
				player.ghostHurt = true;
			}

			// Token: 0x06004EAB RID: 20139 RVA: 0x006D229E File Offset: 0x006D049E
			public static void Meteor(Player player)
			{
				player.spaceGun = true;
			}

			// Token: 0x06004EAC RID: 20140 RVA: 0x006D22A7 File Offset: 0x006D04A7
			public static void Frost(Player player)
			{
				player.frostBurn = true;
				player.meleeDamage += 0.1f;
				player.rangedDamage += 0.1f;
			}

			// Token: 0x06004EAD RID: 20141 RVA: 0x006D22D4 File Offset: 0x006D04D4
			public static void Jungle(Player player)
			{
				player.manaCost -= 0.16f;
			}

			// Token: 0x06004EAE RID: 20142 RVA: 0x006D22E8 File Offset: 0x006D04E8
			public static void Molten(Player player)
			{
				player.meleeDamage += 0.1f;
				player.fireWalk = true;
				if (!player.vampireBurningInSunlight)
				{
					player.buffImmune[24] = true;
				}
			}

			// Token: 0x06004EAF RID: 20143 RVA: 0x006D2315 File Offset: 0x006D0515
			public static void Snow(Player player)
			{
				player.buffImmune[46] = true;
				player.buffImmune[47] = true;
			}

			// Token: 0x06004EB0 RID: 20144 RVA: 0x006D232B File Offset: 0x006D052B
			public static void Mining(Player player)
			{
				player.pickSpeed -= 0.1f;
			}

			// Token: 0x06004EB1 RID: 20145 RVA: 0x006D233F File Offset: 0x006D053F
			public static void Wizard(Player player)
			{
				player.magicCrit += 10;
			}

			// Token: 0x06004EB2 RID: 20146 RVA: 0x006D2350 File Offset: 0x006D0550
			public static void MagicHat(Player player)
			{
				player.statManaMax2 += 60;
			}

			// Token: 0x06004EB3 RID: 20147 RVA: 0x006D2361 File Offset: 0x006D0561
			public static void ShadowScale(Player player)
			{
				player.shadowArmor = true;
			}

			// Token: 0x06004EB4 RID: 20148 RVA: 0x006D236A File Offset: 0x006D056A
			public static void BeetleDefense(Player player)
			{
				player.ApplySetBonus_BeetleDefense();
			}

			// Token: 0x06004EB5 RID: 20149 RVA: 0x006D2372 File Offset: 0x006D0572
			public static void BeetleDamage(Player player)
			{
				player.ApplySetBonus_BeetleDamage();
			}

			// Token: 0x06004EB6 RID: 20150 RVA: 0x006D237A File Offset: 0x006D057A
			public static void Gladiator(Player player)
			{
				player.noKnockback = true;
			}

			// Token: 0x06004EB7 RID: 20151 RVA: 0x006D2383 File Offset: 0x006D0583
			public static void Ninja(Player player)
			{
				player.moveSpeed += 0.2f;
			}

			// Token: 0x06004EB8 RID: 20152 RVA: 0x006D213A File Offset: 0x006D033A
			public static void Fossil(Player player)
			{
				player.ammoCost80 = true;
			}

			// Token: 0x06004EB9 RID: 20153 RVA: 0x006D2397 File Offset: 0x006D0597
			public static void Necro(Player player)
			{
				player.rangedCrit += 10;
			}

			// Token: 0x06004EBA RID: 20154 RVA: 0x006D23A8 File Offset: 0x006D05A8
			public static void Pumpkin(Player player)
			{
				player.meleeDamage += 0.1f;
				player.magicDamage += 0.1f;
				player.rangedDamage += 0.1f;
				player.minionDamage += 0.1f;
			}

			// Token: 0x06004EBB RID: 20155 RVA: 0x006D23FD File Offset: 0x006D05FD
			public static void Platinum(Player player)
			{
				player.statDefense += 4;
			}

			// Token: 0x06004EBC RID: 20156 RVA: 0x006D240D File Offset: 0x006D060D
			public static void MetalTier2(Player player)
			{
				player.statDefense += 3;
			}

			// Token: 0x06004EBD RID: 20157 RVA: 0x006D241D File Offset: 0x006D061D
			public static void MetalTier1(Player player)
			{
				player.statDefense += 2;
			}

			// Token: 0x06004EBE RID: 20158 RVA: 0x006D242D File Offset: 0x006D062D
			public static void Shroomite(Player player)
			{
				player.shroomiteStealth = true;
			}

			// Token: 0x06004EBF RID: 20159 RVA: 0x006D2436 File Offset: 0x006D0636
			public static void Wood(Player player)
			{
				player.statDefense++;
			}

			// Token: 0x06004EC0 RID: 20160 RVA: 0x006D2446 File Offset: 0x006D0646
			public static void AshWood(Player player)
			{
				player.ashWoodBonus = true;
			}
		}
	}
}
