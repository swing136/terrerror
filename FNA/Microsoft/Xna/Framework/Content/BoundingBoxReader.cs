using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200010B RID: 267
	internal class BoundingBoxReader : ContentTypeReader<BoundingBox>
	{
		// Token: 0x06001723 RID: 5923 RVA: 0x00039AE8 File Offset: 0x00037CE8
		protected internal override BoundingBox Read(ContentReader input, BoundingBox existingInstance)
		{
			return new BoundingBox(input.ReadVector3(), input.ReadVector3());
		}
	}
}
