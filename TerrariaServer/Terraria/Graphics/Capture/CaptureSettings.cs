using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Capture
{
	// Token: 0x02000474 RID: 1140
	public class CaptureSettings
	{
		// Token: 0x06002B51 RID: 11089 RVA: 0x005922C0 File Offset: 0x005904C0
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

		// Token: 0x04005C6F RID: 23663
		public Rectangle Area;

		// Token: 0x04005C70 RID: 23664
		public bool UseScaling = true;

		// Token: 0x04005C71 RID: 23665
		public string OutputName;

		// Token: 0x04005C72 RID: 23666
		public bool CaptureEntities = true;

		// Token: 0x04005C73 RID: 23667
		public CaptureBiome Biome = CaptureBiome.DefaultPurity;

		// Token: 0x04005C74 RID: 23668
		public bool CaptureMech;

		// Token: 0x04005C75 RID: 23669
		public bool CaptureBackground;

		// Token: 0x04005C76 RID: 23670
		public bool CameraSpaceEffects;
	}
}
