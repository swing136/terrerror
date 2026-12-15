using System;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020009B3 RID: 2483
	public abstract class StepBasedDungeonHallSettings : DungeonHallSettings
	{
		// Token: 0x04007482 RID: 29826
		public int OverrideStrength;

		// Token: 0x04007483 RID: 29827
		public int OverrideSteps;

		// Token: 0x04007484 RID: 29828
		public bool ForceHorizontal;

		// Token: 0x04007485 RID: 29829
		public double OverrideInteriorToExteriorRatio;
	}
}
