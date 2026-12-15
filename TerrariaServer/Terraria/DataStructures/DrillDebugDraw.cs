using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE1 RID: 2785
	public struct DrillDebugDraw
	{
		// Token: 0x06005050 RID: 20560 RVA: 0x006D73FA File Offset: 0x006D55FA
		public DrillDebugDraw(Vector2 p, Color c)
		{
			this.point = p;
			this.color = c;
		}

		// Token: 0x04007798 RID: 30616
		public Vector2 point;

		// Token: 0x04007799 RID: 30617
		public Color color;
	}
}
