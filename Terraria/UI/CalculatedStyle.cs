using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000230 RID: 560
	public struct CalculatedStyle
	{
		// Token: 0x06001FC7 RID: 8135 RVA: 0x00532E01 File Offset: 0x00531001
		public CalculatedStyle(float x, float y, float width, float height)
		{
			this.X = x;
			this.Y = y;
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x00532E20 File Offset: 0x00531020
		public Rectangle ToRectangle()
		{
			return new Rectangle((int)this.X, (int)this.Y, (int)this.Width, (int)this.Height);
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x00532E43 File Offset: 0x00531043
		public Vector2 Position()
		{
			return new Vector2(this.X, this.Y);
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x00532E56 File Offset: 0x00531056
		public Vector2 Center()
		{
			return new Vector2(this.X + this.Width * 0.5f, this.Y + this.Height * 0.5f);
		}

		// Token: 0x040019D2 RID: 6610
		public float X;

		// Token: 0x040019D3 RID: 6611
		public float Y;

		// Token: 0x040019D4 RID: 6612
		public float Width;

		// Token: 0x040019D5 RID: 6613
		public float Height;
	}
}
