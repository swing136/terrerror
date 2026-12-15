using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x0200010D RID: 269
	internal class BoundingSphereReader : ContentTypeReader<BoundingSphere>
	{
		// Token: 0x06001727 RID: 5927 RVA: 0x00039B18 File Offset: 0x00037D18
		internal BoundingSphereReader()
		{
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00039B20 File Offset: 0x00037D20
		protected internal override BoundingSphere Read(ContentReader input, BoundingSphere existingInstance)
		{
			Vector3 center = input.ReadVector3();
			float radius = input.ReadSingle();
			return new BoundingSphere(center, radius);
		}
	}
}
