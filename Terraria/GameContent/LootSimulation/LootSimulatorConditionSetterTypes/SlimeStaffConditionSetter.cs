using System;

namespace Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes
{
	// Token: 0x0200064C RID: 1612
	public class SlimeStaffConditionSetter : ISimulationConditionSetter
	{
		// Token: 0x06003553 RID: 13651 RVA: 0x005E1BCE File Offset: 0x005DFDCE
		public SlimeStaffConditionSetter(int timesToRunMultiplier)
		{
			this._timesToRun = timesToRunMultiplier;
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x005E1BE0 File Offset: 0x005DFDE0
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

		// Token: 0x06003555 RID: 13653 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Setup(SimulatorInfo info)
		{
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void TearDown(SimulatorInfo info)
		{
		}

		// Token: 0x04006538 RID: 25912
		private int _timesToRun;
	}
}
