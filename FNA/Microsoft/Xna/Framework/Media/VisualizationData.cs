using System;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000054 RID: 84
	public class VisualizationData
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x000206EF File Offset: 0x0001E8EF
		public ReadOnlyCollection<float> Frequencies
		{
			get
			{
				return new ReadOnlyCollection<float>(this.freq);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x000206FC File Offset: 0x0001E8FC
		public ReadOnlyCollection<float> Samples
		{
			get
			{
				return new ReadOnlyCollection<float>(this.samp);
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00020709 File Offset: 0x0001E909
		public VisualizationData()
		{
			this.freq = new float[256];
			this.samp = new float[256];
		}

		// Token: 0x04000607 RID: 1543
		internal const int Size = 256;

		// Token: 0x04000608 RID: 1544
		internal float[] freq;

		// Token: 0x04000609 RID: 1545
		internal float[] samp;
	}
}
