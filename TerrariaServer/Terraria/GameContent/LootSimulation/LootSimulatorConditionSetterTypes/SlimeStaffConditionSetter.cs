using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x02000796 RID: 1942
	public class SlimeStaffConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x06003FC9 RID: 16329 RVA: 0x00636056 File Offset: 0x00634256
		public SlimeStaffConditionSetter(int timesToRunMultiplier)
		{
			this._timesToRun = timesToRunMultiplier;
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x00636068 File Offset: 0x00634268
		public int GetTimesToRunMultiplier(SimulatorInfo info)
		{
			int netID = info.npcVictim.netID;
			if (netID <= 147)
			{
				if (netID <= 1)
				{
					if (netID - -33 <= 1 || netID - -10 <= 7 || netID == 1)
					{
						goto IL_C3;
					}
				}
				else if (netID <= 138)
				{
					if (netID == 16 || netID == 138)
					{
						goto IL_C3;
					}
				}
				else if (netID == 141 || netID == 147)
				{
					goto IL_C3;
				}
			}
			else if (netID <= 302)
			{
				if (netID <= 187)
				{
					if (netID == 184 || netID == 187)
					{
						goto IL_C3;
					}
				}
				else if (netID == 204 || netID == 302)
				{
					goto IL_C3;
				}
			}
			else if (netID <= 433)
			{
				if (netID - 333 <= 3 || netID == 433)
				{
					goto IL_C3;
				}
			}
			else if (netID == 535 || netID == 537)
			{
				goto IL_C3;
			}
			return 0;
			IL_C3:
			return this._timesToRun;
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Setup(SimulatorInfo info)
		{
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x0001997E File Offset: 0x00017B7E
		public void TearDown(SimulatorInfo info)
		{
		}

		// Token: 0x04006D1E RID: 27934
		private int _timesToRun;
	}
}
