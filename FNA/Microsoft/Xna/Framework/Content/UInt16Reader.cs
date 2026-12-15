using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000136 RID: 310
	internal class UInt16Reader : ContentTypeReader<ushort>
	{
		// Token: 0x06001787 RID: 6023 RVA: 0x0003B4C8 File Offset: 0x000396C8
		internal UInt16Reader()
		{
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0003B4D0 File Offset: 0x000396D0
		protected internal override ushort Read(ContentReader input, ushort existingInstance)
		{
			return input.ReadUInt16();
		}
	}
}
