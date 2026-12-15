using System;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007D8 RID: 2008
	public class Conditions
	{
		// Token: 0x0600413A RID: 16698 RVA: 0x0064119C File Offset: 0x0063F39C
		public static bool SoulOfWhateverConditionCanDrop(DropAttemptInfo info)
		{
			if (info.npc.boss)
			{
				return false;
			}
			if (NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type])
			{
				return false;
			}
			int type = info.npc.type;
			if (type <= 15)
			{
				if (type != 1 && type - 13 > 2)
				{
					goto IL_51;
				}
			}
			else if (type != 121 && type != 535)
			{
				goto IL_51;
			}
			return false;
			IL_51:
			if (Main.remixWorld)
			{
				if (!Main.hardMode || info.npc.lifeMax <= 1 || info.npc.friendly || info.npc.value < 1f)
				{
					return false;
				}
			}
			else if (!Main.hardMode || info.npc.lifeMax <= 1 || info.npc.friendly || (double)info.npc.position.Y <= Main.rockLayer * 16.0 || info.npc.value < 1f)
			{
				return false;
			}
			return true;
		}

		// Token: 0x020007D9 RID: 2009
		public class NeverTrue : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600413C RID: 16700 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool CanDrop(DropAttemptInfo info)
			{
				return false;
			}

			// Token: 0x0600413D RID: 16701 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600413E RID: 16702 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007DA RID: 2010
		public class IsUsingSpecificAIValues : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004140 RID: 16704 RVA: 0x00641290 File Offset: 0x0063F490
			public IsUsingSpecificAIValues(int aislot, float valueToMatch)
			{
				this.aiSlotToCheck = aislot;
				this.valueToMatch = valueToMatch;
			}

			// Token: 0x06004141 RID: 16705 RVA: 0x006412A6 File Offset: 0x0063F4A6
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.ai[this.aiSlotToCheck] == this.valueToMatch;
			}

			// Token: 0x06004142 RID: 16706 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004143 RID: 16707 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}

			// Token: 0x04006DD5 RID: 28117
			public int aiSlotToCheck;

			// Token: 0x04006DD6 RID: 28118
			public float valueToMatch;
		}

		// Token: 0x020007DB RID: 2011
		public class FrostMoonDropGatingChance : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004144 RID: 16708 RVA: 0x006412C4 File Offset: 0x0063F4C4
			public bool CanDrop(DropAttemptInfo info)
			{
				if (!Main.snowMoon)
				{
					return false;
				}
				int num = NPC.waveNumber;
				if (Main.expertMode)
				{
					num += 5;
				}
				int num2 = (int)((double)(28 - num) / 2.5);
				if (Main.expertMode)
				{
					num2 -= 2;
				}
				if (num2 < 1)
				{
					num2 = 1;
				}
				return info.player.RollLuck(num2) == 0;
			}

			// Token: 0x06004145 RID: 16709 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004146 RID: 16710 RVA: 0x0064131C File Offset: 0x0063F51C
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.WaveBasedDrop");
			}
		}

		// Token: 0x020007DC RID: 2012
		public class PumpkinMoonDropGatingChance : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004148 RID: 16712 RVA: 0x00641328 File Offset: 0x0063F528
			public bool CanDrop(DropAttemptInfo info)
			{
				if (!Main.pumpkinMoon)
				{
					return false;
				}
				int num = NPC.waveNumber;
				if (Main.expertMode)
				{
					num += 5;
				}
				int num2 = (int)((double)(24 - num) / 2.5);
				if (Main.expertMode)
				{
					num2--;
				}
				if (num2 < 1)
				{
					num2 = 1;
				}
				return info.player.RollLuck(num2) == 0;
			}

			// Token: 0x06004149 RID: 16713 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600414A RID: 16714 RVA: 0x0064131C File Offset: 0x0063F51C
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.WaveBasedDrop");
			}
		}

		// Token: 0x020007DD RID: 2013
		public class FrostMoonDropGateForTrophies : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600414C RID: 16716 RVA: 0x00641380 File Offset: 0x0063F580
			public bool CanDrop(DropAttemptInfo info)
			{
				if (!Main.snowMoon)
				{
					return false;
				}
				int waveNumber = NPC.waveNumber;
				if (NPC.waveNumber < 15)
				{
					return false;
				}
				int num = 4;
				if (waveNumber == 16)
				{
					num = 4;
				}
				if (waveNumber == 17)
				{
					num = 3;
				}
				if (waveNumber == 18)
				{
					num = 3;
				}
				if (waveNumber == 19)
				{
					num = 2;
				}
				if (waveNumber >= 20)
				{
					num = 2;
				}
				if (Main.expertMode && Main.rand.Next(3) == 0)
				{
					num--;
				}
				return info.rng.Next(num) == 0;
			}

			// Token: 0x0600414D RID: 16717 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600414E RID: 16718 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007DE RID: 2014
		public class PumpkinMoonDropGateForTrophies : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004150 RID: 16720 RVA: 0x006413F4 File Offset: 0x0063F5F4
			public bool CanDrop(DropAttemptInfo info)
			{
				if (!Main.pumpkinMoon)
				{
					return false;
				}
				int waveNumber = NPC.waveNumber;
				if (NPC.waveNumber < 15)
				{
					return false;
				}
				int num = 4;
				if (waveNumber == 16)
				{
					num = 4;
				}
				if (waveNumber == 17)
				{
					num = 3;
				}
				if (waveNumber == 18)
				{
					num = 3;
				}
				if (waveNumber == 19)
				{
					num = 2;
				}
				if (waveNumber >= 20)
				{
					num = 2;
				}
				if (Main.expertMode && Main.rand.Next(3) == 0)
				{
					num--;
				}
				return info.rng.Next(num) == 0;
			}

			// Token: 0x06004151 RID: 16721 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004152 RID: 16722 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007DF RID: 2015
		public class IsPumpkinMoon : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004154 RID: 16724 RVA: 0x001414EB File Offset: 0x0013F6EB
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.pumpkinMoon;
			}

			// Token: 0x06004155 RID: 16725 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004156 RID: 16726 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E0 RID: 2016
		public class FromCertainWaveAndAbove : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004158 RID: 16728 RVA: 0x00641467 File Offset: 0x0063F667
			public FromCertainWaveAndAbove(int neededWave)
			{
				this.neededWave = neededWave;
			}

			// Token: 0x06004159 RID: 16729 RVA: 0x00641476 File Offset: 0x0063F676
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.waveNumber >= this.neededWave;
			}

			// Token: 0x0600415A RID: 16730 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600415B RID: 16731 RVA: 0x00641488 File Offset: 0x0063F688
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.PastWaveBasedDrop", this.neededWave);
			}

			// Token: 0x04006DD7 RID: 28119
			public int neededWave;
		}

		// Token: 0x020007E1 RID: 2017
		public class IsBloodMoonAndNotFromStatue : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600415C RID: 16732 RVA: 0x0064149F File Offset: 0x0063F69F
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.dayTime && Main.bloodMoon && !info.npc.SpawnedFromStatue && !info.IsInSimulation;
			}

			// Token: 0x0600415D RID: 16733 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600415E RID: 16734 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E2 RID: 2018
		public class DownedAllMechBosses : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004160 RID: 16736 RVA: 0x006414C7 File Offset: 0x0063F6C7
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
			}

			// Token: 0x06004161 RID: 16737 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004162 RID: 16738 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E3 RID: 2019
		public class DownedPlantera : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004164 RID: 16740 RVA: 0x006414DE File Offset: 0x0063F6DE
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedPlantBoss;
			}

			// Token: 0x06004165 RID: 16741 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004166 RID: 16742 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E4 RID: 2020
		public class IsHardmode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004168 RID: 16744 RVA: 0x004F48CA File Offset: 0x004F2ACA
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode;
			}

			// Token: 0x06004169 RID: 16745 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600416A RID: 16746 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E5 RID: 2021
		public class FirstTimeKillingPlantera : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600416C RID: 16748 RVA: 0x006414E5 File Offset: 0x0063F6E5
			public bool CanDrop(DropAttemptInfo info)
			{
				return !NPC.downedPlantBoss;
			}

			// Token: 0x0600416D RID: 16749 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600416E RID: 16750 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E6 RID: 2022
		public class MechanicalBossesDummyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004170 RID: 16752 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanDrop(DropAttemptInfo info)
			{
				return true;
			}

			// Token: 0x06004171 RID: 16753 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004172 RID: 16754 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007E7 RID: 2023
		public class PirateMap : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004174 RID: 16756 RVA: 0x006414F0 File Offset: 0x0063F6F0
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && Main.hardMode && (double)(info.npc.position.Y / 16f) < Main.worldSurface + 10.0 && (info.npc.Center.X / 16f < 380f || info.npc.Center.X / 16f > (float)(Main.maxTilesX - 380)) && !info.IsInSimulation;
			}

			// Token: 0x06004175 RID: 16757 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004176 RID: 16758 RVA: 0x0064158A File Offset: 0x0063F78A
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.PirateMap");
			}
		}

		// Token: 0x020007E8 RID: 2024
		public class IsChristmas : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004178 RID: 16760 RVA: 0x00641596 File Offset: 0x0063F796
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.xMas;
			}

			// Token: 0x06004179 RID: 16761 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600417A RID: 16762 RVA: 0x0064159D File Offset: 0x0063F79D
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsChristmas");
			}
		}

		// Token: 0x020007E9 RID: 2025
		public class NotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600417C RID: 16764 RVA: 0x006415A9 File Offset: 0x0063F7A9
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.expertMode;
			}

			// Token: 0x0600417D RID: 16765 RVA: 0x006415A9 File Offset: 0x0063F7A9
			public bool CanShowItemDropInUI()
			{
				return !Main.expertMode;
			}

			// Token: 0x0600417E RID: 16766 RVA: 0x006415B3 File Offset: 0x0063F7B3
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NotExpert");
			}
		}

		// Token: 0x020007EA RID: 2026
		public class DropExtraGel : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004180 RID: 16768 RVA: 0x006415BF File Offset: 0x0063F7BF
			public bool CanDrop(DropAttemptInfo info)
			{
				return SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06004181 RID: 16769 RVA: 0x006415BF File Offset: 0x0063F7BF
			public bool CanShowItemDropInUI()
			{
				return SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06004182 RID: 16770 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007EB RID: 2027
		public class NotDropExtraGel : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004184 RID: 16772 RVA: 0x006415C6 File Offset: 0x0063F7C6
			public bool CanDrop(DropAttemptInfo info)
			{
				return !SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06004185 RID: 16773 RVA: 0x006415C6 File Offset: 0x0063F7C6
			public bool CanShowItemDropInUI()
			{
				return !SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06004186 RID: 16774 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007EC RID: 2028
		public class NotMasterMode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004188 RID: 16776 RVA: 0x006415D0 File Offset: 0x0063F7D0
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.masterMode;
			}

			// Token: 0x06004189 RID: 16777 RVA: 0x006415D0 File Offset: 0x0063F7D0
			public bool CanShowItemDropInUI()
			{
				return !Main.masterMode;
			}

			// Token: 0x0600418A RID: 16778 RVA: 0x006415DA File Offset: 0x0063F7DA
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NotMasterMode");
			}
		}

		// Token: 0x020007ED RID: 2029
		public class MissingTwin : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600418C RID: 16780 RVA: 0x006415E8 File Offset: 0x0063F7E8
			public bool CanDrop(DropAttemptInfo info)
			{
				int type = 125;
				if (info.npc.type == 125)
				{
					type = 126;
				}
				return !NPC.AnyNPCs(type);
			}

			// Token: 0x0600418D RID: 16781 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600418E RID: 16782 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007EE RID: 2030
		public class EmpressOfLightIsGenuinelyEnraged : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004190 RID: 16784 RVA: 0x00641613 File Offset: 0x0063F813
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.AI_120_HallowBoss_IsGenuinelyEnraged();
			}

			// Token: 0x06004191 RID: 16785 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004192 RID: 16786 RVA: 0x00641620 File Offset: 0x0063F820
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.EmpressOfLightOnlyTookDamageWhileEnraged");
			}
		}

		// Token: 0x020007EF RID: 2031
		public class RedHatSkeletron : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004194 RID: 16788 RVA: 0x0064162C File Offset: 0x0063F82C
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.RedHatSkeletronAdjustmentsEnabled();
			}

			// Token: 0x06004195 RID: 16789 RVA: 0x00641639 File Offset: 0x0063F839
			public bool CanShowItemDropInUI()
			{
				return Main.Difficulty >= GameDifficultyLevel.Legendary;
			}

			// Token: 0x06004196 RID: 16790 RVA: 0x0064164A File Offset: 0x0063F84A
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.RedHatSkeletron");
			}
		}

		// Token: 0x020007F0 RID: 2032
		public class PlayerNeedsHealing : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004198 RID: 16792 RVA: 0x00641656 File Offset: 0x0063F856
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.player.statLife < info.player.statLifeMax2;
			}

			// Token: 0x06004199 RID: 16793 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600419A RID: 16794 RVA: 0x00641670 File Offset: 0x0063F870
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.PlayerNeedsHealing");
			}
		}

		// Token: 0x020007F1 RID: 2033
		public class MechdusaKill : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600419C RID: 16796 RVA: 0x0064167C File Offset: 0x0063F87C
			public bool CanDrop(DropAttemptInfo info)
			{
				if (!SpecialSeedFeatures.Mechdusa)
				{
					return false;
				}
				for (int i = 0; i < Conditions.MechdusaKill._targetList.Length; i++)
				{
					if (Conditions.MechdusaKill._targetList[i] != info.npc.type && NPC.AnyNPCs(Conditions.MechdusaKill._targetList[i]))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x0600419D RID: 16797 RVA: 0x006416C9 File Offset: 0x0063F8C9
			public bool CanShowItemDropInUI()
			{
				return SpecialSeedFeatures.Mechdusa;
			}

			// Token: 0x0600419E RID: 16798 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}

			// Token: 0x04006DD8 RID: 28120
			private static int[] _targetList = new int[]
			{
				127,
				126,
				125,
				134
			};
		}

		// Token: 0x020007F2 RID: 2034
		public class LegacyHack_IsBossAndExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041A1 RID: 16801 RVA: 0x006416E8 File Offset: 0x0063F8E8
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.boss && Main.expertMode;
			}

			// Token: 0x060041A2 RID: 16802 RVA: 0x006416FE File Offset: 0x0063F8FE
			public bool CanShowItemDropInUI()
			{
				return Main.expertMode;
			}

			// Token: 0x060041A3 RID: 16803 RVA: 0x00641705 File Offset: 0x0063F905
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.LegacyHack_IsBossAndExpert");
			}
		}

		// Token: 0x020007F3 RID: 2035
		public class LegacyHack_IsBossAndNotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041A5 RID: 16805 RVA: 0x00641711 File Offset: 0x0063F911
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.boss && !Main.expertMode;
			}

			// Token: 0x060041A6 RID: 16806 RVA: 0x006415A9 File Offset: 0x0063F7A9
			public bool CanShowItemDropInUI()
			{
				return !Main.expertMode;
			}

			// Token: 0x060041A7 RID: 16807 RVA: 0x0064172A File Offset: 0x0063F92A
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.LegacyHack_IsBossAndNotExpert");
			}
		}

		// Token: 0x020007F4 RID: 2036
		public class LegacyHack_IsABoss : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041A9 RID: 16809 RVA: 0x00641736 File Offset: 0x0063F936
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.boss;
			}

			// Token: 0x060041AA RID: 16810 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041AB RID: 16811 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020007F5 RID: 2037
		public class IsExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041AD RID: 16813 RVA: 0x006416FE File Offset: 0x0063F8FE
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.expertMode;
			}

			// Token: 0x060041AE RID: 16814 RVA: 0x006416FE File Offset: 0x0063F8FE
			public bool CanShowItemDropInUI()
			{
				return Main.expertMode;
			}

			// Token: 0x060041AF RID: 16815 RVA: 0x00641743 File Offset: 0x0063F943
			public string GetConditionDescription()
			{
				if (Main.masterMode)
				{
					return Language.GetTextValue("Bestiary_ItemDropConditions.IsMasterMode");
				}
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsExpert");
			}
		}

		// Token: 0x020007F6 RID: 2038
		public class IsMasterMode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041B1 RID: 16817 RVA: 0x00641761 File Offset: 0x0063F961
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.masterMode;
			}

			// Token: 0x060041B2 RID: 16818 RVA: 0x00641761 File Offset: 0x0063F961
			public bool CanShowItemDropInUI()
			{
				return Main.masterMode;
			}

			// Token: 0x060041B3 RID: 16819 RVA: 0x00641768 File Offset: 0x0063F968
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsMasterMode");
			}
		}

		// Token: 0x020007F7 RID: 2039
		public class IsCrimson : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041B5 RID: 16821 RVA: 0x00641774 File Offset: 0x0063F974
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.crimson;
			}

			// Token: 0x060041B6 RID: 16822 RVA: 0x00641774 File Offset: 0x0063F974
			public bool CanShowItemDropInUI()
			{
				return WorldGen.crimson;
			}

			// Token: 0x060041B7 RID: 16823 RVA: 0x0064177B File Offset: 0x0063F97B
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCrimson");
			}
		}

		// Token: 0x020007F8 RID: 2040
		public class IsCorruption : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041B9 RID: 16825 RVA: 0x00641787 File Offset: 0x0063F987
			public bool CanDrop(DropAttemptInfo info)
			{
				return !WorldGen.crimson;
			}

			// Token: 0x060041BA RID: 16826 RVA: 0x00641787 File Offset: 0x0063F987
			public bool CanShowItemDropInUI()
			{
				return !WorldGen.crimson;
			}

			// Token: 0x060041BB RID: 16827 RVA: 0x00641791 File Offset: 0x0063F991
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCorruption");
			}
		}

		// Token: 0x020007F9 RID: 2041
		public class IsCrimsonAndNotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041BD RID: 16829 RVA: 0x0064179D File Offset: 0x0063F99D
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x060041BE RID: 16830 RVA: 0x0064179D File Offset: 0x0063F99D
			public bool CanShowItemDropInUI()
			{
				return WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x060041BF RID: 16831 RVA: 0x006417B0 File Offset: 0x0063F9B0
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCrimsonAndNotExpert");
			}
		}

		// Token: 0x020007FA RID: 2042
		public class IsCorruptionAndNotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041C1 RID: 16833 RVA: 0x006417BC File Offset: 0x0063F9BC
			public bool CanDrop(DropAttemptInfo info)
			{
				return !WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x060041C2 RID: 16834 RVA: 0x006417BC File Offset: 0x0063F9BC
			public bool CanShowItemDropInUI()
			{
				return !WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x060041C3 RID: 16835 RVA: 0x006417CF File Offset: 0x0063F9CF
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCorruptionAndNotExpert");
			}
		}

		// Token: 0x020007FB RID: 2043
		public class HalloweenWeapons : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041C5 RID: 16837 RVA: 0x006417DC File Offset: 0x0063F9DC
			public bool CanDrop(DropAttemptInfo info)
			{
				float num = 500f * GameDifficultyData.EnemyMoneyDropMultiplier.Sample(Main.Difficulty);
				float num2 = 40f * GameDifficultyData.EnemyDamageMultiplier.Sample(Main.Difficulty);
				float num3 = 20f;
				return Main.halloween && info.npc.value > 0f && info.npc.value < num && (float)info.npc.damage < num2 && (float)info.npc.defense < num3 && !info.IsInSimulation;
			}

			// Token: 0x060041C6 RID: 16838 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041C7 RID: 16839 RVA: 0x00641871 File Offset: 0x0063FA71
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.HalloweenWeapons");
			}
		}

		// Token: 0x020007FC RID: 2044
		public class SoulOfNight : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041C9 RID: 16841 RVA: 0x0064187D File Offset: 0x0063FA7D
			public bool CanDrop(DropAttemptInfo info)
			{
				return Conditions.SoulOfWhateverConditionCanDrop(info) && (info.player.ZoneCorrupt || info.player.ZoneCrimson);
			}

			// Token: 0x060041CA RID: 16842 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041CB RID: 16843 RVA: 0x006418A3 File Offset: 0x0063FAA3
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.SoulOfNight");
			}
		}

		// Token: 0x020007FD RID: 2045
		public class SoulOfLight : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041CD RID: 16845 RVA: 0x006418AF File Offset: 0x0063FAAF
			public bool CanDrop(DropAttemptInfo info)
			{
				return Conditions.SoulOfWhateverConditionCanDrop(info) && info.player.ZoneHallow;
			}

			// Token: 0x060041CE RID: 16846 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041CF RID: 16847 RVA: 0x006418C6 File Offset: 0x0063FAC6
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.SoulOfLight");
			}
		}

		// Token: 0x020007FE RID: 2046
		public class NotFromStatue : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041D1 RID: 16849 RVA: 0x006418D2 File Offset: 0x0063FAD2
			public bool CanDrop(DropAttemptInfo info)
			{
				return !info.npc.SpawnedFromStatue;
			}

			// Token: 0x060041D2 RID: 16850 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041D3 RID: 16851 RVA: 0x006418E2 File Offset: 0x0063FAE2
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NotFromStatue");
			}
		}

		// Token: 0x020007FF RID: 2047
		public class HalloweenGoodieBagDrop : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041D5 RID: 16853 RVA: 0x006418F0 File Offset: 0x0063FAF0
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.halloween && info.npc.lifeMax > 1 && info.npc.damage > 0 && !info.npc.friendly && info.npc.type != 121 && info.npc.type != 23 && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060041D6 RID: 16854 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041D7 RID: 16855 RVA: 0x00641968 File Offset: 0x0063FB68
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.HalloweenGoodieBagDrop");
			}
		}

		// Token: 0x02000800 RID: 2048
		public class XmasPresentDrop : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041D9 RID: 16857 RVA: 0x00641974 File Offset: 0x0063FB74
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.xMas && info.npc.lifeMax > 1 && info.npc.damage > 0 && !info.npc.friendly && info.npc.type != 121 && info.npc.type != 23 && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060041DA RID: 16858 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041DB RID: 16859 RVA: 0x006419EC File Offset: 0x0063FBEC
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.XmasPresentDrop");
			}
		}

		// Token: 0x02000801 RID: 2049
		public class LivingFlames : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041DD RID: 16861 RVA: 0x006419F8 File Offset: 0x0063FBF8
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.lifeMax > 5 && info.npc.value > 0f && !info.npc.friendly && Main.hardMode && info.npc.position.Y / 16f > (float)Main.UnderworldLayer && !info.IsInSimulation;
			}

			// Token: 0x060041DE RID: 16862 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041DF RID: 16863 RVA: 0x00641A62 File Offset: 0x0063FC62
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.LivingFlames");
			}
		}

		// Token: 0x02000802 RID: 2050
		public class NamedNPC : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041E1 RID: 16865 RVA: 0x00641A6E File Offset: 0x0063FC6E
			public NamedNPC(string neededName)
			{
				this.neededName = neededName;
			}

			// Token: 0x060041E2 RID: 16866 RVA: 0x00641A7D File Offset: 0x0063FC7D
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.HasGivenName && info.npc.GivenName == Language.GetTextValue(this.neededName);
			}

			// Token: 0x060041E3 RID: 16867 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041E4 RID: 16868 RVA: 0x00641AA9 File Offset: 0x0063FCA9
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NamedNPC");
			}

			// Token: 0x04006DD9 RID: 28121
			public string neededName;
		}

		// Token: 0x02000803 RID: 2051
		public class HallowKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041E5 RID: 16869 RVA: 0x00641AB8 File Offset: 0x0063FCB8
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneHallow;
			}

			// Token: 0x060041E6 RID: 16870 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041E7 RID: 16871 RVA: 0x00641B06 File Offset: 0x0063FD06
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.HallowKeyCondition");
			}
		}

		// Token: 0x02000804 RID: 2052
		public class JungleKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041E9 RID: 16873 RVA: 0x00641B14 File Offset: 0x0063FD14
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneJungle;
			}

			// Token: 0x060041EA RID: 16874 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041EB RID: 16875 RVA: 0x00641B62 File Offset: 0x0063FD62
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.JungleKeyCondition");
			}
		}

		// Token: 0x02000805 RID: 2053
		public class CorruptKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041ED RID: 16877 RVA: 0x00641B70 File Offset: 0x0063FD70
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneCorrupt;
			}

			// Token: 0x060041EE RID: 16878 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041EF RID: 16879 RVA: 0x00641BBE File Offset: 0x0063FDBE
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.CorruptKeyCondition");
			}
		}

		// Token: 0x02000806 RID: 2054
		public class CrimsonKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041F1 RID: 16881 RVA: 0x00641BCC File Offset: 0x0063FDCC
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneCrimson;
			}

			// Token: 0x060041F2 RID: 16882 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041F3 RID: 16883 RVA: 0x00641C1A File Offset: 0x0063FE1A
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.CrimsonKeyCondition");
			}
		}

		// Token: 0x02000807 RID: 2055
		public class FrozenKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041F5 RID: 16885 RVA: 0x00641C28 File Offset: 0x0063FE28
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneSnow;
			}

			// Token: 0x060041F6 RID: 16886 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041F7 RID: 16887 RVA: 0x00641C76 File Offset: 0x0063FE76
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.FrozenKeyCondition");
			}
		}

		// Token: 0x02000808 RID: 2056
		public class DesertKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041F9 RID: 16889 RVA: 0x00641C84 File Offset: 0x0063FE84
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneDesert && !info.player.ZoneBeach;
			}

			// Token: 0x060041FA RID: 16890 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041FB RID: 16891 RVA: 0x00641CE2 File Offset: 0x0063FEE2
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.DesertKeyCondition");
			}
		}

		// Token: 0x02000809 RID: 2057
		public class BeatAnyMechBoss : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060041FD RID: 16893 RVA: 0x00641CEE File Offset: 0x0063FEEE
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedMechBossAny;
			}

			// Token: 0x060041FE RID: 16894 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060041FF RID: 16895 RVA: 0x00641CF5 File Offset: 0x0063FEF5
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.BeatAnyMechBoss");
			}
		}

		// Token: 0x0200080A RID: 2058
		public class YoyoCascade : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004201 RID: 16897 RVA: 0x00641D04 File Offset: 0x0063FF04
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.hardMode && info.npc.HasPlayerTarget && info.npc.lifeMax > 5 && !info.npc.friendly && info.npc.value > 0f && info.npc.position.Y / 16f > (float)(Main.maxTilesY - 350) && NPC.downedBoss3 && !info.IsInSimulation;
			}

			// Token: 0x06004202 RID: 16898 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004203 RID: 16899 RVA: 0x00641D88 File Offset: 0x0063FF88
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyoCascade");
			}
		}

		// Token: 0x0200080B RID: 2059
		public class YoyosAmarok : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004205 RID: 16901 RVA: 0x00641D94 File Offset: 0x0063FF94
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && info.npc.HasPlayerTarget && info.player.ZoneSnow && info.npc.lifeMax > 5 && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x06004206 RID: 16902 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004207 RID: 16903 RVA: 0x00641DFA File Offset: 0x0063FFFA
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosAmarok");
			}
		}

		// Token: 0x0200080C RID: 2060
		public class YoyosYelets : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004209 RID: 16905 RVA: 0x00641E08 File Offset: 0x00640008
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && info.player.ZoneJungle && NPC.downedMechBossAny && info.npc.lifeMax > 5 && info.npc.HasPlayerTarget && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x0600420A RID: 16906 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600420B RID: 16907 RVA: 0x00641E75 File Offset: 0x00640075
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosYelets");
			}
		}

		// Token: 0x0200080D RID: 2061
		public class YoyosKraken : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600420D RID: 16909 RVA: 0x00641E84 File Offset: 0x00640084
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && info.player.ZoneDungeon && NPC.downedPlantBoss && info.npc.lifeMax > 5 && info.npc.HasPlayerTarget && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x0600420E RID: 16910 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600420F RID: 16911 RVA: 0x00641EF1 File Offset: 0x006400F1
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosKraken");
			}
		}

		// Token: 0x0200080E RID: 2062
		public class YoyosHelFire : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004211 RID: 16913 RVA: 0x00641F00 File Offset: 0x00640100
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && !info.player.ZoneDungeon && (double)(info.npc.position.Y / 16f) > (Main.rockLayer + (double)(Main.maxTilesY * 2)) / 3.0 && info.npc.lifeMax > 5 && info.npc.HasPlayerTarget && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x06004212 RID: 16914 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004213 RID: 16915 RVA: 0x00641F9A File Offset: 0x0064019A
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosHelFire");
			}
		}

		// Token: 0x0200080F RID: 2063
		public class WindyEnoughForKiteDrops : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004215 RID: 16917 RVA: 0x00641FA6 File Offset: 0x006401A6
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.WindyEnoughForKiteDrops;
			}

			// Token: 0x06004216 RID: 16918 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06004217 RID: 16919 RVA: 0x00641FAD File Offset: 0x006401AD
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsItAHappyWindyDay");
			}
		}

		// Token: 0x02000810 RID: 2064
		public class Easymode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004219 RID: 16921 RVA: 0x00641FB9 File Offset: 0x006401B9
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.hardMode;
			}

			// Token: 0x0600421A RID: 16922 RVA: 0x00641FB9 File Offset: 0x006401B9
			public bool CanShowItemDropInUI()
			{
				return !Main.hardMode;
			}

			// Token: 0x0600421B RID: 16923 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000811 RID: 2065
		public class RemixSeed : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600421D RID: 16925 RVA: 0x00641FC3 File Offset: 0x006401C3
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.remixWorld;
			}

			// Token: 0x0600421E RID: 16926 RVA: 0x00641FC3 File Offset: 0x006401C3
			public bool CanShowItemDropInUI()
			{
				return Main.remixWorld;
			}

			// Token: 0x0600421F RID: 16927 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000812 RID: 2066
		public class NotRemixSeed : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004221 RID: 16929 RVA: 0x00641FCA File Offset: 0x006401CA
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.remixWorld;
			}

			// Token: 0x06004222 RID: 16930 RVA: 0x00641FCA File Offset: 0x006401CA
			public bool CanShowItemDropInUI()
			{
				return !Main.remixWorld;
			}

			// Token: 0x06004223 RID: 16931 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000813 RID: 2067
		public class RemixSeedEasymode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004225 RID: 16933 RVA: 0x00641FD4 File Offset: 0x006401D4
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x06004226 RID: 16934 RVA: 0x00641FD4 File Offset: 0x006401D4
			public bool CanShowItemDropInUI()
			{
				return Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x06004227 RID: 16935 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000814 RID: 2068
		public class RemixSeedHardmode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004229 RID: 16937 RVA: 0x00641FE7 File Offset: 0x006401E7
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.remixWorld && Main.hardMode;
			}

			// Token: 0x0600422A RID: 16938 RVA: 0x00641FE7 File Offset: 0x006401E7
			public bool CanShowItemDropInUI()
			{
				return Main.remixWorld && Main.hardMode;
			}

			// Token: 0x0600422B RID: 16939 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000815 RID: 2069
		public class NotRemixSeedEasymode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600422D RID: 16941 RVA: 0x00641FF7 File Offset: 0x006401F7
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x0600422E RID: 16942 RVA: 0x00641FF7 File Offset: 0x006401F7
			public bool CanShowItemDropInUI()
			{
				return !Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x0600422F RID: 16943 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000816 RID: 2070
		public class NotRemixSeedHardmode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004231 RID: 16945 RVA: 0x0064200A File Offset: 0x0064020A
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.remixWorld && Main.hardMode;
			}

			// Token: 0x06004232 RID: 16946 RVA: 0x0064200A File Offset: 0x0064020A
			public bool CanShowItemDropInUI()
			{
				return !Main.remixWorld && Main.hardMode;
			}

			// Token: 0x06004233 RID: 16947 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000817 RID: 2071
		public class EyeOfCthulhuDefeatedAndNoAltarsInWorld : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004235 RID: 16949 RVA: 0x0064201A File Offset: 0x0064021A
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedBoss1 && WorldGen.Skyblock.noAltars;
			}

			// Token: 0x06004236 RID: 16950 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool CanShowItemDropInUI()
			{
				return false;
			}

			// Token: 0x06004237 RID: 16951 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000818 RID: 2072
		public class TenthAnniversaryIsUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004239 RID: 16953 RVA: 0x0064202A File Offset: 0x0064022A
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.tenthAnniversaryWorld;
			}

			// Token: 0x0600423A RID: 16954 RVA: 0x0064202A File Offset: 0x0064022A
			public bool CanShowItemDropInUI()
			{
				return Main.tenthAnniversaryWorld;
			}

			// Token: 0x0600423B RID: 16955 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000819 RID: 2073
		public class TenthAnniversaryIsNotUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600423D RID: 16957 RVA: 0x00642031 File Offset: 0x00640231
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.tenthAnniversaryWorld;
			}

			// Token: 0x0600423E RID: 16958 RVA: 0x00642031 File Offset: 0x00640231
			public bool CanShowItemDropInUI()
			{
				return !Main.tenthAnniversaryWorld;
			}

			// Token: 0x0600423F RID: 16959 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200081A RID: 2074
		public class DontStarveIsUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004241 RID: 16961 RVA: 0x0064203B File Offset: 0x0064023B
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.dontStarveWorld;
			}

			// Token: 0x06004242 RID: 16962 RVA: 0x0064203B File Offset: 0x0064023B
			public bool CanShowItemDropInUI()
			{
				return Main.dontStarveWorld;
			}

			// Token: 0x06004243 RID: 16963 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200081B RID: 2075
		public class DontStarveIsNotUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004245 RID: 16965 RVA: 0x00642042 File Offset: 0x00640242
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.dontStarveWorld;
			}

			// Token: 0x06004246 RID: 16966 RVA: 0x00642042 File Offset: 0x00640242
			public bool CanShowItemDropInUI()
			{
				return !Main.dontStarveWorld;
			}

			// Token: 0x06004247 RID: 16967 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200081C RID: 2076
		public class SkyblockIsUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004249 RID: 16969 RVA: 0x0064204C File Offset: 0x0064024C
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x0600424A RID: 16970 RVA: 0x0064204C File Offset: 0x0064024C
			public bool CanShowItemDropInUI()
			{
				return WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x0600424B RID: 16971 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200081D RID: 2077
		public class SkyblockIsNotUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600424D RID: 16973 RVA: 0x00642053 File Offset: 0x00640253
			public bool CanDrop(DropAttemptInfo info)
			{
				return !WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x0600424E RID: 16974 RVA: 0x00642053 File Offset: 0x00640253
			public bool CanShowItemDropInUI()
			{
				return !WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x0600424F RID: 16975 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200081E RID: 2078
		public class SkyblockIsUpNoSickle : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06004251 RID: 16977 RVA: 0x0064205D File Offset: 0x0064025D
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.Skyblock.lowTiles && !info.player.HasItemInInventoryOrOpenVoidBag(1786);
			}

			// Token: 0x06004252 RID: 16978 RVA: 0x001D13AB File Offset: 0x001CF5AB
			public bool CanShowItemDropInUI()
			{
				return false;
			}

			// Token: 0x06004253 RID: 16979 RVA: 0x00323B1B File Offset: 0x00321D1B
			public string GetConditionDescription()
			{
				return null;
			}
		}
	}
}
