using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADB RID: 2779
	public class ColorSlidersSet
	{
		// Token: 0x06005037 RID: 20535 RVA: 0x006D8450 File Offset: 0x006D6650
		public void SetHSL(Color color)
		{
			Vector3 vector = Main.rgbToHsl(color);
			this.Hue = vector.X;
			this.Saturation = vector.Y;
			this.Luminance = vector.Z;
		}

		// Token: 0x06005038 RID: 20536 RVA: 0x006D8488 File Offset: 0x006D6688
		public void SetHSL(Vector3 vector)
		{
			this.Hue = vector.X;
			this.Saturation = vector.Y;
			this.Luminance = vector.Z;
		}

		// Token: 0x06005039 RID: 20537 RVA: 0x006D84B0 File Offset: 0x006D66B0
		public Color GetColor()
		{
			Color result = Main.hslToRgb(this.Hue, this.Saturation, this.Luminance, byte.MaxValue);
			result.A = (byte)(this.Alpha * 255f);
			return result;
		}

		// Token: 0x0600503A RID: 20538 RVA: 0x006D84EF File Offset: 0x006D66EF
		public Vector3 GetHSLVector()
		{
			return new Vector3(this.Hue, this.Saturation, this.Luminance);
		}

		// Token: 0x0600503B RID: 20539 RVA: 0x006D8508 File Offset: 0x006D6708
		public void ApplyToMainLegacyBars()
		{
			Main.hBar = this.Hue;
			Main.sBar = this.Saturation;
			Main.lBar = this.Luminance;
			Main.aBar = this.Alpha;
		}

		// Token: 0x04007779 RID: 30585
		public float Hue;

		// Token: 0x0400777A RID: 30586
		public float Saturation;

		// Token: 0x0400777B RID: 30587
		public float Luminance;

		// Token: 0x0400777C RID: 30588
		public float Alpha = 1f;
	}
}
