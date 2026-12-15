using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x02000795 RID: 1941
	public class StackedConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x06003FC5 RID: 16325 RVA: 0x00635FE9 File Offset: 0x006341E9
		public StackedConditionSetter(params ISimulationConditionSetter[] setters)
		{
			this._setters = setters;
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x00635FF8 File Offset: 0x006341F8
		public void Setup(SimulatorInfo info)
		{
			for (int i = 0; i < this._setters.Length; i++)
			{
				this._setters[i].Setup(info);
			}
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x00636028 File Offset: 0x00634228
		public void TearDown(SimulatorInfo info)
		{
			for (int i = 0; i < this._setters.Length; i++)
			{
				this._setters[i].TearDown(info);
			}
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x0012871C File Offset: 0x0012691C
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			return 1;
		}

		// Token: 0x04006D1D RID: 27933
		private ISimulationConditionSetter[] _setters;
	}
}
