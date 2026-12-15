using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200011E RID: 286
	internal class Int32Reader : ContentTypeReader<int>
	{
		// Token: 0x0600174C RID: 5964 RVA: 0x0003A2C5 File Offset: 0x000384C5
		internal Int32Reader()
		{
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0003A2CD File Offset: 0x000384CD
		protected internal override int Read(ContentReader input, int existingInstance)
		{
			return input.ReadInt32();
		}
	}
}
