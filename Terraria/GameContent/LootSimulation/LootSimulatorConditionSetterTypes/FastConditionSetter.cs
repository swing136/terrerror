using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x0200064A RID: 1610
	public class FastConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x0600354B RID: 13643 RVA: 0x005E1B1F File Offset: 0x005DFD1F
		public FastConditionSetter(Action<SimulatorInfo> setup, Action<SimulatorInfo> tearDown)
		{
			this._setup = setup;
			this._tearDown = tearDown;
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x005E1B35 File Offset: 0x005DFD35
		public void Setup(SimulatorInfo info)
		{
			if (this._setup != null)
			{
				this._setup(info);
			}
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x005E1B4B File Offset: 0x005DFD4B
		public void TearDown(SimulatorInfo info)
		{
			if (this._tearDown != null)
			{
				this._tearDown(info);
			}
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x0003AE5D File Offset: 0x0003905D
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			return 1;
		}

		// Token: 0x04006535 RID: 25909
		private Action<SimulatorInfo> _setup;

		// Token: 0x04006536 RID: 25910
		private Action<SimulatorInfo> _tearDown;
	}
}
