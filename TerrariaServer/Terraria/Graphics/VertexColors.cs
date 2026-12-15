using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics
{
	// Token: 0x02000459 RID: 1113
	public struct VertexColors
	{
		// Token: 0x06002A83 RID: 10883 RVA: 0x0058C106 File Offset: 0x0058A306
		public VertexColors(Color color)
		{
			this.TopLeftColor = color;
			this.TopRightColor = color;
			this.BottomRightColor = color;
			this.BottomLeftColor = color;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x0058C124 File Offset: 0x0058A324
		public VertexColors(Color topLeft, Color topRight, Color bottomRight, Color bottomLeft)
		{
			this.TopLeftColor = topLeft;
			this.TopRightColor = topRight;
			this.BottomLeftColor = bottomLeft;
			this.BottomRightColor = bottomRight;
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x0058C143 File Offset: 0x0058A343
		public static implicit operator VertexColors(Color color)
		{
			return new VertexColors(color);
		}

		// Token: 0x04005B8D RID: 23437
		public Color TopLeftColor;

		// Token: 0x04005B8E RID: 23438
		public Color TopRightColor;

		// Token: 0x04005B8F RID: 23439
		public Color BottomLeftColor;

		// Token: 0x04005B90 RID: 23440
		public Color BottomRightColor;
	}
}
