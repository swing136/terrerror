using System;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x02000791 RID: 1937
	public interface ISimulationConditionSetter
	{
		// Token: 0x06003FA6 RID: 16294
		int GetTimesToRunMultiplier(SimulatorInfo info);

		// Token: 0x06003FA7 RID: 16295
		void Setup(SimulatorInfo info);

		// Token: 0x06003FA8 RID: 16296
		void TearDown(SimulatorInfo info);
	}
}
