using System;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000127 RID: 295
	internal class RayReader : ContentTypeReader<Ray>
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x0003A7C8 File Offset: 0x000389C8
		internal RayReader()
		{
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0003A7D0 File Offset: 0x000389D0
		protected internal override Ray Read(ContentReader input, Ray existingInstance)
		{
			Vector3 position = input.ReadVector3();
			Vector3 direction = input.ReadVector3();
			return new Ray(position, direction);
		}
	}
}
