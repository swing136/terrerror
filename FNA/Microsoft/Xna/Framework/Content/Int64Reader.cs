using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200011F RID: 287
	internal class Int64Reader : ContentTypeReader<long>
	{
		// Token: 0x0600174E RID: 5966 RVA: 0x0003A2D5 File Offset: 0x000384D5
		internal Int64Reader()
		{
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0003A2DD File Offset: 0x000384DD
		protected internal override long Read(ContentReader input, long existingInstance)
		{
			return input.ReadInt64();
		}
	}
}
