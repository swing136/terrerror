using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE3 RID: 2787
	public struct LineSegment
	{
		// Token: 0x0600505A RID: 20570 RVA: 0x006D9136 File Offset: 0x006D7336
		public LineSegment(Vector2 start, Vector2 end)
		{
			this.Start = start;
			this.End = end;
		}

		// Token: 0x040077A1 RID: 30625
		public Vector2 Start;

		// Token: 0x040077A2 RID: 30626
		public Vector2 End;
	}
}
