using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Terraria.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000190 RID: 400
	public class WorldGenRange
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x004F7042 File Offset: 0x004F5242
		public int ScaledMinimum
		{
			get
			{
				return this.ScaleValue(this.Minimum);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x004F7050 File Offset: 0x004F5250
		public int ScaledMaximum
		{
			get
			{
				return this.ScaleValue(this.Maximum);
			}
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x004F705E File Offset: 0x004F525E
		public WorldGenRange(int minimum, int maximum)
		{
			this.Minimum = minimum;
			this.Maximum = maximum;
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x004F7074 File Offset: 0x004F5274
		public int GetRandom(UnifiedRandom random)
		{
			return random.Next(this.ScaledMinimum, this.ScaledMaximum + 1);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x004F708C File Offset: 0x004F528C
		private int ScaleValue(int value)
		{
			double num = 1.0;
			switch (this.ScaleWith)
			{
			case WorldGenRange.ScalingMode.None:
				num = 1.0;
				break;
			case WorldGenRange.ScalingMode.WorldArea:
				num = (double)(Main.maxTilesX * Main.maxTilesY) / 5040000.0;
				break;
			case WorldGenRange.ScalingMode.WorldWidth:
				num = (double)Main.maxTilesX / 4200.0;
				break;
			}
			return (int)(num * (double)value);
		}

		// Token: 0x0400160D RID: 5645
		public static readonly WorldGenRange Empty = new WorldGenRange(0, 0);

		// Token: 0x0400160E RID: 5646
		[JsonProperty("Min")]
		public readonly int Minimum;

		// Token: 0x0400160F RID: 5647
		[JsonProperty("Max")]
		public readonly int Maximum;

		// Token: 0x04001610 RID: 5648
		[JsonProperty]
		[JsonConverter(typeof(StringEnumConverter))]
		public readonly WorldGenRange.ScalingMode ScaleWith;

		// Token: 0x02000191 RID: 401
		public enum ScalingMode
		{
			// Token: 0x04001612 RID: 5650
			None,
			// Token: 0x04001613 RID: 5651
			WorldArea,
			// Token: 0x04001614 RID: 5652
			WorldWidth
		}
	}
}
