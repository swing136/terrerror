using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Capture
{
	// Token: 0x0200047D RID: 1149
	public class CaptureSettings
	{
		// Token: 0x06002C61 RID: 11361 RVA: 0x0059D078 File Offset: 0x0059B278
		public CaptureSettings()
		{
			DateTime dateTime = DateTime.Now.ToLocalTime();
			this.OutputName = string.Concat(new string[]
			{
				"Capture ",
				dateTime.Year.ToString("D4"),
				"-",
				dateTime.Month.ToString("D2"),
				"-",
				dateTime.Day.ToString("D2"),
				" ",
				dateTime.Hour.ToString("D2"),
				"_",
				dateTime.Minute.ToString("D2"),
				"_",
				dateTime.Second.ToString("D2")
			});
		}

		// Token: 0x04005CFE RID: 23806
		public Rectangle Area;

		// Token: 0x04005CFF RID: 23807
		public bool UseScaling = true;

		// Token: 0x04005D00 RID: 23808
		public string OutputName;

		// Token: 0x04005D01 RID: 23809
		public bool CaptureEntities = true;

		// Token: 0x04005D02 RID: 23810
		public CaptureBiome Biome = CaptureBiome.DefaultPurity;

		// Token: 0x04005D03 RID: 23811
		public bool CaptureMech;

		// Token: 0x04005D04 RID: 23812
		public bool CaptureBackground;

		// Token: 0x04005D05 RID: 23813
		public bool CameraSpaceEffects;
	}
}
