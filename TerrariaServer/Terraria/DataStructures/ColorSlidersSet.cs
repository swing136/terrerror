using System;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADA RID: 2778
	public class ColorSlidersSet
	{
		// Token: 0x0600502E RID: 20526 RVA: 0x006D6724 File Offset: 0x006D4924
		public void SetHSL(Color color)
		{
			Vector3 vector = Main.rgbToHsl(color);
			this.Hue = vector.X;
			this.Saturation = vector.Y;
			this.Luminance = vector.Z;
		}

		// Token: 0x0600502F RID: 20527 RVA: 0x006D675C File Offset: 0x006D495C
		public void SetHSL(Vector3 vector)
		{
			this.Hue = vector.X;
			this.Saturation = vector.Y;
			this.Luminance = vector.Z;
		}

		// Token: 0x06005030 RID: 20528 RVA: 0x006D6784 File Offset: 0x006D4984
		public Color GetColor()
		{
			Color result = Main.hslToRgb(this.Hue, this.Saturation, this.Luminance, byte.MaxValue);
			result.A = (byte)(this.Alpha * 255f);
			return result;
		}

		// Token: 0x06005031 RID: 20529 RVA: 0x006D67C3 File Offset: 0x006D49C3
		public Vector3 GetHSLVector()
		{
			return new Vector3(this.Hue, this.Saturation, this.Luminance);
		}

		// Token: 0x06005032 RID: 20530 RVA: 0x006D67DC File Offset: 0x006D49DC
		public void ApplyToMainLegacyBars()
		{
			Main.hBar = this.Hue;
			Main.sBar = this.Saturation;
			Main.lBar = this.Luminance;
			Main.aBar = this.Alpha;
		}

		// Token: 0x04007772 RID: 30578
		public float Hue;

		// Token: 0x04007773 RID: 30579
		public float Saturation;

		// Token: 0x04007774 RID: 30580
		public float Luminance;

		// Token: 0x04007775 RID: 30581
		public float Alpha = 1f;
	}
}
