using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics
{
	// Token: 0x0200046C RID: 1132
	public struct VertexColors
	{
		// Token: 0x06002BFD RID: 11261 RVA: 0x00598BF6 File Offset: 0x00596DF6
		public VertexColors(Color color)
		{
			this.TopLeftColor = color;
			this.TopRightColor = color;
			this.BottomRightColor = color;
			this.BottomLeftColor = color;
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x00598C14 File Offset: 0x00596E14
		public VertexColors(Color topLeft, Color topRight, Color bottomRight, Color bottomLeft)
		{
			this.TopLeftColor = topLeft;
			this.TopRightColor = topRight;
			this.BottomLeftColor = bottomLeft;
			this.BottomRightColor = bottomRight;
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x00598C33 File Offset: 0x00596E33
		public static implicit operator VertexColors(Color color)
		{
			return new VertexColors(color);
		}

		// Token: 0x04005C92 RID: 23698
		public Color TopLeftColor;

		// Token: 0x04005C93 RID: 23699
		public Color TopRightColor;

		// Token: 0x04005C94 RID: 23700
		public Color BottomLeftColor;

		// Token: 0x04005C95 RID: 23701
		public Color BottomRightColor;
	}
}
