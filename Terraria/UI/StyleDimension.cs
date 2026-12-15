using System;

namespace Terraria.UI
{
	// Token: 0x02000279 RID: 633
	public struct StyleDimension
	{
		// Token: 0x06002106 RID: 8454 RVA: 0x0053945C File Offset: 0x0053765C
		public StyleDimension(float pixels, float precent)
		{
			this.Pixels = pixels;
			this.Precent = precent;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x0053945C File Offset: 0x0053765C
		public void Set(float pixels, float precent)
		{
			this.Pixels = pixels;
			this.Precent = precent;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0053946C File Offset: 0x0053766C
		public float GetValue(float containerSize)
		{
			return this.Pixels + this.Precent * containerSize;
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0053947D File Offset: 0x0053767D
		public static StyleDimension FromPixels(float pixels)
		{
			return new StyleDimension(pixels, 0f);
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x0053948A File Offset: 0x0053768A
		public static StyleDimension FromPercent(float percent)
		{
			return new StyleDimension(0f, percent);
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x00539497 File Offset: 0x00537697
		public static StyleDimension FromPixelsAndPercent(float pixels, float percent)
		{
			return new StyleDimension(pixels, percent);
		}

		// Token: 0x04001A78 RID: 6776
		public static StyleDimension Fill = new StyleDimension(0f, 1f);

		// Token: 0x04001A79 RID: 6777
		public static StyleDimension Empty = new StyleDimension(0f, 0f);

		// Token: 0x04001A7A RID: 6778
		public float Pixels;

		// Token: 0x04001A7B RID: 6779
		public float Precent;
	}
}
