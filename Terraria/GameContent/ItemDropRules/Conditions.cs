using System;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000675 RID: 1653
	public class Conditions
	{
		// Token: 0x0600360D RID: 13837 RVA: 0x005E3AD8 File Offset: 0x005E1CD8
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

		// Token: 0x02000676 RID: 1654
		public class NeverTrue : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600360F RID: 13839 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool CanDrop(DropAttemptInfo info)
			{
				return false;
			}

			// Token: 0x06003610 RID: 13840 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003611 RID: 13841 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000677 RID: 1655
		public class IsUsingSpecificAIValues : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003613 RID: 13843 RVA: 0x005E3BCC File Offset: 0x005E1DCC
			public IsUsingSpecificAIValues(int aislot, float valueToMatch)
			{
				this.aiSlotToCheck = aislot;
				this.valueToMatch = valueToMatch;
			}

			// Token: 0x06003614 RID: 13844 RVA: 0x005E3BE2 File Offset: 0x005E1DE2
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.ai[this.aiSlotToCheck] == this.valueToMatch;
			}

			// Token: 0x06003615 RID: 13845 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003616 RID: 13846 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}

			// Token: 0x0400658D RID: 25997
			public int aiSlotToCheck;

			// Token: 0x0400658E RID: 25998
			public float valueToMatch;
		}

		// Token: 0x02000678 RID: 1656
		public class FrostMoonDropGatingChance : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003617 RID: 13847 RVA: 0x005E3C00 File Offset: 0x005E1E00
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

			// Token: 0x06003618 RID: 13848 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003619 RID: 13849 RVA: 0x005E3C58 File Offset: 0x005E1E58
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.WaveBasedDrop");
			}
		}

		// Token: 0x02000679 RID: 1657
		public class PumpkinMoonDropGatingChance : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600361B RID: 13851 RVA: 0x005E3C64 File Offset: 0x005E1E64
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

			// Token: 0x0600361C RID: 13852 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600361D RID: 13853 RVA: 0x005E3C58 File Offset: 0x005E1E58
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.WaveBasedDrop");
			}
		}

		// Token: 0x0200067A RID: 1658
		public class FrostMoonDropGateForTrophies : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600361F RID: 13855 RVA: 0x005E3CBC File Offset: 0x005E1EBC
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

			// Token: 0x06003620 RID: 13856 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003621 RID: 13857 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200067B RID: 1659
		public class PumpkinMoonDropGateForTrophies : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003623 RID: 13859 RVA: 0x005E3D30 File Offset: 0x005E1F30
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

			// Token: 0x06003624 RID: 13860 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003625 RID: 13861 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200067C RID: 1660
		public class IsPumpkinMoon : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003627 RID: 13863 RVA: 0x0042504F File Offset: 0x0042324F
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.pumpkinMoon;
			}

			// Token: 0x06003628 RID: 13864 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003629 RID: 13865 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200067D RID: 1661
		public class FromCertainWaveAndAbove : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600362B RID: 13867 RVA: 0x005E3DA3 File Offset: 0x005E1FA3
			public FromCertainWaveAndAbove(int neededWave)
			{
				this.neededWave = neededWave;
			}

			// Token: 0x0600362C RID: 13868 RVA: 0x005E3DB2 File Offset: 0x005E1FB2
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.waveNumber >= this.neededWave;
			}

			// Token: 0x0600362D RID: 13869 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600362E RID: 13870 RVA: 0x005E3DC4 File Offset: 0x005E1FC4
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.PastWaveBasedDrop", this.neededWave);
			}

			// Token: 0x0400658F RID: 25999
			public int neededWave;
		}

		// Token: 0x0200067E RID: 1662
		public class IsBloodMoonAndNotFromStatue : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600362F RID: 13871 RVA: 0x005E3DDB File Offset: 0x005E1FDB
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.dayTime && Main.bloodMoon && !info.npc.SpawnedFromStatue && !info.IsInSimulation;
			}

			// Token: 0x06003630 RID: 13872 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003631 RID: 13873 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200067F RID: 1663
		public class DownedAllMechBosses : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003633 RID: 13875 RVA: 0x005E3E03 File Offset: 0x005E2003
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
			}

			// Token: 0x06003634 RID: 13876 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003635 RID: 13877 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000680 RID: 1664
		public class DownedPlantera : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003637 RID: 13879 RVA: 0x005E3E1A File Offset: 0x005E201A
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedPlantBoss;
			}

			// Token: 0x06003638 RID: 13880 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003639 RID: 13881 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000681 RID: 1665
		public class IsHardmode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600363B RID: 13883 RVA: 0x00528AA5 File Offset: 0x00526CA5
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode;
			}

			// Token: 0x0600363C RID: 13884 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600363D RID: 13885 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000682 RID: 1666
		public class FirstTimeKillingPlantera : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600363F RID: 13887 RVA: 0x005E3E21 File Offset: 0x005E2021
			public bool CanDrop(DropAttemptInfo info)
			{
				return !NPC.downedPlantBoss;
			}

			// Token: 0x06003640 RID: 13888 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003641 RID: 13889 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000683 RID: 1667
		public class MechanicalBossesDummyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003643 RID: 13891 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanDrop(DropAttemptInfo info)
			{
				return true;
			}

			// Token: 0x06003644 RID: 13892 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003645 RID: 13893 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000684 RID: 1668
		public class PirateMap : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003647 RID: 13895 RVA: 0x005E3E2C File Offset: 0x005E202C
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && Main.hardMode && (double)(info.npc.position.Y / 16f) < Main.worldSurface + 10.0 && (info.npc.Center.X / 16f < 380f || info.npc.Center.X / 16f > (float)(Main.maxTilesX - 380)) && !info.IsInSimulation;
			}

			// Token: 0x06003648 RID: 13896 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003649 RID: 13897 RVA: 0x005E3EC6 File Offset: 0x005E20C6
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.PirateMap");
			}
		}

		// Token: 0x02000685 RID: 1669
		public class IsChristmas : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600364B RID: 13899 RVA: 0x005E3ED2 File Offset: 0x005E20D2
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.xMas;
			}

			// Token: 0x0600364C RID: 13900 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600364D RID: 13901 RVA: 0x005E3ED9 File Offset: 0x005E20D9
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsChristmas");
			}
		}

		// Token: 0x02000686 RID: 1670
		public class NotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600364F RID: 13903 RVA: 0x005E3EE5 File Offset: 0x005E20E5
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.expertMode;
			}

			// Token: 0x06003650 RID: 13904 RVA: 0x005E3EE5 File Offset: 0x005E20E5
			public bool CanShowItemDropInUI()
			{
				return !Main.expertMode;
			}

			// Token: 0x06003651 RID: 13905 RVA: 0x005E3EEF File Offset: 0x005E20EF
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NotExpert");
			}
		}

		// Token: 0x02000687 RID: 1671
		public class DropExtraGel : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003653 RID: 13907 RVA: 0x005E3EFB File Offset: 0x005E20FB
			public bool CanDrop(DropAttemptInfo info)
			{
				return SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06003654 RID: 13908 RVA: 0x005E3EFB File Offset: 0x005E20FB
			public bool CanShowItemDropInUI()
			{
				return SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06003655 RID: 13909 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000688 RID: 1672
		public class NotDropExtraGel : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003657 RID: 13911 RVA: 0x005E3F02 File Offset: 0x005E2102
			public bool CanDrop(DropAttemptInfo info)
			{
				return !SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06003658 RID: 13912 RVA: 0x005E3F02 File Offset: 0x005E2102
			public bool CanShowItemDropInUI()
			{
				return !SpecialSeedFeatures.ShouldDropExtraGel;
			}

			// Token: 0x06003659 RID: 13913 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000689 RID: 1673
		public class NotMasterMode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600365B RID: 13915 RVA: 0x005E3F0C File Offset: 0x005E210C
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.masterMode;
			}

			// Token: 0x0600365C RID: 13916 RVA: 0x005E3F0C File Offset: 0x005E210C
			public bool CanShowItemDropInUI()
			{
				return !Main.masterMode;
			}

			// Token: 0x0600365D RID: 13917 RVA: 0x005E3F16 File Offset: 0x005E2116
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NotMasterMode");
			}
		}

		// Token: 0x0200068A RID: 1674
		public class MissingTwin : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600365F RID: 13919 RVA: 0x005E3F24 File Offset: 0x005E2124
			public bool CanDrop(DropAttemptInfo info)
			{
				int type = 125;
				if (info.npc.type == 125)
				{
					type = 126;
				}
				return !NPC.AnyNPCs(type);
			}

			// Token: 0x06003660 RID: 13920 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003661 RID: 13921 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x0200068B RID: 1675
		public class EmpressOfLightIsGenuinelyEnraged : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003663 RID: 13923 RVA: 0x005E3F4F File Offset: 0x005E214F
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.AI_120_HallowBoss_IsGenuinelyEnraged();
			}

			// Token: 0x06003664 RID: 13924 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x06003665 RID: 13925 RVA: 0x005E3F5C File Offset: 0x005E215C
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.EmpressOfLightOnlyTookDamageWhileEnraged");
			}
		}

		// Token: 0x0200068C RID: 1676
		public class RedHatSkeletron : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003667 RID: 13927 RVA: 0x005E3F68 File Offset: 0x005E2168
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.RedHatSkeletronAdjustmentsEnabled();
			}

			// Token: 0x06003668 RID: 13928 RVA: 0x005E3F75 File Offset: 0x005E2175
			public bool CanShowItemDropInUI()
			{
				return Main.Difficulty >= GameDifficultyLevel.Legendary;
			}

			// Token: 0x06003669 RID: 13929 RVA: 0x005E3F86 File Offset: 0x005E2186
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.RedHatSkeletron");
			}
		}

		// Token: 0x0200068D RID: 1677
		public class PlayerNeedsHealing : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600366B RID: 13931 RVA: 0x005E3F92 File Offset: 0x005E2192
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.player.statLife < info.player.statLifeMax2;
			}

			// Token: 0x0600366C RID: 13932 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600366D RID: 13933 RVA: 0x005E3FAC File Offset: 0x005E21AC
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.PlayerNeedsHealing");
			}
		}

		// Token: 0x0200068E RID: 1678
		public class MechdusaKill : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600366F RID: 13935 RVA: 0x005E3FB8 File Offset: 0x005E21B8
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

			// Token: 0x06003670 RID: 13936 RVA: 0x005E4005 File Offset: 0x005E2205
			public bool CanShowItemDropInUI()
			{
				return SpecialSeedFeatures.Mechdusa;
			}

			// Token: 0x06003671 RID: 13937 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}

			// Token: 0x04006590 RID: 26000
			private static int[] _targetList = new int[]
			{
				127,
				126,
				125,
				134
			};
		}

		// Token: 0x0200068F RID: 1679
		public class LegacyHack_IsBossAndExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003674 RID: 13940 RVA: 0x005E4024 File Offset: 0x005E2224
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.boss && Main.expertMode;
			}

			// Token: 0x06003675 RID: 13941 RVA: 0x005E403A File Offset: 0x005E223A
			public bool CanShowItemDropInUI()
			{
				return Main.expertMode;
			}

			// Token: 0x06003676 RID: 13942 RVA: 0x005E4041 File Offset: 0x005E2241
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.LegacyHack_IsBossAndExpert");
			}
		}

		// Token: 0x02000690 RID: 1680
		public class LegacyHack_IsBossAndNotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003678 RID: 13944 RVA: 0x005E404D File Offset: 0x005E224D
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.boss && !Main.expertMode;
			}

			// Token: 0x06003679 RID: 13945 RVA: 0x005E3EE5 File Offset: 0x005E20E5
			public bool CanShowItemDropInUI()
			{
				return !Main.expertMode;
			}

			// Token: 0x0600367A RID: 13946 RVA: 0x005E4066 File Offset: 0x005E2266
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.LegacyHack_IsBossAndNotExpert");
			}
		}

		// Token: 0x02000691 RID: 1681
		public class LegacyHack_IsABoss : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600367C RID: 13948 RVA: 0x005E4072 File Offset: 0x005E2272
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.boss;
			}

			// Token: 0x0600367D RID: 13949 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600367E RID: 13950 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x02000692 RID: 1682
		public class IsExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003680 RID: 13952 RVA: 0x005E403A File Offset: 0x005E223A
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.expertMode;
			}

			// Token: 0x06003681 RID: 13953 RVA: 0x005E403A File Offset: 0x005E223A
			public bool CanShowItemDropInUI()
			{
				return Main.expertMode;
			}

			// Token: 0x06003682 RID: 13954 RVA: 0x005E407F File Offset: 0x005E227F
			public string GetConditionDescription()
			{
				if (Main.masterMode)
				{
					return Language.GetTextValue("Bestiary_ItemDropConditions.IsMasterMode");
				}
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsExpert");
			}
		}

		// Token: 0x02000693 RID: 1683
		public class IsMasterMode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003684 RID: 13956 RVA: 0x005E409D File Offset: 0x005E229D
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.masterMode;
			}

			// Token: 0x06003685 RID: 13957 RVA: 0x005E409D File Offset: 0x005E229D
			public bool CanShowItemDropInUI()
			{
				return Main.masterMode;
			}

			// Token: 0x06003686 RID: 13958 RVA: 0x005E40A4 File Offset: 0x005E22A4
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsMasterMode");
			}
		}

		// Token: 0x02000694 RID: 1684
		public class IsCrimson : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003688 RID: 13960 RVA: 0x005E40B0 File Offset: 0x005E22B0
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.crimson;
			}

			// Token: 0x06003689 RID: 13961 RVA: 0x005E40B0 File Offset: 0x005E22B0
			public bool CanShowItemDropInUI()
			{
				return WorldGen.crimson;
			}

			// Token: 0x0600368A RID: 13962 RVA: 0x005E40B7 File Offset: 0x005E22B7
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCrimson");
			}
		}

		// Token: 0x02000695 RID: 1685
		public class IsCorruption : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600368C RID: 13964 RVA: 0x005E40C3 File Offset: 0x005E22C3
			public bool CanDrop(DropAttemptInfo info)
			{
				return !WorldGen.crimson;
			}

			// Token: 0x0600368D RID: 13965 RVA: 0x005E40C3 File Offset: 0x005E22C3
			public bool CanShowItemDropInUI()
			{
				return !WorldGen.crimson;
			}

			// Token: 0x0600368E RID: 13966 RVA: 0x005E40CD File Offset: 0x005E22CD
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCorruption");
			}
		}

		// Token: 0x02000696 RID: 1686
		public class IsCrimsonAndNotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003690 RID: 13968 RVA: 0x005E40D9 File Offset: 0x005E22D9
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x06003691 RID: 13969 RVA: 0x005E40D9 File Offset: 0x005E22D9
			public bool CanShowItemDropInUI()
			{
				return WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x06003692 RID: 13970 RVA: 0x005E40EC File Offset: 0x005E22EC
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCrimsonAndNotExpert");
			}
		}

		// Token: 0x02000697 RID: 1687
		public class IsCorruptionAndNotExpert : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003694 RID: 13972 RVA: 0x005E40F8 File Offset: 0x005E22F8
			public bool CanDrop(DropAttemptInfo info)
			{
				return !WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x06003695 RID: 13973 RVA: 0x005E40F8 File Offset: 0x005E22F8
			public bool CanShowItemDropInUI()
			{
				return !WorldGen.crimson && !Main.expertMode;
			}

			// Token: 0x06003696 RID: 13974 RVA: 0x005E410B File Offset: 0x005E230B
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsCorruptionAndNotExpert");
			}
		}

		// Token: 0x02000698 RID: 1688
		public class HalloweenWeapons : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003698 RID: 13976 RVA: 0x005E4118 File Offset: 0x005E2318
			public bool CanDrop(DropAttemptInfo info)
			{
				float num = 500f * GameDifficultyData.EnemyMoneyDropMultiplier.Sample(Main.Difficulty);
				float num2 = 40f * GameDifficultyData.EnemyDamageMultiplier.Sample(Main.Difficulty);
				float num3 = 20f;
				return Main.halloween && info.npc.value > 0f && info.npc.value < num && (float)info.npc.damage < num2 && (float)info.npc.defense < num3 && !info.IsInSimulation;
			}

			// Token: 0x06003699 RID: 13977 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600369A RID: 13978 RVA: 0x005E41AD File Offset: 0x005E23AD
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.HalloweenWeapons");
			}
		}

		// Token: 0x02000699 RID: 1689
		public class SoulOfNight : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600369C RID: 13980 RVA: 0x005E41B9 File Offset: 0x005E23B9
			public bool CanDrop(DropAttemptInfo info)
			{
				return Conditions.SoulOfWhateverConditionCanDrop(info) && (info.player.ZoneCorrupt || info.player.ZoneCrimson);
			}

			// Token: 0x0600369D RID: 13981 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x0600369E RID: 13982 RVA: 0x005E41DF File Offset: 0x005E23DF
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.SoulOfNight");
			}
		}

		// Token: 0x0200069A RID: 1690
		public class SoulOfLight : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036A0 RID: 13984 RVA: 0x005E41EB File Offset: 0x005E23EB
			public bool CanDrop(DropAttemptInfo info)
			{
				return Conditions.SoulOfWhateverConditionCanDrop(info) && info.player.ZoneHallow;
			}

			// Token: 0x060036A1 RID: 13985 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036A2 RID: 13986 RVA: 0x005E4202 File Offset: 0x005E2402
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.SoulOfLight");
			}
		}

		// Token: 0x0200069B RID: 1691
		public class NotFromStatue : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036A4 RID: 13988 RVA: 0x005E420E File Offset: 0x005E240E
			public bool CanDrop(DropAttemptInfo info)
			{
				return !info.npc.SpawnedFromStatue;
			}

			// Token: 0x060036A5 RID: 13989 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036A6 RID: 13990 RVA: 0x005E421E File Offset: 0x005E241E
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NotFromStatue");
			}
		}

		// Token: 0x0200069C RID: 1692
		public class HalloweenGoodieBagDrop : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036A8 RID: 13992 RVA: 0x005E422C File Offset: 0x005E242C
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.halloween && info.npc.lifeMax > 1 && info.npc.damage > 0 && !info.npc.friendly && info.npc.type != 121 && info.npc.type != 23 && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060036A9 RID: 13993 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036AA RID: 13994 RVA: 0x005E42A4 File Offset: 0x005E24A4
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.HalloweenGoodieBagDrop");
			}
		}

		// Token: 0x0200069D RID: 1693
		public class XmasPresentDrop : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036AC RID: 13996 RVA: 0x005E42B0 File Offset: 0x005E24B0
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.xMas && info.npc.lifeMax > 1 && info.npc.damage > 0 && !info.npc.friendly && info.npc.type != 121 && info.npc.type != 23 && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060036AD RID: 13997 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036AE RID: 13998 RVA: 0x005E4328 File Offset: 0x005E2528
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.XmasPresentDrop");
			}
		}

		// Token: 0x0200069E RID: 1694
		public class LivingFlames : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036B0 RID: 14000 RVA: 0x005E4334 File Offset: 0x005E2534
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.lifeMax > 5 && info.npc.value > 0f && !info.npc.friendly && Main.hardMode && info.npc.position.Y / 16f > (float)Main.UnderworldLayer && !info.IsInSimulation;
			}

			// Token: 0x060036B1 RID: 14001 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036B2 RID: 14002 RVA: 0x005E439E File Offset: 0x005E259E
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.LivingFlames");
			}
		}

		// Token: 0x0200069F RID: 1695
		public class NamedNPC : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036B4 RID: 14004 RVA: 0x005E43AA File Offset: 0x005E25AA
			public NamedNPC(string neededName)
			{
				this.neededName = neededName;
			}

			// Token: 0x060036B5 RID: 14005 RVA: 0x005E43B9 File Offset: 0x005E25B9
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.HasGivenName && info.npc.GivenName == Language.GetTextValue(this.neededName);
			}

			// Token: 0x060036B6 RID: 14006 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036B7 RID: 14007 RVA: 0x005E43E5 File Offset: 0x005E25E5
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.NamedNPC");
			}

			// Token: 0x04006591 RID: 26001
			public string neededName;
		}

		// Token: 0x020006A0 RID: 1696
		public class HallowKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036B8 RID: 14008 RVA: 0x005E43F4 File Offset: 0x005E25F4
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneHallow;
			}

			// Token: 0x060036B9 RID: 14009 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036BA RID: 14010 RVA: 0x005E4442 File Offset: 0x005E2642
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.HallowKeyCondition");
			}
		}

		// Token: 0x020006A1 RID: 1697
		public class JungleKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036BC RID: 14012 RVA: 0x005E4450 File Offset: 0x005E2650
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneJungle;
			}

			// Token: 0x060036BD RID: 14013 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036BE RID: 14014 RVA: 0x005E449E File Offset: 0x005E269E
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.JungleKeyCondition");
			}
		}

		// Token: 0x020006A2 RID: 1698
		public class CorruptKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036C0 RID: 14016 RVA: 0x005E44AC File Offset: 0x005E26AC
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneCorrupt;
			}

			// Token: 0x060036C1 RID: 14017 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036C2 RID: 14018 RVA: 0x005E44FA File Offset: 0x005E26FA
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.CorruptKeyCondition");
			}
		}

		// Token: 0x020006A3 RID: 1699
		public class CrimsonKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036C4 RID: 14020 RVA: 0x005E4508 File Offset: 0x005E2708
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneCrimson;
			}

			// Token: 0x060036C5 RID: 14021 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036C6 RID: 14022 RVA: 0x005E4556 File Offset: 0x005E2756
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.CrimsonKeyCondition");
			}
		}

		// Token: 0x020006A4 RID: 1700
		public class FrozenKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036C8 RID: 14024 RVA: 0x005E4564 File Offset: 0x005E2764
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneSnow;
			}

			// Token: 0x060036C9 RID: 14025 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036CA RID: 14026 RVA: 0x005E45B2 File Offset: 0x005E27B2
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.FrozenKeyCondition");
			}
		}

		// Token: 0x020006A5 RID: 1701
		public class DesertKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036CC RID: 14028 RVA: 0x005E45C0 File Offset: 0x005E27C0
			public bool CanDrop(DropAttemptInfo info)
			{
				return info.npc.value > 0f && !NPCID.Sets.DontDropDungeonKeysOrSouls[info.npc.type] && Main.hardMode && !info.IsInSimulation && info.player.ZoneDesert && !info.player.ZoneBeach;
			}

			// Token: 0x060036CD RID: 14029 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036CE RID: 14030 RVA: 0x005E461E File Offset: 0x005E281E
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.DesertKeyCondition");
			}
		}

		// Token: 0x020006A6 RID: 1702
		public class BeatAnyMechBoss : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036D0 RID: 14032 RVA: 0x005E462A File Offset: 0x005E282A
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedMechBossAny;
			}

			// Token: 0x060036D1 RID: 14033 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036D2 RID: 14034 RVA: 0x005E4631 File Offset: 0x005E2831
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.BeatAnyMechBoss");
			}
		}

		// Token: 0x020006A7 RID: 1703
		public class YoyoCascade : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036D4 RID: 14036 RVA: 0x005E4640 File Offset: 0x005E2840
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.hardMode && info.npc.HasPlayerTarget && info.npc.lifeMax > 5 && !info.npc.friendly && info.npc.value > 0f && info.npc.position.Y / 16f > (float)(Main.maxTilesY - 350) && NPC.downedBoss3 && !info.IsInSimulation;
			}

			// Token: 0x060036D5 RID: 14037 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036D6 RID: 14038 RVA: 0x005E46C4 File Offset: 0x005E28C4
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyoCascade");
			}
		}

		// Token: 0x020006A8 RID: 1704
		public class YoyosAmarok : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036D8 RID: 14040 RVA: 0x005E46D0 File Offset: 0x005E28D0
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && info.npc.HasPlayerTarget && info.player.ZoneSnow && info.npc.lifeMax > 5 && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060036D9 RID: 14041 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036DA RID: 14042 RVA: 0x005E4736 File Offset: 0x005E2936
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosAmarok");
			}
		}

		// Token: 0x020006A9 RID: 1705
		public class YoyosYelets : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036DC RID: 14044 RVA: 0x005E4744 File Offset: 0x005E2944
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && info.player.ZoneJungle && NPC.downedMechBossAny && info.npc.lifeMax > 5 && info.npc.HasPlayerTarget && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060036DD RID: 14045 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036DE RID: 14046 RVA: 0x005E47B1 File Offset: 0x005E29B1
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosYelets");
			}
		}

		// Token: 0x020006AA RID: 1706
		public class YoyosKraken : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036E0 RID: 14048 RVA: 0x005E47C0 File Offset: 0x005E29C0
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && info.player.ZoneDungeon && NPC.downedPlantBoss && info.npc.lifeMax > 5 && info.npc.HasPlayerTarget && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060036E1 RID: 14049 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036E2 RID: 14050 RVA: 0x005E482D File Offset: 0x005E2A2D
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosKraken");
			}
		}

		// Token: 0x020006AB RID: 1707
		public class YoyosHelFire : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036E4 RID: 14052 RVA: 0x005E483C File Offset: 0x005E2A3C
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.hardMode && !info.player.ZoneDungeon && (double)(info.npc.position.Y / 16f) > (Main.rockLayer + (double)(Main.maxTilesY * 2)) / 3.0 && info.npc.lifeMax > 5 && info.npc.HasPlayerTarget && !info.npc.friendly && info.npc.value > 0f && !info.IsInSimulation;
			}

			// Token: 0x060036E5 RID: 14053 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036E6 RID: 14054 RVA: 0x005E48D6 File Offset: 0x005E2AD6
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.YoyosHelFire");
			}
		}

		// Token: 0x020006AC RID: 1708
		public class WindyEnoughForKiteDrops : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036E8 RID: 14056 RVA: 0x005E48E2 File Offset: 0x005E2AE2
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.WindyEnoughForKiteDrops;
			}

			// Token: 0x060036E9 RID: 14057 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CanShowItemDropInUI()
			{
				return true;
			}

			// Token: 0x060036EA RID: 14058 RVA: 0x005E48E9 File Offset: 0x005E2AE9
			public string GetConditionDescription()
			{
				return Language.GetTextValue("Bestiary_ItemDropConditions.IsItAHappyWindyDay");
			}
		}

		// Token: 0x020006AD RID: 1709
		public class Easymode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036EC RID: 14060 RVA: 0x005E48F5 File Offset: 0x005E2AF5
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.hardMode;
			}

			// Token: 0x060036ED RID: 14061 RVA: 0x005E48F5 File Offset: 0x005E2AF5
			public bool CanShowItemDropInUI()
			{
				return !Main.hardMode;
			}

			// Token: 0x060036EE RID: 14062 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006AE RID: 1710
		public class RemixSeed : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036F0 RID: 14064 RVA: 0x005E48FF File Offset: 0x005E2AFF
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.remixWorld;
			}

			// Token: 0x060036F1 RID: 14065 RVA: 0x005E48FF File Offset: 0x005E2AFF
			public bool CanShowItemDropInUI()
			{
				return Main.remixWorld;
			}

			// Token: 0x060036F2 RID: 14066 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006AF RID: 1711
		public class NotRemixSeed : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036F4 RID: 14068 RVA: 0x005E4906 File Offset: 0x005E2B06
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.remixWorld;
			}

			// Token: 0x060036F5 RID: 14069 RVA: 0x005E4906 File Offset: 0x005E2B06
			public bool CanShowItemDropInUI()
			{
				return !Main.remixWorld;
			}

			// Token: 0x060036F6 RID: 14070 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B0 RID: 1712
		public class RemixSeedEasymode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036F8 RID: 14072 RVA: 0x005E4910 File Offset: 0x005E2B10
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x060036F9 RID: 14073 RVA: 0x005E4910 File Offset: 0x005E2B10
			public bool CanShowItemDropInUI()
			{
				return Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x060036FA RID: 14074 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B1 RID: 1713
		public class RemixSeedHardmode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x060036FC RID: 14076 RVA: 0x005E4923 File Offset: 0x005E2B23
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.remixWorld && Main.hardMode;
			}

			// Token: 0x060036FD RID: 14077 RVA: 0x005E4923 File Offset: 0x005E2B23
			public bool CanShowItemDropInUI()
			{
				return Main.remixWorld && Main.hardMode;
			}

			// Token: 0x060036FE RID: 14078 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B2 RID: 1714
		public class NotRemixSeedEasymode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003700 RID: 14080 RVA: 0x005E4933 File Offset: 0x005E2B33
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x06003701 RID: 14081 RVA: 0x005E4933 File Offset: 0x005E2B33
			public bool CanShowItemDropInUI()
			{
				return !Main.remixWorld && !Main.hardMode;
			}

			// Token: 0x06003702 RID: 14082 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B3 RID: 1715
		public class NotRemixSeedHardmode : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003704 RID: 14084 RVA: 0x005E4946 File Offset: 0x005E2B46
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.remixWorld && Main.hardMode;
			}

			// Token: 0x06003705 RID: 14085 RVA: 0x005E4946 File Offset: 0x005E2B46
			public bool CanShowItemDropInUI()
			{
				return !Main.remixWorld && Main.hardMode;
			}

			// Token: 0x06003706 RID: 14086 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B4 RID: 1716
		public class EyeOfCthulhuDefeatedAndNoAltarsInWorld : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003708 RID: 14088 RVA: 0x005E4956 File Offset: 0x005E2B56
			public bool CanDrop(DropAttemptInfo info)
			{
				return NPC.downedBoss1 && WorldGen.Skyblock.noAltars;
			}

			// Token: 0x06003709 RID: 14089 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool CanShowItemDropInUI()
			{
				return false;
			}

			// Token: 0x0600370A RID: 14090 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B5 RID: 1717
		public class TenthAnniversaryIsUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600370C RID: 14092 RVA: 0x005E4966 File Offset: 0x005E2B66
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.tenthAnniversaryWorld;
			}

			// Token: 0x0600370D RID: 14093 RVA: 0x005E4966 File Offset: 0x005E2B66
			public bool CanShowItemDropInUI()
			{
				return Main.tenthAnniversaryWorld;
			}

			// Token: 0x0600370E RID: 14094 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B6 RID: 1718
		public class TenthAnniversaryIsNotUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003710 RID: 14096 RVA: 0x005E496D File Offset: 0x005E2B6D
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.tenthAnniversaryWorld;
			}

			// Token: 0x06003711 RID: 14097 RVA: 0x005E496D File Offset: 0x005E2B6D
			public bool CanShowItemDropInUI()
			{
				return !Main.tenthAnniversaryWorld;
			}

			// Token: 0x06003712 RID: 14098 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B7 RID: 1719
		public class DontStarveIsUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003714 RID: 14100 RVA: 0x005E4977 File Offset: 0x005E2B77
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.dontStarveWorld;
			}

			// Token: 0x06003715 RID: 14101 RVA: 0x005E4977 File Offset: 0x005E2B77
			public bool CanShowItemDropInUI()
			{
				return Main.dontStarveWorld;
			}

			// Token: 0x06003716 RID: 14102 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B8 RID: 1720
		public class DontStarveIsNotUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003718 RID: 14104 RVA: 0x005E497E File Offset: 0x005E2B7E
			public bool CanDrop(DropAttemptInfo info)
			{
				return !Main.dontStarveWorld;
			}

			// Token: 0x06003719 RID: 14105 RVA: 0x005E497E File Offset: 0x005E2B7E
			public bool CanShowItemDropInUI()
			{
				return !Main.dontStarveWorld;
			}

			// Token: 0x0600371A RID: 14106 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006B9 RID: 1721
		public class SkyblockIsUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x0600371C RID: 14108 RVA: 0x005E4988 File Offset: 0x005E2B88
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x0600371D RID: 14109 RVA: 0x005E4988 File Offset: 0x005E2B88
			public bool CanShowItemDropInUI()
			{
				return WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x0600371E RID: 14110 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006BA RID: 1722
		public class SkyblockIsNotUp : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003720 RID: 14112 RVA: 0x005E498F File Offset: 0x005E2B8F
			public bool CanDrop(DropAttemptInfo info)
			{
				return !WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x06003721 RID: 14113 RVA: 0x005E498F File Offset: 0x005E2B8F
			public bool CanShowItemDropInUI()
			{
				return !WorldGen.Skyblock.lowTiles;
			}

			// Token: 0x06003722 RID: 14114 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}

		// Token: 0x020006BB RID: 1723
		public class SkyblockIsUpNoSickle : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			// Token: 0x06003724 RID: 14116 RVA: 0x005E4999 File Offset: 0x005E2B99
			public bool CanDrop(DropAttemptInfo info)
			{
				return WorldGen.Skyblock.lowTiles && !info.player.HasItemInInventoryOrOpenVoidBag(1786);
			}

			// Token: 0x06003725 RID: 14117 RVA: 0x001EA4A7 File Offset: 0x001E86A7
			public bool CanShowItemDropInUI()
			{
				return false;
			}

			// Token: 0x06003726 RID: 14118 RVA: 0x0007EC93 File Offset: 0x0007CE93
			public string GetConditionDescription()
			{
				return null;
			}
		}
	}
}
