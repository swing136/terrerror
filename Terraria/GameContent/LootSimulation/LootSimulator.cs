using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ReLogic.OS;
using Terraria.ID;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x02000641 RID: 1601
	public class LootSimulator
	{
		// Token: 0x06003512 RID: 13586 RVA: 0x005E1112 File Offset: 0x005DF312
		public LootSimulator()
		{
			this.FillDesiredTestConditions();
			this.FillItemExclusions();
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x005E1140 File Offset: 0x005DF340
		private void FillItemExclusions()
		{
			List<int> list = new List<int>();
			list.AddRange(from tuple in ItemID.Sets.IsAPickup.Select((bool state, int index) => new
			{
				index,
				state
			})
			where tuple.state
			select tuple.index);
			list.AddRange(from tuple in ItemID.Sets.CommonCoin.Select((bool state, int index) => new
			{
				index,
				state
			})
			where tuple.state
			select tuple.index);
			this._excludedItemIds = list.ToArray();
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x005E1250 File Offset: 0x005DF450
		private void FillDesiredTestConditions()
		{
			this._neededTestConditions.AddRange(new List<ISimulationConditionSetter>
			{
				SimulationConditionSetters.MidDay,
				SimulationConditionSetters.MidNight,
				SimulationConditionSetters.HardMode,
				SimulationConditionSetters.ExpertMode,
				SimulationConditionSetters.ExpertAndHardMode,
				SimulationConditionSetters.WindyExpertHardmodeEndgameBloodMoonNight,
				SimulationConditionSetters.WindyExpertHardmodeEndgameEclipseMorning,
				SimulationConditionSetters.SlimeStaffTest,
				SimulationConditionSetters.LuckyCoinTest
			});
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x005E12D0 File Offset: 0x005DF4D0
		public void Run()
		{
			int timesMultiplier = 10000;
			this.SetCleanSlateWorldConditions();
			string text = "";
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			for (int i = -65; i < (int)NPCID.Count; i++)
			{
				string str;
				if (this.TryGettingLootFor(i, timesMultiplier, out str))
				{
					text = text + str + "\n\n";
				}
			}
			stopwatch.Stop();
			text += string.Format("\nSimulation Took {0} seconds to complete.\n", (float)stopwatch.ElapsedMilliseconds / 1000f);
			Platform.Get<IClipboard>().Value = text;
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x005E1360 File Offset: 0x005DF560
		private void SetCleanSlateWorldConditions()
		{
			Main.dayTime = true;
			Main.time = 27000.0;
			Main.hardMode = false;
			Main.GameMode = 0;
			NPC.downedMechBoss1 = false;
			NPC.downedMechBoss2 = false;
			NPC.downedMechBoss3 = false;
			NPC.downedMechBossAny = false;
			NPC.downedPlantBoss = false;
			Main._shouldUseWindyDayMusic = false;
			Main._shouldUseStormMusic = false;
			Main.eclipse = false;
			Main.bloodMoon = false;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x005E13C4 File Offset: 0x005DF5C4
		private bool TryGettingLootFor(int npcNetId, int timesMultiplier, out string outputText)
		{
			SimulatorInfo simulatorInfo = new SimulatorInfo();
			NPC npc = new NPC();
			npc.SetDefaults(npcNetId, default(NPCSpawnParams));
			simulatorInfo.npcVictim = npc;
			LootSimulationItemCounter lootSimulationItemCounter = new LootSimulationItemCounter();
			simulatorInfo.itemCounter = lootSimulationItemCounter;
			foreach (ISimulationConditionSetter simulationConditionSetter in this._neededTestConditions)
			{
				simulationConditionSetter.Setup(simulatorInfo);
				int num = simulationConditionSetter.GetTimesToRunMultiplier(simulatorInfo) * timesMultiplier;
				for (int i = 0; i < num; i++)
				{
					npc.NPCLoot();
				}
				lootSimulationItemCounter.IncreaseTimesAttempted(num, simulatorInfo.runningExpertMode);
				simulationConditionSetter.TearDown(simulatorInfo);
				this.SetCleanSlateWorldConditions();
			}
			lootSimulationItemCounter.Exclude(this._excludedItemIds.ToArray<int>());
			string text = lootSimulationItemCounter.PrintCollectedItems(false);
			string text2 = lootSimulationItemCounter.PrintCollectedItems(true);
			string name = NPCID.Search.GetName(npcNetId);
			string text3 = string.Format("FindEntryByNPCID(NPCID.{0})", name);
			if (text.Length > 0)
			{
				text3 = string.Format("{0}\n.AddDropsNormalMode({1})", text3, text);
			}
			if (text2.Length > 0)
			{
				text3 = string.Format("{0}\n.AddDropsExpertMode({1})", text3, text2);
			}
			text3 += ";";
			outputText = text3;
			return text.Length > 0 || text2.Length > 0;
		}

		// Token: 0x0400650B RID: 25867
		private List<ISimulationConditionSetter> _neededTestConditions = new List<ISimulationConditionSetter>();

		// Token: 0x0400650C RID: 25868
		private int[] _excludedItemIds = new int[0];
	}
}
