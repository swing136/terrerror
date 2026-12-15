using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200010F RID: 271
	internal class CharReader : ContentTypeReader<char>
	{
		// Token: 0x0600172B RID: 5931 RVA: 0x00039B50 File Offset: 0x00037D50
		internal CharReader()
		{
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00039B58 File Offset: 0x00037D58
		protected internal override char Read(ContentReader input, char existingInstance)
		{
			return input.ReadChar();
		}
	}
}
