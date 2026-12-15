using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x0200064D RID: 1613
	public class LuckyCoinConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x06003557 RID: 13655 RVA: 0x005E1CB6 File Offset: 0x005DFEB6
		public LuckyCoinConditionSetter(int timesToRunMultiplier)
		{
			this._timesToRun = timesToRunMultiplier;
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x005E1CC8 File Offset: 0x005DFEC8
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			int netID = info.npcVictim.netID;
			if (netID != 216 && netID != 491)
			{
				return 0;
			}
			return this._timesToRun;
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Setup(SimulatorInfo info)
		{
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void TearDown(SimulatorInfo info)
		{
		}

		// Token: 0x04006539 RID: 25913
		private int _timesToRun;
	}
}
