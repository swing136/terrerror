using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x02000797 RID: 1943
	public class LuckyCoinConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x06003FCD RID: 16333 RVA: 0x0063613E File Offset: 0x0063433E
		public LuckyCoinConditionSetter(int timesToRunMultiplier)
		{
			this._timesToRun = timesToRunMultiplier;
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x00636150 File Offset: 0x00634350
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			int netID = info.npcVictim.netID;
			if (netID != 216 && netID != 491)
			{
				return 0;
			}
			return this._timesToRun;
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Setup(SimulatorInfo info)
		{
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x0001997E File Offset: 0x00017B7E
		public void TearDown(SimulatorInfo info)
		{
		}

		// Token: 0x04006D1F RID: 27935
		private int _timesToRun;
	}
}
