using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x02000794 RID: 1940
	public class FastConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x06003FC1 RID: 16321 RVA: 0x00635FA7 File Offset: 0x006341A7
		public FastConditionSetter(Action<SimulatorInfo> setup, Action<SimulatorInfo> tearDown)
		{
			this._setup = setup;
			this._tearDown = tearDown;
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x00635FBD File Offset: 0x006341BD
		public void Setup(SimulatorInfo info)
		{
			if (this._setup != null)
			{
				this._setup(info);
			}
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x00635FD3 File Offset: 0x006341D3
		public void TearDown(SimulatorInfo info)
		{
			if (this._tearDown != null)
			{
				this._tearDown(info);
			}
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x0012871C File Offset: 0x0012691C
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			return 1;
		}

		// Token: 0x04006D1B RID: 27931
		private Action<SimulatorInfo> _setup;

		// Token: 0x04006D1C RID: 27932
		private Action<SimulatorInfo> _tearDown;
	}
}
