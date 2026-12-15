using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE2 RID: 2786
	public struct LineSegment
	{
		// Token: 0x06005051 RID: 20561 RVA: 0x006D740A File Offset: 0x006D560A
		public LineSegment(Vector2 start, Vector2 end)
		{
			this.Start = start;
			this.End = end;
		}

		// Token: 0x0400779A RID: 30618
		public Vector2 Start;

		// Token: 0x0400779B RID: 30619
		public Vector2 End;
	}
}
