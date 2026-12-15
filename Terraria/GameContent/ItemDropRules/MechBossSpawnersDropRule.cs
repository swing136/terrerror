using System;
using System.Collections.Generic;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x02000666 RID: 1638
	public class MechBossSpawnersDropRule : IItemDropRule
	{
		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x005E2CAD File Offset: 0x005E0EAD
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x005E2CB5 File Offset: 0x005E0EB5
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060035C0 RID: 13760 RVA: 0x005E2CBE File Offset: 0x005E0EBE
		public MechBossSpawnersDropRule()
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060035C1 RID: 13761 RVA: 0x005E2CDC File Offset: 0x005E0EDC
		public bool CanDrop(DropAttemptInfo info)
		{
			return info.npc.value > 0f && Main.hardMode && (!NPC.downedMechBoss1 || !NPC.downedMechBoss2 || !NPC.downedMechBoss3) && !info.IsInSimulation;
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x005E2D18 File Offset: 0x005E0F18
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (!NPC.downedMechBoss1 && info.player.RollLuck(2500) == 0)
			{
				CommonCode.DropItemFromNPC(info.npc, 556, 1, false);
				return new ItemDropAttemptResult
				{
					State = ItemDropAttemptResultState.Success
				};
			}
			if (!NPC.downedMechBoss2 && info.player.RollLuck(2500) == 0)
			{
				CommonCode.DropItemFromNPC(info.npc, 544, 1, false);
				return new ItemDropAttemptResult
				{
					State = ItemDropAttemptResultState.Success
				};
			}
			if (!NPC.downedMechBoss3 && info.player.RollLuck(2500) == 0)
			{
				CommonCode.DropItemFromNPC(info.npc, 557, 1, false);
				return new ItemDropAttemptResult
				{
					State = ItemDropAttemptResultState.Success
				};
			}
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.FailedRandomRoll
			};
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x005E2DF0 File Offset: 0x005E0FF0
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			ratesInfo.AddCondition(this.dummyCondition);
			float num = 0.0004f;
			float dropRate = num * ratesInfo.parentDroprateChance;
			drops.Add(new DropRateInfo(556, 1, 1, dropRate, ratesInfo.conditions));
			drops.Add(new DropRateInfo(544, 1, 1, dropRate, ratesInfo.conditions));
			drops.Add(new DropRateInfo(557, 1, 1, dropRate, ratesInfo.conditions));
			Chains.ReportDroprates(this.ChainedRules, num, drops, ratesInfo);
		}

		// Token: 0x04006567 RID: 25959
		public Conditions.MechanicalBossesDummyCondition dummyCondition = new Conditions.MechanicalBossesDummyCondition();
	}
}
