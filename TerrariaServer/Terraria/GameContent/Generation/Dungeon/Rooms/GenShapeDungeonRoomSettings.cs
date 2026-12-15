using System;
using Terraria.WorldBuilding;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x0200088F RID: 2191
	public class GenShapeDungeonRoomSettings : DungeonRoomSettings
	{
		// Token: 0x0600449F RID: 17567 RVA: 0x00656558 File Offset: 0x00654758
		public override int GetBoundingRadius()
		{
			return this.BoundingRadius;
		}

		// Token: 0x04006FF8 RID: 28664
		public GenShapeType ShapeType;

		// Token: 0x04006FF9 RID: 28665
		public GenShape InnerShape;

		// Token: 0x04006FFA RID: 28666
		public GenShape OuterShape;

		// Token: 0x04006FFB RID: 28667
		public int BoundingRadius;
	}
}
