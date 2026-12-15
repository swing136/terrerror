using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x020001D4 RID: 468
	public struct Alignment
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x00509266 File Offset: 0x00507466
		public Vector2 OffsetMultiplier
		{
			get
			{
				return new Vector2(this.HorizontalOffsetMultiplier, this.VerticalOffsetMultiplier);
			}
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00509279 File Offset: 0x00507479
		private Alignment(float horizontal, float vertical)
		{
			this.HorizontalOffsetMultiplier = horizontal;
			this.VerticalOffsetMultiplier = vertical;
		}

		// Token: 0x0400172D RID: 5933
		public static readonly Alignment TopLeft = new Alignment(0f, 0f);

		// Token: 0x0400172E RID: 5934
		public static readonly Alignment Top = new Alignment(0.5f, 0f);

		// Token: 0x0400172F RID: 5935
		public static readonly Alignment TopRight = new Alignment(1f, 0f);

		// Token: 0x04001730 RID: 5936
		public static readonly Alignment Left = new Alignment(0f, 0.5f);

		// Token: 0x04001731 RID: 5937
		public static readonly Alignment Center = new Alignment(0.5f, 0.5f);

		// Token: 0x04001732 RID: 5938
		public static readonly Alignment Right = new Alignment(1f, 0.5f);

		// Token: 0x04001733 RID: 5939
		public static readonly Alignment BottomLeft = new Alignment(0f, 1f);

		// Token: 0x04001734 RID: 5940
		public static readonly Alignment Bottom = new Alignment(0.5f, 1f);

		// Token: 0x04001735 RID: 5941
		public static readonly Alignment BottomRight = new Alignment(1f, 1f);

		// Token: 0x04001736 RID: 5942
		public readonly float VerticalOffsetMultiplier;

		// Token: 0x04001737 RID: 5943
		public readonly float HorizontalOffsetMultiplier;
	}
}
