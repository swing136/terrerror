using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Terraria.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001F0 RID: 496
	public class WorldGenRange
	{
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0052B754 File Offset: 0x00529954
		public int ScaledMinimum
		{
			get
			{
				return this.ScaleValue(this.Minimum);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x0052B762 File Offset: 0x00529962
		public int ScaledMaximum
		{
			get
			{
				return this.ScaleValue(this.Maximum);
			}
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x0052B770 File Offset: 0x00529970
		public WorldGenRange(int minimum, int maximum)
		{
			this.Minimum = minimum;
			this.Maximum = maximum;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x0052B786 File Offset: 0x00529986
		public int GetRandom(UnifiedRandom random)
		{
			return random.Next(this.ScaledMinimum, this.ScaledMaximum + 1);
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x0052B79C File Offset: 0x0052999C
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

		// Token: 0x040018E9 RID: 6377
		public static readonly WorldGenRange Empty = new WorldGenRange(0, 0);

		// Token: 0x040018EA RID: 6378
		[JsonProperty("Min")]
		public readonly int Minimum;

		// Token: 0x040018EB RID: 6379
		[JsonProperty("Max")]
		public readonly int Maximum;

		// Token: 0x040018EC RID: 6380
		[JsonProperty]
		[JsonConverter(typeof(StringEnumConverter))]
		public readonly WorldGenRange.ScalingMode ScaleWith;

		// Token: 0x020001F1 RID: 497
		public enum ScalingMode
		{
			// Token: 0x040018EE RID: 6382
			None,
			// Token: 0x040018EF RID: 6383
			WorldArea,
			// Token: 0x040018F0 RID: 6384
			WorldWidth
		}
	}
}
