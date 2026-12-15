using System;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x02000647 RID: 1607
	public interface ISimulationConditionSetter
	{
		// Token: 0x06003530 RID: 13616
		int GetTimesToRunMultiplier(SimulatorInfo info);

		// Token: 0x06003531 RID: 13617
		void Setup(SimulatorInfo info);

		// Token: 0x06003532 RID: 13618
		void TearDown(SimulatorInfo info);
	}
}
