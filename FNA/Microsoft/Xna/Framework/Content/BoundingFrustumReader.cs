using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200010C RID: 268
	internal class BoundingFrustumReader : ContentTypeReader<BoundingFrustum>
	{
		// Token: 0x06001725 RID: 5925 RVA: 0x00039B03 File Offset: 0x00037D03
		internal BoundingFrustumReader()
		{
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00039B0B File Offset: 0x00037D0B
		protected internal override BoundingFrustum Read(ContentReader input, BoundingFrustum existingInstance)
		{
			return new BoundingFrustum(input.ReadMatrix());
		}
	}
}
