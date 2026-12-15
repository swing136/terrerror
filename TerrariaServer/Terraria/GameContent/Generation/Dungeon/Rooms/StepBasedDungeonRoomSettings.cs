using System;
using ReLogic.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000896 RID: 2198
	public abstract class StepBasedDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x060044B5 RID: 17589 RVA: 0x00656DA0 File Offset: 0x00654FA0
		public override int GetBoundingRadius()
		{
			return (int)((double)this.OverrideStrength * 0.8 + 5.0 + (double)this.OverrideSteps * 0.5 * 1.4);
		}

		// Token: 0x04007022 RID: 28706
		public int OverrideStrength;

		// Token: 0x04007023 RID: 28707
		public int OverrideSteps;

		// Token: 0x04007024 RID: 28708
		public Vector2D OverrideStartPosition;

		// Token: 0x04007025 RID: 28709
		public Vector2D OverrideEndPosition;

		// Token: 0x04007026 RID: 28710
		public Vector2D OverrideVelocity;

		// Token: 0x04007027 RID: 28711
		public double OverrideInteriorToExteriorRatio;
	}
}
