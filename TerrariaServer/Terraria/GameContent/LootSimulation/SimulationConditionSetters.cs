using System;
using Terraria.GameContent.LootSimulation.LootSimulatorConditionSetterTypes;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x02000792 RID: 1938
	public class SimulationConditionSetters
	{
		// Token: 0x04006D0B RID: 27915
		public static FastConditionSetter HardMode = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.hardMode = true;
		}, delegate(SimulatorInfo info)
		{
			Main.hardMode = false;
		});

		// Token: 0x04006D0C RID: 27916
		public static FastConditionSetter ExpertMode = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.GameMode = 1;
			info.runningExpertMode = true;
		}, delegate(SimulatorInfo info)
		{
			Main.GameMode = 0;
			info.runningExpertMode = false;
		});

		// Token: 0x04006D0D RID: 27917
		public static FastConditionSetter Eclipse = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.eclipse = true;
		}, delegate(SimulatorInfo info)
		{
			Main.eclipse = false;
		});

		// Token: 0x04006D0E RID: 27918
		public static FastConditionSetter BloodMoon = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.bloodMoon = true;
		}, delegate(SimulatorInfo info)
		{
			Main.bloodMoon = false;
		});

		// Token: 0x04006D0F RID: 27919
		public static FastConditionSetter SlainMechBosses = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			NPC.downedMechBoss1 = (NPC.downedMechBoss2 = (NPC.downedMechBoss3 = (NPC.downedMechBossAny = true)));
		}, delegate(SimulatorInfo info)
		{
			NPC.downedMechBoss1 = (NPC.downedMechBoss2 = (NPC.downedMechBoss3 = (NPC.downedMechBossAny = false)));
		});

		// Token: 0x04006D10 RID: 27920
		public static FastConditionSetter SlainPlantera = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			NPC.downedPlantBoss = true;
		}, delegate(SimulatorInfo info)
		{
			NPC.downedPlantBoss = false;
		});

		// Token: 0x04006D11 RID: 27921
		public static StackedConditionSetter ExpertAndHardMode = new StackedConditionSetter(new ISimulationConditionSetter[]
		{
			SimulationConditionSetters.ExpertMode,
			SimulationConditionSetters.HardMode
		});

		// Token: 0x04006D12 RID: 27922
		public static FastConditionSetter WindyWeather = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main._shouldUseWindyDayMusic = true;
		}, delegate(SimulatorInfo info)
		{
			Main._shouldUseWindyDayMusic = false;
		});

		// Token: 0x04006D13 RID: 27923
		public static FastConditionSetter MidDay = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.dayTime = true;
			Main.time = 27000.0;
		}, delegate(SimulatorInfo info)
		{
			info.ReturnToOriginalDaytime();
		});

		// Token: 0x04006D14 RID: 27924
		public static FastConditionSetter MidNight = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.dayTime = false;
			Main.time = 16200.0;
		}, delegate(SimulatorInfo info)
		{
			info.ReturnToOriginalDaytime();
		});

		// Token: 0x04006D15 RID: 27925
		public static FastConditionSetter SlimeRain = new FastConditionSetter(delegate(SimulatorInfo info)
		{
			Main.slimeRain = true;
		}, delegate(SimulatorInfo info)
		{
			Main.slimeRain = false;
		});

		// Token: 0x04006D16 RID: 27926
		public static StackedConditionSetter WindyExpertHardmodeEndgameEclipseMorning = new StackedConditionSetter(new ISimulationConditionSetter[]
		{
			SimulationConditionSetters.WindyWeather,
			SimulationConditionSetters.ExpertMode,
			SimulationConditionSetters.HardMode,
			SimulationConditionSetters.SlainMechBosses,
			SimulationConditionSetters.SlainPlantera,
			SimulationConditionSetters.Eclipse,
			SimulationConditionSetters.MidDay
		});

		// Token: 0x04006D17 RID: 27927
		public static StackedConditionSetter WindyExpertHardmodeEndgameBloodMoonNight = new StackedConditionSetter(new ISimulationConditionSetter[]
		{
			SimulationConditionSetters.WindyWeather,
			SimulationConditionSetters.ExpertMode,
			SimulationConditionSetters.HardMode,
			SimulationConditionSetters.SlainMechBosses,
			SimulationConditionSetters.SlainPlantera,
			SimulationConditionSetters.BloodMoon,
			SimulationConditionSetters.MidNight
		});

		// Token: 0x04006D18 RID: 27928
		public static SlimeStaffConditionSetter SlimeStaffTest = new SlimeStaffConditionSetter(100);

		// Token: 0x04006D19 RID: 27929
		public static LuckyCoinConditionSetter LuckyCoinTest = new LuckyCoinConditionSetter(100);
	}
}
