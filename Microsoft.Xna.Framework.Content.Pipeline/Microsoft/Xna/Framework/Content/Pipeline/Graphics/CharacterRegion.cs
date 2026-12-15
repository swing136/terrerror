using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000BB RID: 187
	internal class CharacterRegion
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x00016B54 File Offset: 0x00015F54
		internal CharacterRegion()
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00016B68 File Offset: 0x00015F68
		[SuppressMessage("Microsoft.Performance", "CA1811")]
		internal CharacterRegion(char start, char end)
		{
			if (end < start)
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.CharacterRegionStartGreaterThanEnd, new object[]
				{
					start,
					(int)start,
					end,
					(int)end
				});
				throw new ArgumentException(message);
			}
			this.start = start;
			this.end = end;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00016BD0 File Offset: 0x00015FD0
		[SuppressMessage("Microsoft.Performance", "CA1811")]
		internal char Start
		{
			get
			{
				return this.start;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00016BE4 File Offset: 0x00015FE4
		[SuppressMessage("Microsoft.Performance", "CA1811")]
		internal char End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x04000257 RID: 599
		[ContentSerializer(ElementName = "Start")]
		private char start;

		// Token: 0x04000258 RID: 600
		[ContentSerializer(ElementName = "End")]
		private char end;
	}
}
