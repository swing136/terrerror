using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x020001D7 RID: 471
	public struct CalculatedStyle
	{
		// Token: 0x06001BF6 RID: 7158 RVA: 0x0050A23F File Offset: 0x0050843F
		public CalculatedStyle(float x, float y, float width, float height)
		{
			this.X = x;
			this.Y = y;
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0050A25E File Offset: 0x0050845E
		public Rectangle ToRectangle()
		{
			return new Rectangle((int)this.X, (int)this.Y, (int)this.Width, (int)this.Height);
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0050A281 File Offset: 0x00508481
		public Vector2 Position()
		{
			return new Vector2(this.X, this.Y);
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0050A294 File Offset: 0x00508494
		public Vector2 Center()
		{
			return new Vector2(this.X + this.Width * 0.5f, this.Y + this.Height * 0.5f);
		}

		// Token: 0x04001745 RID: 5957
		public float X;

		// Token: 0x04001746 RID: 5958
		public float Y;

		// Token: 0x04001747 RID: 5959
		public float Width;

		// Token: 0x04001748 RID: 5960
		public float Height;
	}
}
