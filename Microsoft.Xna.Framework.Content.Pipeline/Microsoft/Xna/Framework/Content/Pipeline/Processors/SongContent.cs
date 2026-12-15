using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000115 RID: 277
	public sealed class SongContent
	{
		// Token: 0x060006BC RID: 1724 RVA: 0x000231E4 File Offset: 0x000225E4
		internal SongContent(string filename, int duration)
		{
			this.FileName = filename;
			this.Duration = duration;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00023208 File Offset: 0x00022608
		private SongContent()
		{
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0002321C File Offset: 0x0002261C
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00023230 File Offset: 0x00022630
		[ContentSerializer(ElementName = "FileName")]
		internal string FileName
		{
			get
			{
				return this.filename;
			}
			set
			{
				this.filename = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00023244 File Offset: 0x00022644
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00023258 File Offset: 0x00022658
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

		// Token: 0x04000346 RID: 838
		private string filename;

		// Token: 0x04000347 RID: 839
		private int duration;
	}
}
