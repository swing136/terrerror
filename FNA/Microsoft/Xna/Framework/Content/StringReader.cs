using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000130 RID: 304
	internal class StringReader : ContentTypeReader<string>
	{
		// Token: 0x0600177B RID: 6011 RVA: 0x0003B0FA File Offset: 0x000392FA
		internal StringReader()
		{
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x0003B102 File Offset: 0x00039302
		protected internal override string Read(ContentReader input, string existingInstance)
		{
			return input.ReadString();
		}
	}
}
