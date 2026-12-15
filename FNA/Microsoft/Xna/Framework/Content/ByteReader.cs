using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200010E RID: 270
	internal class ByteReader : ContentTypeReader<byte>
	{
		// Token: 0x06001729 RID: 5929 RVA: 0x00039B40 File Offset: 0x00037D40
		internal ByteReader()
		{
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00039B48 File Offset: 0x00037D48
		protected internal override byte Read(ContentReader input, byte existingInstance)
		{
			return input.ReadByte();
		}
	}
}
