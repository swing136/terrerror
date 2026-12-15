using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000135 RID: 309
	internal class TimeSpanReader : ContentTypeReader<TimeSpan>
	{
		// Token: 0x06001785 RID: 6021 RVA: 0x0003B4B3 File Offset: 0x000396B3
		internal TimeSpanReader()
		{
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0003B4BB File Offset: 0x000396BB
		protected internal override TimeSpan Read(ContentReader input, TimeSpan existingInstance)
		{
			return new TimeSpan(input.ReadInt64());
		}
	}
}
