using System;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000996 RID: 2454
	public class GenShapeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x06004AAA RID: 19114 RVA: 0x006A4F34 File Offset: 0x006A3134
		public override int GetBoundingRadius()
		{
			return this.BoundingRadius;
		}

		// Token: 0x0400740F RID: 29711
		public GenShapeType ShapeType;

		// Token: 0x04007410 RID: 29712
		public GenShape InnerShape;

		// Token: 0x04007411 RID: 29713
		public GenShape OuterShape;

		// Token: 0x04007412 RID: 29714
		public int BoundingRadius;
	}
}
