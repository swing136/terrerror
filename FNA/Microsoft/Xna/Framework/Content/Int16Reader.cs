using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200011D RID: 285
	internal class Int16Reader : ContentTypeReader<short>
	{
		// Token: 0x0600174A RID: 5962 RVA: 0x0003A2B5 File Offset: 0x000384B5
		internal Int16Reader()
		{
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0003A2BD File Offset: 0x000384BD
		protected internal override short Read(ContentReader input, short existingInstance)
		{
			return input.ReadInt16();
		}
	}
}
