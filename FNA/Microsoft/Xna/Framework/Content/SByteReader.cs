using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200012A RID: 298
	internal class SByteReader : ContentTypeReader<sbyte>
	{
		// Token: 0x0600176B RID: 5995 RVA: 0x0003AC5B File Offset: 0x00038E5B
		internal SByteReader()
		{
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0003AC63 File Offset: 0x00038E63
		protected internal override sbyte Read(ContentReader input, sbyte existingInstance)
		{
			return input.ReadSByte();
		}
	}
}
