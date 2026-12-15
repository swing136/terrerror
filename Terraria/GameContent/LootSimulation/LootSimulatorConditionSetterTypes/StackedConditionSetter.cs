using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x0200064B RID: 1611
	public class StackedConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x0600354F RID: 13647 RVA: 0x005E1B61 File Offset: 0x005DFD61
		public StackedConditionSetter(params ISimulationConditionSetter[] setters)
		{
			this._setters = setters;
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x005E1B70 File Offset: 0x005DFD70
		public void Setup(SimulatorInfo info)
		{
			for (int i = 0; i < this._setters.Length; i++)
			{
				this._setters[i].Setup(info);
			}
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x005E1BA0 File Offset: 0x005DFDA0
		public void TearDown(SimulatorInfo info)
		{
			for (int i = 0; i < this._setters.Length; i++)
			{
				this._setters[i].TearDown(info);
			}
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x0003AE5D File Offset: 0x0003905D
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			return 1;
		}

		// Token: 0x04006537 RID: 25911
		private ISimulationConditionSetter[] _setters;
	}
}
