using System;

namespace ReLogic.Text
{
	// Token: 0x0200002B RID: 43
	public struct GlyphMetrics
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000048BB File Offset: 0x00002ABB
		public float KernedWidth
		{
			get
			{
				return this.LeftPadding + this.CharacterWidth + this.RightPadding;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000048D1 File Offset: 0x00002AD1
		public float KernedWidthOnNewLine
		{
			get
			{
				return Math.Max(0f, this.LeftPadding) + this.CharacterWidth + this.RightPadding;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000048F1 File Offset: 0x00002AF1
		private GlyphMetrics(float leftPadding, float characterWidth, float rightPadding)
		{
			this.LeftPadding = leftPadding;
			this.CharacterWidth = characterWidth;
			this.RightPadding = rightPadding;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004908 File Offset: 0x00002B08
		public static GlyphMetrics FromKerningData(float leftPadding, float characterWidth, float rightPadding)
		{
			return new GlyphMetrics(leftPadding, characterWidth, rightPadding);
		}

		// Token: 0x04000065 RID: 101
		public readonly float LeftPadding;

		// Token: 0x04000066 RID: 102
		public readonly float CharacterWidth;

		// Token: 0x04000067 RID: 103
		public readonly float RightPadding;
	}
}
