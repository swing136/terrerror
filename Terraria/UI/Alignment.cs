using System;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x0200022F RID: 559
	public struct Alignment
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x00532D1A File Offset: 0x00530F1A
		public Vector2 OffsetMultiplier
		{
			get
			{
				return new Vector2(this.HorizontalOffsetMultiplier, this.VerticalOffsetMultiplier);
			}
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x00532D2D File Offset: 0x00530F2D
		private Alignment(float horizontal, float vertical)
		{
			this.HorizontalOffsetMultiplier = horizontal;
			this.VerticalOffsetMultiplier = vertical;
		}

		// Token: 0x040019C7 RID: 6599
		public static readonly Alignment TopLeft = new Alignment(0f, 0f);

		// Token: 0x040019C8 RID: 6600
		public static readonly Alignment Top = new Alignment(0.5f, 0f);

		// Token: 0x040019C9 RID: 6601
		public static readonly Alignment TopRight = new Alignment(1f, 0f);

		// Token: 0x040019CA RID: 6602
		public static readonly Alignment Left = new Alignment(0f, 0.5f);

		// Token: 0x040019CB RID: 6603
		public static readonly Alignment Center = new Alignment(0.5f, 0.5f);

		// Token: 0x040019CC RID: 6604
		public static readonly Alignment Right = new Alignment(1f, 0.5f);

		// Token: 0x040019CD RID: 6605
		public static readonly Alignment BottomLeft = new Alignment(0f, 1f);

		// Token: 0x040019CE RID: 6606
		public static readonly Alignment Bottom = new Alignment(0.5f, 1f);

		// Token: 0x040019CF RID: 6607
		public static readonly Alignment BottomRight = new Alignment(1f, 1f);

		// Token: 0x040019D0 RID: 6608
		public readonly float VerticalOffsetMultiplier;

		// Token: 0x040019D1 RID: 6609
		public readonly float HorizontalOffsetMultiplier;
	}
}
