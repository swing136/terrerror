using System;

namespace Terraria.UI
{
	// Token: 0x02000238 RID: 568
	public struct StyleDimension
	{
		// Token: 0x06001E25 RID: 7717 RVA: 0x0051EE48 File Offset: 0x0051D048
		public StyleDimension(float pixels, float precent)
		{
			this.Pixels = pixels;
			this.Precent = precent;
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x0051EE48 File Offset: 0x0051D048
		public void Set(float pixels, float precent)
		{
			this.Pixels = pixels;
			this.Precent = precent;
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x0051EE58 File Offset: 0x0051D058
		public float GetValue(float containerSize)
		{
			return this.Pixels + this.Precent * containerSize;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x0051EE69 File Offset: 0x0051D069
		public static StyleDimension FromPixels(float pixels)
		{
			return new StyleDimension(pixels, 0f);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x0051EE76 File Offset: 0x0051D076
		public static StyleDimension FromPercent(float percent)
		{
			return new StyleDimension(0f, percent);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x0051EE83 File Offset: 0x0051D083
		public static StyleDimension FromPixelsAndPercent(float pixels, float percent)
		{
			return new StyleDimension(pixels, percent);
		}

		// Token: 0x0400188C RID: 6284
		public static StyleDimension Fill = new StyleDimension(0f, 1f);

		// Token: 0x0400188D RID: 6285
		public static StyleDimension Empty = new StyleDimension(0f, 0f);

		// Token: 0x0400188E RID: 6286
		public float Pixels;

		// Token: 0x0400188F RID: 6287
		public float Precent;
	}
}
