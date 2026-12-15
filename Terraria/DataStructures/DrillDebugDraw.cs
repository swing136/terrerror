using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE2 RID: 2786
	public struct DrillDebugDraw
	{
		// Token: 0x06005059 RID: 20569 RVA: 0x006D9126 File Offset: 0x006D7326
		public DrillDebugDraw(Vector2 p, Color c)
		{
			this.point = p;
			this.color = c;
		}

		// Token: 0x0400779F RID: 30623
		public Vector2 point;

		// Token: 0x040077A0 RID: 30624
		public Color color;
	}
}
