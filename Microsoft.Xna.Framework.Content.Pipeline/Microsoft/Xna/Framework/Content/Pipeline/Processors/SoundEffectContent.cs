using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000116 RID: 278
	public sealed class SoundEffectContent
	{
		// Token: 0x060006C2 RID: 1730 RVA: 0x0002326C File Offset: 0x0002266C
		internal SoundEffectContent(ReadOnlyCollection<byte> format, ReadOnlyCollection<byte> data, int loopStart, int loopLength, int duration)
		{
			this.Format = format;
			this.Data = data;
			this.LoopStart = loopStart;
			this.LoopLength = loopLength;
			this.Duration = duration;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000232A4 File Offset: 0x000226A4
		private SoundEffectContent()
		{
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x000232B8 File Offset: 0x000226B8
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x000232CC File Offset: 0x000226CC
		internal ReadOnlyCollection<byte> Format
		{
			get
			{
				return this.format;
			}
			set
			{
				this.format = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x000232E0 File Offset: 0x000226E0
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x000232F4 File Offset: 0x000226F4
		internal ReadOnlyCollection<byte> Data
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00023308 File Offset: 0x00022708
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00023320 File Offset: 0x00022720
		[ContentSerializer(ElementName = "Format", AllowNull = false)]
		private List<byte> FormatSerializationHelper
		{
			get
			{
				return new List<byte>(this.format);
			}
			set
			{
				this.format = new ReadOnlyCollection<byte>(value);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0002333C File Offset: 0x0002273C
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x00023354 File Offset: 0x00022754
		[ContentSerializer(ElementName = "Data", AllowNull = false)]
		private List<byte> DataSerializationHelper
		{
			get
			{
				return new List<byte>(this.data);
			}
			set
			{
				this.data = new ReadOnlyCollection<byte>(value);
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00023370 File Offset: 0x00022770
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x00023384 File Offset: 0x00022784
		[ContentSerializer(ElementName = "LoopStart")]
		internal int LoopStart
		{
			get
			{
				return this.loopStart;
			}
			set
			{
				this.loopStart = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00023398 File Offset: 0x00022798
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x000233AC File Offset: 0x000227AC
		[ContentSerializer(ElementName = "LoopLength")]
		internal int LoopLength
		{
			get
			{
				return this.loopLength;
			}
			set
			{
				this.loopLength = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x000233C0 File Offset: 0x000227C0
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x000233D4 File Offset: 0x000227D4
		[ContentSerializer(ElementName = "Duration")]
		internal int Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x04000348 RID: 840
		private ReadOnlyCollection<byte> format;

		// Token: 0x04000349 RID: 841
		private ReadOnlyCollection<byte> data;

		// Token: 0x0400034A RID: 842
		private int loopStart;

		// Token: 0x0400034B RID: 843
		private int loopLength;

		// Token: 0x0400034C RID: 844
		private int duration;
	}
}
