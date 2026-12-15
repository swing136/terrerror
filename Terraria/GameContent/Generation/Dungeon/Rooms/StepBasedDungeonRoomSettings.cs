using System;
using ReLogic.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200099D RID: 2461
	public abstract class StepBasedDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004AC0 RID: 19136 RVA: 0x006A577C File Offset: 0x006A397C
		public override int GetBoundingRadius()
		{
			return (int)((double)this.OverrideStrength * 0.8 + 5.0 + (double)this.OverrideSteps * 0.5 * 1.4);
		}

		// Token: 0x04007439 RID: 29753
		public int OverrideStrength;

		// Token: 0x0400743A RID: 29754
		public int OverrideSteps;

		// Token: 0x0400743B RID: 29755
		public Vector2D OverrideStartPosition;

		// Token: 0x0400743C RID: 29756
		public Vector2D OverrideEndPosition;

		// Token: 0x0400743D RID: 29757
		public Vector2D OverrideVelocity;

		// Token: 0x0400743E RID: 29758
		public double OverrideInteriorToExteriorRatio;
	}
}
